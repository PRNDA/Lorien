
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class SelectionTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var BRUSHStroke = GD.Load("res://BrushStroke/BrushStroke.tscn");
	
	public const float MAXFloat := 2147483646.0f
	public const float MINFloat := -2147483646.0f
	public const string METAOffset := "offset"
	public const string GROUPSelectedStrokes := "selected_strokes" // selected strokes
	public const string GROUPStrokesInSelectionRectangle := "strokes_in_selection_rectangle" // strokes that are in selection rectangle but !commit (i.e. the user is still selecting)
	public const string GROUPMarkedForDeselection := "strokes_marked_for_deselection" // strokes that need to be deslected once LMB is released
	public const string GROUPCopiedStrokes := "strokes_copied"
	
	// -------------------------------------------------------------------------------------------------
	enum State {
		NONE,
		SELECTING,
		MOVING
	}
	
	// -------------------------------------------------------------------------------------------------
	@export NodePath selectionRectanglePath
	public SelectionRectangle _selectionRectangle
	public var _state  = State.NONE;
	public Vector2 _selectingStartPos = Vector2.ZERO;
	public Vector2 _selectingEndPos = Vector2.ZERO;
	public bool _multiSelecting
	public bool _mouseMovedDuringPressed  = false;
	public Dictionary _strokePositionsBeforeMove  = new Dictionary(){} ;// BrushStroke -> Vector2
	public Dictionary _boundingBoxCache  = new Dictionary(){} ;// BrushStroke -> Rect2
	
	// ------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		Super();
		_selectionRectangle = GetNode(selectionRectanglePath);
		_cursor.mode = SelectionCursor.Mode.SELECT;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void ToolEvent(InputEvent event)
	{  
		var duplicatePressed  = Utils.IsActionPressed("duplicate_strokes", event);
		var copyPressed  = Utils.IsActionPressed("copy_strokes", event);
		var pastePressed  = Utils.IsActionPressed("paste_strokes", event);
		
		if(copyPressed || duplicatePressed)
		{
			var strokes  = GetSelectedStrokes();
			if(strokes.Size() > 0)
			{
				Utils.RemoveGroupFromAllNodes(GROUPCopiedStrokes);
				foreach(BrushStroke stroke in strokes)
				{
					stroke.AddToGroup(GROUPCopiedStrokes);
				}
				GD.Print("Copied %d strokes" % strokes.Size());
		
			}
		}
		if(pastePressed || duplicatePressed)
		{
			var strokes  = GetTree().GetNodesInGroup(GROUPCopiedStrokes);
			if(!strokes.IsEmpty())
			{
				DeselectAllStrokes();
				_cursor.mode = SelectionCursor.Mode.MOVE;
				_PasteStrokes(strokes);
	
			}
		}
		if(event is InputEventMouseButton && !disable_stroke)
		{
			if(event.button_index == MOUSEButtonLeft)
			{
				// LMB down - decide if we should select/multiselect || move the selection
				if(event.pressed)
				{
					_selectingStartPos = _cursor.global_position;
					if(event.shift_pressed)
					{
						_state = State.SELECTING;
						_multiSelecting = true;
						_BuildBoundingBoxes();
					}
					else if(GetSelectedStrokes().Size() == 0)
					{
						_state = State.SELECTING;
						_multiSelecting = false;
						_BuildBoundingBoxes();
					}
					else
					{
						_state = State.MOVING;
						_mouseMovedDuringPressed = false;
						_OffsetSelectedStrokes(_cursor.global_position);
						foreach(BrushStroke s in GetSelectedStrokes())
						{
							_strokePositionsBeforeMove[s] = s.global_position;
				// LMB up - stop selection || movement
						}
					}
				}
				else
				{
					if(_state == State.SELECTING)
					{
						_state = State.NONE;
						_selectionRectangle.Reset();
						_selectionRectangle.QueueRedraw();
						_CommitStrokesUnderSelectionRectangle();
						_DeselectMarkedStrokes();
						if(GetSelectedStrokes().Size() > 0)
						{
							_cursor.mode = SelectionCursor.Mode.MOVE;
						}
					}
					else if(_state == State.MOVING)
					{
						_state = State.NONE;
						if(_mouseMovedDuringPressed)
						{
							_AddUndoredoActionForMovedStrokes();
							_strokePositionsBeforeMove.Clear();
						}
						else
						{
							DeselectAllStrokes();
						}
						_mouseMovedDuringPressed = false;
							
			// RMB down - just deselect
					}
				}
			}
			else if(event.button_index == MOUSEButtonRight && event.pressed && _state == State.NONE)
			{
				DeselectAllStrokes();
		
		// Mouse movement: move the selection
			}
		}
		else if(event is InputEventMouseMotion)
		{
			var eventPos  = _cursor.global_position;
			if(_state == State.SELECTING)
			{
				_selectingEndPos = eventPos;
				ComputeSelection(_selectingStartPos, _selectingEndPos);
				_selectionRectangle.start_position = _selectingStartPos;
				_selectionRectangle.end_position = _selectingEndPos;
				_selectionRectangle.QueueRedraw();
			}
			else if(_state == State.MOVING)
			{
				_mouseMovedDuringPressed = true;
				_MoveSelectedStrokes();
		
		// Shift click - switch between move/select cursor mode
			}
		}
		else if(event is InputEventKey)
		{
			if(event.keycode == KEYShift)
			{
				if(event.pressed)
				{
					_cursor.mode = SelectionCursor.Mode.SELECT;
				}
				else if(GetSelectedStrokes().Size() > 0)
				{
					_cursor.mode = SelectionCursor.Mode.MOVE;
	
	// ------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void ComputeSelection(Vector2 startPos, Vector2 endPos)
	{  
		Rect2 selectionRect = Utils.CalculateRect(startPos, endPos);
		foreach(BrushStroke stroke in _canvas.GetStrokesInCameraFrustrum())
		{
			Rect2 boundingBox = _boundingBoxCache[stroke];
			if(selectionRect.Intersects(boundingBox))
			{
				foreach(Vector2 point in stroke.points)
				{
					Vector2 absPoint = stroke.position + point;
					if(selectionRect.HasPoint(absPoint))
					{
						_SetStrokeSelected(stroke);
						break;
					}
				}
			}
		}
		_canvas.info.selected_lines = GetSelectedStrokes().Size();
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void _PasteStrokes(Array strokes)
	{  
		// Calculate offset at center
		Vector2 topLeft  = new Vector2(MAXFloat, MAXFloat);
		Vector2 bottomRight  = new Vector2(MINFloat, MINFloat);
		
		foreach(BrushStroke stroke in strokes)
		{
			topLeft.x = Mathf.Min(topLeft.x, stroke.top_left_pos.x + stroke.position.x);
			topLeft.y = Mathf.Min(topLeft.y, stroke.top_left_pos.y + stroke.position.y);
			bottomRight.x = Mathf.Max(bottomRight.x, stroke.bottom_right_pos.x + stroke.position.x);
			bottomRight.y = Mathf.Max(bottomRight.y, stroke.bottom_right_pos.y + stroke.position.y);
		}
		var offset  = _cursor.global_position - (topLeft + (bottomRight - topLeft) / 2.0);
		
		// Duplicate the strokes 
		Array duplicates  = new Array(){};
		foreach(BrushStroke stroke in strokes)
		{
			var dup  = _DuplicateStroke(stroke, offset);
			dup.AddToGroup(GROUPSelectedStrokes);
			dup.modulate = Config.DEFAULT_SELECTION_COLOR;
			duplicates.Append(dup);
		
		}
		_canvas.AddStrokes(duplicates);
		GD.Print("Pasted %d Strokes (offset: %s)" % [strokes.Size(), offset]);
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public BrushStroke _DuplicateStroke(BrushStroke stroke, Vector2 offset)
	{  	
		BrushStroke dup = BRUSHStroke.Instantiate();
		dup.global_position = stroke.global_position;
		dup.size = stroke.size;
		dup.color = stroke.color;
		dup.pressures = stroke.pressures.Duplicate();
		foreach(Vector2 point in stroke.points)
		{
			dup.points.Append(point + offset);
		}
		return dup;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void _ModifyStrokesColors(Array strokes[BrushStroke], Color color)
	{  	
		foreach(BrushStroke stroke in strokes)
		{
			stroke.color = color;
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void _BuildBoundingBoxes()
	{  
		_boundingBoxCache.Clear();
		_boundingBoxCache = Utils.CalculteBoundingBoxes(_canvas.GetAllStrokes());
		//$"../Viewport/DebugDraw".SetBoundingBoxes(_boundingBoxCache.Values())
		
	// ------------------------------------------------------------------------------------------------
	}
	
	public void _SetStrokeSelected(BrushStroke stroke)
	{  
		if(stroke.IsInGroup(GROUPSelectedStrokes))
		{
			stroke.modulate = Color.WHITE;
			stroke.AddToGroup(GROUPMarkedForDeselection);
		}
		else
		{
			stroke.modulate = Config.DEFAULT_SELECTION_COLOR;
			stroke.AddToGroup(GROUPStrokesInSelectionRectangle);
				
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void _AddUndoredoActionForMovedStrokes()
	{  
		Project project = ProjectManager.GetActiveProject();
		project.undo_redo.CreateAction("Move Strokes");
		foreach(BrushStroke stroke in _strokePositionsBeforeMove.Keys())
		{
			project.undo_redo.AddDoProperty(stroke, "global_position", stroke.global_position);
			project.undo_redo.AddUndoProperty(stroke, "global_position", _strokePositionsBeforeMove[stroke]);
		}
		project.undo_redo.CommitAction();
		project.dirty = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OffsetSelectedStrokes(Vector2 offset)
	{  
		foreach(BrushStroke stroke in GetSelectedStrokes())
		{
			stroke.SetMeta(METAOffset, stroke.position - offset);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _MoveSelectedStrokes()
	{  
		foreach(BrushStroke stroke in GetSelectedStrokes())
		{
			stroke.global_position = stroke.GetMeta(METAOffset) + _cursor.global_position;
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void _CommitStrokesUnderSelectionRectangle()
	{  
		foreach(BrushStroke stroke in GetTree().GetNodesInGroup(GROUPStrokesInSelectionRectangle))
		{
			stroke.RemoveFromGroup(GROUPStrokesInSelectionRectangle);
			stroke.AddToGroup(GROUPSelectedStrokes);
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void _DeselectMarkedStrokes()
	{  
		foreach(BrushStroke stroke in GetTree().GetNodesInGroup(GROUPMarkedForDeselection))
		{
			stroke.RemoveFromGroup(GROUPMarkedForDeselection);
			stroke.RemoveFromGroup(GROUPSelectedStrokes);
			stroke.modulate = Color.WHITE;
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void DeselectAllStrokes()
	{  
		Array selectedStrokes = GetSelectedStrokes();
		if(selectedStrokes.Size())
		{
			GetTree().SetGroup(GROUPSelectedStrokes, "modulate", Color.WHITE);
			GetTree().SetGroup(GROUPStrokesInSelectionRectangle, "modulate", Color.WHITE);
			Utils.RemoveGroupFromAllNodes(GROUPSelectedStrokes);
			Utils.RemoveGroupFromAllNodes(GROUPMarkedForDeselection);
			Utils.RemoveGroupFromAllNodes(GROUPStrokesInSelectionRectangle);
			
		}
		_canvas.info.selected_lines = 0;
		_cursor.mode = SelectionCursor.Mode.SELECT;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public bool IsSelecting()
	{  
		return _state == State.SELECTING;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public Array[BrushStroke] GetSelectedStrokes()
	{  
		// Can't cast from Array[Node] to Array[BrushStroke] Directly (godot bug/missing feature?)
		// so let's do it per item
		Array strokes[BrushStroke]
		foreach(var stroke in GetTree().GetNodesInGroup(GROUPSelectedStrokes))
		{
			strokes.Append(stroke as BrushStroke);
		
		}
		return strokes;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushColorChanged(Color color)
	{  
		var strokes  = GetSelectedStrokes();
		_ModifyStrokesColors(strokes, color);
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void Reset()
	{  
		_state = State.NONE;
		_selectionRectangle.Reset();
		_selectionRectangle.QueueRedraw();
		_CommitStrokesUnderSelectionRectangle();
		DeselectAllStrokes();
	
	
	}
	
	
	
}
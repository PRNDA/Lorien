
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class EraserTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	public const float OVERLAPThreshold := 0.95f
	public const float BOUNDINGBoxMargin := 20.0f
	
	// -------------------------------------------------------------------------------------------------
	public Vector2 _lastMousePosition
	Array _removedStrokes[BrushStroke]
	public Dictionary _boundingBoxCache  = new Dictionary(){} ;// BrushStroke -> Rect2
	
	// -------------------------------------------------------------------------------------------------
	public void ToolEvent(InputEvent event)
	{  
		if(event is InputEventMouseMotion)
		{
			_lastMousePosition = _cursor.global_position;
		}
		if(event is InputEventMouseButton && !disable_stroke)
		{
			if(event.button_index == MOUSEButtonLeft)
			{
				if(event.pressed)
				{
					if(_boundingBoxCache.IsEmpty())
					{
						_UpdateBoundingBoxes();
					}
					performingStroke = true;
				}
				else if(!event.pressed)
				{
					Reset();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _Process(float delta)
	{  
		if(performingStroke)
		{
			_RemoveStroke(_lastMousePosition);
			_AddUndoredoActionForErasedStrokes();
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public bool _StrokeIntersectsCircle(BrushStroke stroke, Vector2 circlePosition)
	{  
		// Check if the cursor is inside bounding box; if it's not, there is no way we are intersecting the stroke
		Rect2 boundingBox = _boundingBoxCache[stroke];
		if(!bounding_box.HasPoint(_lastMousePosition))
		{
			return false;
		// Check every segment of the brush stroke for an intersection with the curser
		}
		var eraserBrushRadius  = (float)(_cursor._brush_size) * 0.5;
		foreach(int i in stroke.points.Size() - 1)
		{
			var pressure  = (float)(stroke.pressures[i] + stroke.pressures[i+1]) / 2.0;
			var segmentRadius  = (pressure / (float)(BrushStroke.MAX_PRESSURE_VALUE)) * (float)(stroke.size) * 0.5;
			var radius  = segmentRadius + eraserBrushRadius;
			var start  = stroke.position + stroke.points[i];
			var end  = stroke.position + stroke.points[i+1];
			
			if(Geometry2D.SegmentIntersectsCircle(start, end, circlePosition, radius*OVERLAP_THRESHOLD) >= 0)
			{
				return true;
			
			}
			if(Geometry2D.IsPointInCircle(stroke.points[i], circlePosition, radius*OVERLAP_THRESHOLD))
			{
				return true;
				
			}
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _RemoveStroke(Vector2 brushPosition)
	{  
		foreach(BrushStroke stroke in _canvas.GetStrokesInCameraFrustrum())
		{
			if(!_removed_strokes.Has(stroke) && _StrokeIntersectsCircle(stroke, brushPosition))
			{
				_removedStrokes.Append(stroke);
			
	// ------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _AddUndoredoActionForErasedStrokes()
	{  
		Project project = ProjectManager.GetActiveProject();
		if(_removedStrokes.Size())
		{
			project.undo_redo.CreateAction("Erase Stroke");
			foreach(BrushStroke stroke in _removedStrokes)
			{
				_removedStrokes.Erase(stroke);
				project.undo_redo.AddDoMethod(Callable(_canvas, "_do_delete_stroke").Bind(stroke));
				project.undo_redo.AddUndoMethod(Callable(_canvas, "_undo_delete_stroke").Bind(stroke));
			}
			project.undo_redo.CommitAction();
			project.dirty = true;
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void _UpdateBoundingBoxes()
	{  
		var strokes  = _canvas.GetAllStrokes();
		_boundingBoxCache = Utils.CalculteBoundingBoxes(strokes, BOUNDINGBoxMargin);
		//$"../Viewport/DebugDraw".SetBoundingBoxes(_boundingBoxCache.Values())
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void Reset()
	{  
		Super();
		_boundingBoxCache.Clear();
		performingStroke = false;
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class InfiniteCanvas : SubViewportContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var BRUSHStroke = GD.Load("res://BrushStroke/BrushStroke.tscn");
	public const var PLAYER = GD.Load("res://Misc/Player/Player.tscn");
	
	// -------------------------------------------------------------------------------------------------
	@onready BrushTool _brushTool = GetNode("BrushTool");
	@onready RectangleTool _rectangleTool = GetNode("RectangleTool");
	@onready LineTool _lineTool = GetNode("LineTool");
	@onready CircleTool _circleTool = GetNode("CircleTool");
	@onready EraserTool _eraserTool = GetNode("EraserTool");
	@onready SelectionTool _selectionTool = GetNode("SelectionTool");
	@onready CanvasTool _activeTool = _brushTool;
	@onready int _activeToolType = Types.Tool.BRUSH;
	@onready Node2D _strokesParent = GetNode("SubViewport/Strokes");
	@onready Camera2D _camera = GetNode("SubViewport/Camera2D");
	@onready SubViewport _viewport = GetNode("SubViewport");
	@onready InfiniteCanvasGrid _grid = GetNode("SubViewport/Grid");
	
	@onready var _constantPressureCurve  = GD.Load("res://InfiniteCanvas/constant_pressure_curve.tres");
	@onready var _defaultPressureCurve  = GD.Load("res://InfiniteCanvas/default_pressure_curve.tres");
	
	public var info  = new Types.CanvasInfo()
	public bool _isEnabled  = false;
	public Color _backgroundColor
	public var _brushColor  = Config.DEFAULT_BRUSH_COLOR;
	public var _brushSize  = Config.DEFAULT_BRUSH_SIZE: set = setBrushSize;
	public BrushStroke _currentStroke
	public Project _currentProject
	public bool _useOptimizer  = true;
	public BrushStrokeOptimizer _optimizer
	public Player _player = null;
	public bool _playerEnabled  = false;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_optimizer = new BrushStrokeOptimizer()
		_brushSize = Settings.GetValue(Settings.GENERAL_DEFAULT_BRUSH_SIZE, Config.DEFAULT_BRUSH_SIZE);
		SetBackgroundColor(Settings.GetValue(Settings.APPEARANCE_CANVAS_COLOR, Config.DEFAULT_CANVAS_COLOR));
		_activeTool._OnBrushSizeChanged(_brushSize);
		_activeTool.enabled = false;
		
		bool constantPressure = Settings.GetValue(
			Settings.GENERAL_CONSTANT_PRESSURE, Config.DEFAULT_CONSTANT_PRESSURE);
			
		if(constantPressure)
		{
			_brushTool.pressure_curve = _constantPressureCurve;
		}
		else
		{
			_brushTool.pressure_curve = _defaultPressureCurve;
		
		}
		foreach(var child in GetNode("SubViewport").GetChildren())
		{
			if(child is BaseCursor)
			{
				_camera.zoom_changed.Connect(child._on_zoom_changed);
				_camera.position_changed.Connect(child._on_canvas_position_changed);
		
			}
		}
		foreach(var child in GetChildren())
		{
			if(child is CanvasTool)
			{
				_camera.panning_toggled.Connect(child._on_panning_toggled);
				_camera.zooming_toggled.Connect(child._on_zooming_toggled);
		
			}
		}
		_camera.zoom_changed.Connect(_onZoomChanged);
		_camera.position_changed.Connect(_onCameraMoved);
		//_viewport.size = GetWindow().size;
	
		info.pen_inverted = false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _UnhandledKeyInput(InputEvent event)
	{  
		_ProcessEvent(event);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _GuiInput(InputEvent event)
	{  
		_ProcessEvent(event);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ProcessEvent(InputEvent event)
	{  
		if(event is InputEventMouseMotion)
		{
			info.current_pressure = event.pressure;
			if(info.pen_inverted != event.pen_inverted)
			{
				info.pen_inverted = event.pen_inverted;
				if(info.pen_inverted)
				{
					var toolType  = _activeToolType;
					UseTool(Types.Tool.ERASER);
					// keep active tool type
					_activeToolType = toolType;
				}
				else
				{
					// restore tool from type
					UseTool(_activeToolType);
	
				}
			}
		}
		if(event.IsAction("deselect_all_strokes"))
		{
			if(_activeTool == _selectionTool)
			{
				_selectionTool.DeselectAllStrokes();
	
			}
		}
		if(event.IsAction("delete_selected_strokes"))
		{
			if(_activeTool == _selectionTool)
			{
				_DeleteSelectedStrokes();
		
			}
		}
		if(!get_tree().root.GetViewport().IsInputHandled())
		{
			_camera.ToolEvent(event);
		}
		if(!get_tree().root.GetViewport().IsInputHandled())
		{
			if(_activeTool.enabled)
			{
				_activeTool.ToolEvent(event);
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void CenterToMouse()
	{  
		if(_activeTool != null)
		{
			var screenSpaceCursorPos  = _viewport.GetMousePosition();
			_camera.DoCenter(screenSpaceCursorPos);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void UseTool(int toolType)
	{  
		var prevTool  = _activeTool;
		var prevStatus  = prevTool.enabled;
	
		switch( toolType)
		{
			case Types.Tool.BRUSH:
				_activeTool = _brushTool;
				_useOptimizer = true;
				break;
			case Types.Tool.RECTANGLE:
				_activeTool = _rectangleTool;
				_useOptimizer = false;
				break;
			case Types.Tool.CIRCLE:
				_activeTool = _circleTool;
				_useOptimizer = false;
				break;
			case Types.Tool.LINE:
				_activeTool = _lineTool;
				_useOptimizer = false;
				break;
			case Types.Tool.ERASER:
				_activeTool = _eraserTool;
				_useOptimizer = false;
				break;
			case Types.Tool.SELECT:
				_activeTool = _selectionTool;
				_useOptimizer = false;
	
				break;
		}
		if(prevTool != _activeTool)
		{
			prevTool.enabled = false;
			prevTool.Reset();
		}
		_activeTool.enabled = prevStatus;
		_activeToolType = toolType;
		_activeTool.GetCursor()._OnZoomChanged(_camera.zoom.x);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetBackgroundColor(Color color)
	{  
		_backgroundColor = color;
		RenderingServer.SetDefaultClearColor(_backgroundColor);
		_grid.SetCanvasColor(_backgroundColor);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void EnablePlayer(bool e)
	{  
		_playerEnabled = e;
		
		// colliders
		foreach(var stroke in _strokesParent.GetChildren())
		{
			stroke.EnableCollider(e);
		
		// player
		}
		if(e)
		{
			_player = PLAYER.Instantiate();
			_player.Reset(_activeTool.GetCursor().global_position);
			_viewport.AddChild(_player);
		}
		else
		{
			_viewport.RemoveChild(_player);
			_player = null;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void EnableGrid(bool e)
	{  
		_grid.Enable(e);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Color GetBackgroundColor()
	{  
		return _backgroundColor;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Camera2D GetCamera3d()
	{  
		return _camera;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Array GetStrokesInCameraFrustrum()
	{  
		return GetTree().GetNodesInGroup(BrushStroke.GROUP_ONSCREEN);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Array[BrushStroke] GetAllStrokes()
	{  
		return _currentProject.strokes;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Enable()
	{  
		Input.SetMouseMode(Input.MOUSE_MODE_HIDDEN);
		_camera.EnableInput();
		_activeTool.GetCursor().UpdatePosition();
		_activeTool.enabled = true;
		_isEnabled = true;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Disable()
	{  
		Input.SetMouseMode(Input.MOUSE_MODE_VISIBLE);
		_camera.DisableInput();
		_activeTool.enabled = false;
		_isEnabled = false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Image TakeScreenshot()
	{  
		return _viewport.GetTexture().GetData();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void AddStroke(BrushStroke stroke)
	{  
		if(_currentProject != null)
		{
			_currentProject.strokes.Append(stroke);
			_strokesParent.AddChild(stroke);
			info.point_count += stroke.points.Size();
			info.stroke_count += 1;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void AddStrokePoint(Vector2 point, float pressure = 1.0)
	{  
		_currentStroke.AddPoint(point, pressure);
		if(_useOptimizer)
		{
			_optimizer.Optimize(_currentStroke);
		}
		_currentStroke.Refresh();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveLastStrokePoint()
	{  
		_currentStroke.RemoveLastPoint();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveAllStrokePoints()
	{  
		_currentStroke.RemoveAllPoints();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool IsDrawing()
	{  
		return _currentStroke != null; 
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void StartStroke()
	{  
		_currentStroke = BRUSHStroke.Instantiate();
		_currentStroke.size = _brushSize;
		_currentStroke.color = _brushColor;
		
		_strokesParent.AddChild(_currentStroke);
		_optimizer.Reset();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void EndStroke()
	{  
		if(_currentStroke != null)
		{
			Array points = _currentStroke.points;
			if(points.Size() <= 1 || (points.Size() == 2 && points.Front().IsEqualApprox(points.Back())))
			{
				_strokesParent.RemoveChild(_currentStroke);
				_currentStroke.QueueFree();
			}
			else
			{
				if(_useOptimizer)
				{
					GD.Print("Stroke points: %d (%d removed by optimizer)" % [
						_currentStroke.points.Size(), 
						_optimizer.points_removed,
					]);
				}
				else
				{
					GD.Print("Stroke points: %d" % _currentStroke.points.Size());
				
				// TODO: !sure if needed here
				}
				_currentStroke.Refresh();
				
				// Colliders for the platformer easter-egg
				if(_playerEnabled)
				{
					_currentStroke.EnableCollider(true);
				
				// Remove the line temporally from the node tree, so the adding is registered in the undo-redo histrory below
				}
				_strokesParent.RemoveChild(_currentStroke);
				
				// TODO(gd4): verify that the undo-redo system with the callables work properly
				_currentProject.undo_redo.CreateAction("Stroke");
				_currentProject.undo_redo.AddUndoMethod(undoLastStroke);
				_currentProject.undo_redo.AddUndoReference(_currentStroke);
				_currentProject.undo_redo.AddDoMethod(_strokesParent.add_child.Bind(_currentStroke));
				_currentProject.undo_redo.AddDoProperty(info, "stroke_count", info.stroke_count + 1);
				_currentProject.undo_redo.AddDoProperty(info, "point_count", info.point_count + _currentStroke.points.Size());
				_currentProject.undo_redo.AddDoMethod(_currentProject.add_stroke.Bind(_currentStroke));
				_currentProject.undo_redo.CommitAction();
			
			}
			_currentStroke = null;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void AddStrokes(Array strokes)
	{  
		_currentProject.undo_redo.CreateAction("Add Strokes");
		int pointCount  = 0;
		foreach(BrushStroke stroke in strokes)
		{
			pointCount += stroke.points.Size();
			_currentProject.undo_redo.AddUndoMethod(undoLastStroke);
			_currentProject.undo_redo.AddUndoReference(stroke);
			_currentProject.undo_redo.AddDoMethod(_strokesParent.add_child.Bind(stroke));
			_currentProject.undo_redo.AddDoMethod(_currentProject.add_stroke.Bind(stroke));
		}
		_currentProject.undo_redo.AddDoProperty(info, "stroke_count", info.stroke_count + strokes.Size());
		_currentProject.undo_redo.AddDoProperty(info, "point_count", info.point_count + pointCount);
		_currentProject.undo_redo.CommitAction();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void UseProject(Project project)
	{  
		// Cleanup old data
		foreach(var stroke in _strokesParent.GetChildren())
		{
			_strokesParent.RemoveChild(stroke);
		}
		info.point_count = 0;
		info.stroke_count = 0;
		
		// Apply metdadata
		ProjectMetadata.ApplyFromDict(project.meta_data, this);
		_activeTool.GetCursor()._OnZoomChanged(_camera.zoom.x);
		
		// Add new data
		_currentProject = project;
		foreach(var stroke in _currentProject.strokes)
		{
			_strokesParent.AddChild(stroke);
			info.stroke_count += 1;
			info.point_count += stroke.points.Size();
		
		}
		_grid.QueueRedraw();
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void UndoLastStroke()
	{  
		if(_currentStroke == null && !_current_project.strokes.IsEmpty())
		{
			BrushStroke stroke = _strokesParent.GetChild(_strokesParent.GetChildCount() - 1);
			_strokesParent.RemoveChild(stroke);
			_currentProject.RemoveLastStroke();
			info.point_count -= stroke.points.Size();
			info.stroke_count -= 1;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void SetBrushSize(int s)
	{  
		_brushSize = s;
		if(_activeTool != null)
		{
			_activeTool._OnBrushSizeChanged(_brushSize);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void SetBrushColor(Color color)
	{  
		_brushColor = color;
		if(_activeTool != null)
		{
			_activeTool._OnBrushColorChanged(_brushColor);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void EnableConstantPressure(bool e)
	{  
		if(e)
		{
			_brushTool.pressure_curve = _constantPressureCurve;
		}
		else
		{
			_brushTool.pressure_curve = _defaultPressureCurve;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public float GetCameraZoom()
	{  
		return _camera.zoom.x;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Vector2 GetCameraOffset()
	{  
		return _camera.offset;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnZoomChanged(float zoom)
	{  
		_currentProject.meta_data[ProjectMetadata.CAMERA_ZOOM] = GD.Str(zoom);
		_currentProject.dirty = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCameraMoved(Vector2 pos)
	{  
		_currentProject.meta_data[ProjectMetadata.CAMERA_OFFSET_X] = GD.Str(pos.x);
		_currentProject.meta_data[ProjectMetadata.CAMERA_OFFSET_Y] = GD.Str(pos.y);
		_currentProject.dirty = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _DeleteSelectedStrokes()
	{  
		var strokes  = _selectionTool.GetSelectedStrokes();
		if(!strokes.IsEmpty())
		{
			_currentProject.undo_redo.CreateAction("Delete Selection");
			foreach(BrushStroke stroke in strokes)
			{
				_currentProject.undo_redo.AddDoMethod(_doDeleteStroke.Bind(stroke));
				_currentProject.undo_redo.AddUndoReference(stroke);
				_currentProject.undo_redo.AddUndoMethod(_undoDeleteStroke.Bind(stroke));
			}
			_selectionTool.DeselectAllStrokes();
			_currentProject.undo_redo.CommitAction();
			_currentProject.dirty = true;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _DoDeleteStroke(BrushStroke stroke)
	{  
		var index  = _currentProject.strokes.Find(stroke);
		_currentProject.strokes.RemoveAt(index);
		_strokesParent.RemoveChild(stroke);
		info.point_count -= stroke.points.Size();
		info.stroke_count -= 1;
	
	// FIXME: this adds strokes at the back && does !preserve stroke order; !sure how to do that except saving before
	// && after versions of the stroke arrays which is a nogo.
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _UndoDeleteStroke(BrushStroke stroke)
	{  
		_currentProject.strokes.Append(stroke);
		_strokesParent.AddChild(stroke);
		info.point_count += stroke.points.Size();
		info.stroke_count += 1;
	
	
	}
	
	
	
}
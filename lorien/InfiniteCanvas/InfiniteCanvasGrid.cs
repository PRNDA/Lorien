
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class InfiniteCanvasGrid : Node2D
{
	 
	// -------------------------------------------------------------------------------------------------
	@export NodePath cameraPath
	
	public int _pattern = Types.GridPattern.DOTS;
	public Camera2D _camera
	public var _gridSize  = Config.DEFAULT_GRID_SIZE;
	public Color _gridColor
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_gridSize = Settings.GetValue(Settings.APPEARANCE_GRID_SIZE, Config.DEFAULT_GRID_SIZE);
		_pattern = Settings.GetValue(Settings.APPEARANCE_GRID_PATTERN, Config.DEFAULT_GRID_PATTERN);
		
		_camera = GetNode(cameraPath);
		_camera.zoom_changed.Connect(_onZoomChanged);
		_camera.position_changed.Connect(_onPositionChanged);
		GetViewport().size_changed.Connect(_onViewportSizeChanged);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Enable(bool e)
	{  
		SetProcess(e);
		visible = e;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	func _OnZoomChanged(float zoom) -> queueRedraw Void()
	func _OnPositionChanged(Vector2 pos) -> queueRedraw Void()
	func _OnViewportSizeChanged() -> queueRedraw Void()
	
	// -------------------------------------------------------------------------------------------------
	public void SetGridSize(int size)
	{  
		_gridSize = size;
		QueueRedraw();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetGridPattern(int pattern)
	{  
		_pattern = pattern;
		QueueRedraw();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetCanvasColor(Color c)
	{  
		_gridColor = c * 1.25;
		QueueRedraw();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Draw()
	{  
		var zoom  = (Vector2.ONE / _camera.zoom).x;
		Vector2 size  = new Vector2(GetViewport().size.x, GetViewport().size.y) * zoom;
		var offset  = _camera.offset;
		var gridSize  = (int)(Mathf.Ceil((_gridSize * Mathf.Pow(zoom, 0.75))))
			
		switch( _pattern)
		{
			case Types.GridPattern.DOTS:
				var dotSize  = (int)(Mathf.Ceil(gridSize * 0.12))
				var xStart  = (int)(offset.x / gridSize) - 1;
				var xEnd  = (int)((size.x + offset.x) / gridSize) + 1;
				var yStart  = (int)(offset.y / gridSize) - 1;
				var yEnd  = (int)((size.y + offset.y) / gridSize) + 1;
				
				foreach(var x in GD.Range(xStart, xEnd))
				{
					foreach(var y in GD.Range(yStart, yEnd))
					{
						Vector2 pos  = new Vector2(x, y) * gridSize;
						DrawRect(new Rect2(pos.x, pos.y, dotSize, dotSize), _gridColor);
					}
				}
				break;
			case Types.GridPattern.LINES:
				// Vertical lines
				var startIndex  = (int)(offset.x / gridSize) - 1;
				var endIndex  = (int)((size.x + offset.x) / gridSize) + 1;
				foreach(var i in GD.Range(startIndex, endIndex))
				{
					DrawLine(new Vector2(i * gridSize, offset.y + size.y), new Vector2(i * gridSize, offset.y - size.y), _gridColor);
	
				// Horizontal lines
				}
				startIndex = (int)(offset.y / gridSize) - 1;
				endIndex = (int)((size.y + offset.y) / gridSize) + 1;
				foreach(var i in GD.Range(startIndex, endIndex))
				{
					DrawLine(new Vector2(offset.x + size.x, i * gridSize), new Vector2(offset.x - size.x, i * gridSize), _gridColor);
	
	
				}
				break;
		}
	}
	
	
	
}
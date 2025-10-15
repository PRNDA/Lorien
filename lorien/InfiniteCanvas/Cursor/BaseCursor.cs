
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BaseCursor : Sprite2D
{
	@icon("res://Assets/Icons/cursor_icon.png")
	 
	// -------------------------------------------------------------------------------------------------
	public int _brushSize
	public float _pressure  = 1.0f;
	
	@onready Camera2D _camera = GetViewport().GetNode("Camera2D");
	
	// -------------------------------------------------------------------------------------------------
	public void _Input(InputEvent event)
	{  
		if(event is InputEventMouseMotion)
		{
			UpdatePosition();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void UpdatePosition()
	{  
		globalPosition = _camera.GetGlobalMousePosition();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetPressure(float pressure)
	{  
		_pressure = pressure;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ChangeSize(int value)
	{  
		_brushSize = value;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCanvasPositionChanged(Vector2 pos)
	{  
		UpdatePosition();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnZoomChanged(float value)
	{  
	
	
	}
	
	
	
}
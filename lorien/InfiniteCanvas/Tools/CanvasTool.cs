
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class CanvasTool : Node
{
	@icon("res://Assets/Icons/tools.png")
	 
	// -------------------------------------------------------------------------------------------------
	public const float SUBDIVISIONPercent := 0.16f
	public const float SUBDIVISIONThreshhold := 50.0f // min length in pixels for when subdivision is required 
	
	// -------------------------------------------------------------------------------------------------
	@export NodePath cursorPath
	
	public BaseCursor _cursor
	public InfiniteCanvas _canvas
	public bool enabled  = false: get = getEnabled, set = setEnabled;
	public bool performingStroke  = false;
	public bool disableStroke  = false;
	public bool panningDetected  = false;
	public bool zoomingDetected  = false;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_cursor = GetNode(cursorPath);
		_canvas = GetParent();
		SetEnabled(false);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ToolEvent(InputEvent event)
	{  
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushColorChanged(Color color)
	{  
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushSizeChanged(int size)
	{  
		_cursor.ChangeSize(size);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPanningToggled(bool panningEnabled)
	{  
		panningDetected = panningEnabled;
		_EvalDisableStroke();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnZoomingToggled(bool zoomingEnabled)
	{  
		zoomingDetected = zoomingEnabled;
		_EvalDisableStroke();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public BaseCursor GetCursor()
	{  
		return _cursor;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetEnabled(bool e)
	{  
		enabled = e;
		SetProcess(enabled);
		SetProcessInput(enabled);
		_cursor.SetVisible(enabled);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool GetEnabled()
	{  
		return enabled;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void StartStroke()
	{  
		_canvas.StartStroke();
		performingStroke = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void AddStrokePoint(Vector2 point, float pressure = 1.0)
	{  
		_canvas.AddStrokePoint(point, pressure);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveLastStrokePoint()
	{  
		_canvas.RemoveLastStrokePoint();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void AddSubdividedLine(Vector2 from, Vector2 to, float pressure)
	{  
		var dist  = from.DistanceTo(to);
		var dir  = from.DirectionTo(to).Normalized();
		var doSubdiv  = dist > SUBDIVISIONThreshhold;
		if(doSubdiv)
		{
			var subdivLength  = dist * SUBDIVISIONPercent;
			var subdivCount  = (int)(dist / subdivLength)
			foreach(int i in subdivCount)
			{
				Vector2 point = from + dir*subdiv_length*i;
				AddStrokePoint(point, pressure);
			
			}
		}
		if(!do_subdiv)
		{
			AddStrokePoint(from, pressure);
		}
		AddStrokePoint(to, pressure);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveAllStrokePoints()
	{  
		_canvas.RemoveAllStrokePoints();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public BrushStroke GetCurrentBrushStroke()
	{  
		return _canvas._current_stroke;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void EndStroke()
	{  
		_canvas.EndStroke();
		performingStroke = false;
	
	}
	
	public void _EvalDisableStroke()
	{  
		disableStroke = panningDetected || zoomingDetected;
	
	// TODO(gd4): probably don't need this anymore
	// -------------------------------------------------------------------------------------------------
	//func XformVector2(v: Vector2) -> Vector2:
		//var cam := _canvas.GetCamera()
		//return v * (1.0 / cam.zoom.x) + cam.offset
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Reset()
	{  
		EndStroke();
	
	
	}
	
	
	
}
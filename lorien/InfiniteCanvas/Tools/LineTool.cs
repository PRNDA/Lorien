
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class LineTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var SNAPStep := DegToRad(90.0 / 6.0) // = 15 deg
	
	// -------------------------------------------------------------------------------------------------
	@export Curve pressureCurve
	public bool _snappingEnabled  = false;
	public Vector2 _head
	public Vector2 _tail
	
	// -------------------------------------------------------------------------------------------------
	public void ToolEvent(InputEvent event)
	{  
		_cursor.SetPressure(1.0);
		float pressure = Settings.GetValue(
			Settings.GENERAL_TOOL_PRESSURE, 
			Config.DEFAULT_TOOL_PRESSURE
		);
		
		// Snap modifier
		if(event is InputEventKey)
		{
			if(event.keycode == KEYShift)
			{
				_snappingEnabled = event.pressed;
		
		// Moving the tail
			}
		}
		else if(event is InputEventMouseMotion)
		{
			if(performingStroke)
			{
				_cursor.SetPressure(event.pressure);
				RemoveLastStrokePoint();
				if(_snappingEnabled)
				{
					_tail = _AddPointAtSnapPos(pressure);
				}
				else
				{
					_tail = _AddPointAtMousePos(pressure);
		
		// Start + End
				}
			}
		}
		else if(event is InputEventMouseButton && !disable_stroke)
		{
			if(event.button_index == MOUSEButtonLeft)
			{
				if(event.pressed)
				{
					StartStroke();
					_head = _AddPointAtMousePos(pressure);
					_tail = _AddPointAtMousePos(pressure);
				}
				else if(!event.pressed && performingStroke)
				{
					RemoveLastStrokePoint();
					AddSubdividedLine(_head, _tail, pressureCurve.Sample(pressure));
					EndStroke();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public Vector2 _AddPointAtMousePos(float pressure)
	{  
		var brushPosition  = _cursor.global_position;
		pressure = pressureCurve.Sample(pressure);
		AddStrokePoint(brushPosition, pressure);
		return brushPosition;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Vector2 _AddPointAtSnapPos(float pressure)
	{  
		var mouseAngle  = _head.AngleToPoint(_cursor.global_position) + (SNAPStep / 2.0);
		float snappedAngle = Mathf.Floor(mouseAngle / SNAPStep) * SNAPStep;
		var lineLength  = _head.DistanceTo(_cursor.global_position);
		Vector2 newTail  = new Vector2(lineLength, 0).Rotated(snappedAngle) + _head;
		pressure = pressureCurve.Sample(pressure);
		AddStrokePoint(newTail, pressure);
		return newTail;
	
	
	}
	
	
	
}
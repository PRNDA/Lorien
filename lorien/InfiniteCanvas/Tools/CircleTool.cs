
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class CircleTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	public const int STEPInMotion := 15
	public const int STEPStatic := 4
	
	// -------------------------------------------------------------------------------------------------
	@export Curve pressureCurve
	public Vector2 _startPositionTopLeft
	
	// -------------------------------------------------------------------------------------------------
	Array sinArr[float]
	Array cosArr[float]
	
	// -------------------------------------------------------------------------------------------------
	public void _Init()
	{  
		sinArr.Resize(360);
		cosArr.Resize(360);
		foreach(int i in 360)
		{
			sinArr[i] = Mathf.Sin(DegToRad(i));
			cosArr[i] = Mathf.Cos(DegToRad(i));
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void ToolEvent(InputEvent event)
	{  
		_cursor.SetPressure(1.0);
		float pressure = Settings.GetValue(
			Settings.GENERAL_TOOL_PRESSURE, 
			Config.DEFAULT_TOOL_PRESSURE
		);
		
		var shouldDrawCircle  = Input.IsKeyPressed(KEYShift);
		
		if(event is InputEventMouseMotion)
		{
			if(performingStroke)
			{
				_cursor.SetPressure(event.pressure);
				RemoveAllStrokePoints();
				_MakeEllipse(pressure, STEPInMotion, shouldDrawCircle);
			
		// Start + End
			}
		}
		else if(event is InputEventMouseButton && !disable_stroke)
		{
			if(event.button_index == MOUSEButtonLeft)
			{
				if(event.pressed)
				{
					StartStroke();
					_startPositionTopLeft = _cursor.global_position;
					RemoveAllStrokePoints();
					_MakeEllipse(pressure, STEPInMotion, shouldDrawCircle);
				}
				else if(!event.pressed && performingStroke)
				{
					RemoveAllStrokePoints();
					_MakeEllipse(pressure, STEPStatic, shouldDrawCircle);
					EndStroke();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _MakeEllipse(float pressure, int step, bool shouldDrawCircle)
	{  
		pressure = pressureCurve.Sample(pressure);
	
		float r1 = 0.5 * Mathf.Abs(_cursor.global_position.x - _startPositionTopLeft.x);
		float r2 = 0.5 * Mathf.Abs(_cursor.global_position.y - _startPositionTopLeft.y);
	
		if(shouldDrawCircle)
		{
			r1 = Mathf.Max(r1, r2);
			r2 = r1;
	
		}
		var dir  = (_cursor.global_position -_start_position_top_left);
		Vector2 center
	
		if(dir.x >= 0 && dir.y >= 0)
		{
			center = _startPositionTopLeft + new Vector2(r1, r2);
		}
		else if(dir.x <= 0 && dir.y >= 0)
		{
			center = _startPositionTopLeft + new Vector2(-r1, r2);
		}
		else if(dir.x <= 0 && dir.y <= 0)
		{
			center = _startPositionTopLeft + new Vector2(-r1, -r2);
		}
		else
		{
			center = _startPositionTopLeft + new Vector2(r1, -r2);
	
		}
		foreach(int i in GD.Range(0, 360, step))
		{
			Vector2 point  = new Vector2(
				center.x + r1 * sinArr[i],
				center.y + r2 * cosArr[i]
			);
			AddStrokePoint(point, pressure);
	
		}
		AddStrokePoint(new Vector2(center.x, center.y + r2), pressure);
	
		AddStrokePoint(
			new Vector2(
				center.x + r1 * sinArr[1],
				center.y + r2 * cosArr[1]
			), 
			pressure
		);
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class RectangleTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	@export Curve pressureCurve
	public Vector2 _startPositionTopLeft
	
	// -------------------------------------------------------------------------------------------------
	public void ToolEvent(InputEvent event)
	{  
		_cursor.SetPressure(1.0);
		float pressure = Settings.GetValue(
			Settings.GENERAL_TOOL_PRESSURE, 
			Config.DEFAULT_TOOL_PRESSURE
		);
		
		if(event is InputEventMouseMotion)
		{
			if(performingStroke)
			{
				_cursor.SetPressure(event.pressure);
				RemoveAllStrokePoints();
				_MakeRectangle(pressure);
			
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
					_MakeRectangle(pressure);
				}
				else if(!event.pressed && performingStroke)
				{
					RemoveAllStrokePoints();
					_MakeRectangle(pressure);
					EndStroke();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _MakeRectangle(float pressure)
	{  
		pressure = pressureCurve.Sample(pressure);
		
		var bottomRightPoint  = _cursor.global_position;
		// draw a square if Shift is pressed
		if(Input.IsKeyPressed(KEYShift))
		{
			var dragDir  = _cursor.global_position - _startPositionTopLeft;
			bottomRightPoint = _startPositionTopLeft + dragDir.Project(Mathf.Sign(dragDir));
		}
		var height  = bottomRightPoint.y - _startPositionTopLeft.y;
		var width  = bottomRightPoint.x - _startPositionTopLeft.x;
		var topRightPoint  = _startPositionTopLeft + new Vector2(width, 0);
		var bottomLeftPoint  = _startPositionTopLeft + new Vector2(0, height);
		
		var wOffset  = width*0.02;
		var hOffset  = height*0.02;
		
		AddSubdividedLine(_startPositionTopLeft, topRightPoint - new Vector2(wOffset, 0), pressure);
		AddSubdividedLine(topRightPoint, bottomRightPoint - new Vector2(0, hOffset), pressure);
		AddSubdividedLine(bottomRightPoint, bottomLeftPoint + new Vector2(wOffset, 0), pressure);
		AddSubdividedLine(bottomLeftPoint, _startPositionTopLeft + new Vector2(0, hOffset), pressure);
		AddSubdividedLine(_startPositionTopLeft, _startPositionTopLeft + new Vector2(wOffset, 0), pressure);
	
	
	}
	
	
	
}
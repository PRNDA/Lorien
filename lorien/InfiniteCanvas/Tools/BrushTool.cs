
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BrushTool : CanvasTool
{
	 
	// -------------------------------------------------------------------------------------------------
	public const float MOVEMENTThreshold := 1.0f
	public const float DOTMaxDistanceThreshold := 6.0f
	
	// -------------------------------------------------------------------------------------------------
	@export Curve pressureCurve
	
	// -------------------------------------------------------------------------------------------------
	public float _currentPressure
	public float _currentVelocity
	public bool _moved  = false;
	public Vector2 _lastAcceptedPosition
	
	// -------------------------------------------------------------------------------------------------
	public void ToolEvent(InputEvent event)
	{  
		_cursor.SetPressure(1.0);
		if(event is InputEventMouseMotion)
		{
			_currentPressure = event.pressure;
			if(_currentPressure < 0 || Mathf.IsZeroApprox(_currentPressure))
			{
				_currentPressure = 1.0;
			
			}
			var screen  = DisplayServer.ScreenGetSize();
			Vector2 velocity = event.screen_velocity / new Vector2(screen.x, screen.y);
			_currentVelocity = velocity.Length();
			
			if(performingStroke)
			{
				_moved = true;
				_cursor.SetPressure(event.pressure);
			}
			if(zoomingDetected && performingStroke)
			{
				EndStroke();
	
			}
		}
		else if(event is InputEventMouseButton && !disable_stroke)
		{
			if(event.button_index == MOUSEButtonLeft)
			{
				if(event.pressed)
				{
					StartStroke();
				}
				else if(performingStroke)
				{
					if(_IsStrokeADot())
					{
						_canvas.RemoveAllStrokePoints();
						_DrawPoint();
					}
					EndStroke();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _Process(float delta)
	{  
		if(performingStroke)
		{
			var pos  = _cursor.global_position;
			
			if(!_moved)
			{
				return;
			}
			_moved = false;
			
			var diff  = pos.DistanceSquaredTo(_lastAcceptedPosition);
			if(diff <= MOVEMENTThreshold)
			{
				return;
			
			// Stabilizer smoothing
			}
			float stabilizerStrength = Settings.GetValue(
				Settings.GENERAL_STABILIZER_STRENGTH, Config.DEFAULT_STABILIZER_STRENGTH
			);
			
			if(stabilizerStrength >= 0.01)
			{
				var points  = GetCurrentBrushStroke().points;
				if(points.Size() > 3)
				{
					var p3  = points[-3];
					var p2  = points[-2];
					var p1  = points[-1];
					// t is in [0.5, 1.0] interval depending on stabilizer settings
					float t  = 0.5f + (1.0 - stabilizerStrength) * 0.5;
					pos = Utils.CubicBezier(p3, p2, p1, pos, t);
					//pos = Utils.QuadraticBezier(p2, p1, pos, t);
				
				
			// Pressure & velocity
				}
			}
			float sensitivity = Settings.GetValue(
				Settings.GENERAL_PRESSURE_SENSITIVITY, Config.DEFAULT_PRESSURE_SENSITIVITY
			);
			
			if(_currentPressure >= 0.99)
			{
				_currentPressure -= Mathf.Min(_currentVelocity * 1.5, 0.33);
			}
			else
			{
				_currentPressure -= Mathf.Min(_currentVelocity, 0.33);
				
			}
			var pointPressure  = pressureCurve.Sample(_currentPressure) * sensitivity;
			
			AddStrokePoint(pos, pointPressure);
			
			// If the brush stroke gets too long, we make a new one. This is necessary because Godot limits the number
			// of indices in a Line2D/Polygon
			if(GetCurrentBrushStroke().points.Size() >= BrushStroke.MAX_POINTS)
			{
				EndStroke();
				StartStroke();
				AddStrokePoint(pos, pointPressure);
				
			}
			_lastAcceptedPosition = pos;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public bool _IsStrokeADot()
	{  
		var stroke  = GetCurrentBrushStroke();
		
		if(stroke.points.Size() < 2)
		{
			return true;
		
		}
		if(stroke.points.Size() == 2)
		{
			var dist  = stroke.points[0].DistanceTo(stroke.points[1]);
			if(dist <= DOTMaxDistanceThreshold)
			{
				return true;
		
			}
		}
		if(stroke.points.Size() <= 6)
		{
			float dist  = 0.0f;
			foreach(var i in stroke.points.Size() - 1)
			{
				dist += stroke.points[i].DistanceTo(stroke.points[i + 1]);
			}
			if(dist <= DOTMaxDistanceThreshold)
			{
				return true;
					
			}
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _DrawPoint()
	{  
		var origin  = _cursor.global_position;
		float pressure  = 0.5f;
		float offset  = 1.5f;
		
		AddStrokePoint(origin, pressure);
		AddStrokePoint(origin + new Vector2(0, offset), pressure);
		AddStrokePoint(origin + new Vector2(-offset/2.0, offset/2.0), pressure);
	
	
	}
	
	
	
}
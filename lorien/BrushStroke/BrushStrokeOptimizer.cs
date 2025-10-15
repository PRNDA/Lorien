
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BrushStrokeOptimizer : Godot.Object
{
	 
	// -------------------------------------------------------------------------------------------------
	public const float ANGLEThreshold := 0.5f
	public const float MINDistance := 4.0f
	
	// -------------------------------------------------------------------------------------------------
	public int pointsRemoved  = 0;
	
	// -------------------------------------------------------------------------------------------------
	public void Reset()
	{  
		pointsRemoved = 0;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Optimize(BrushStroke s)
	{  
		
		if(s.points.Size() < 8)
		{
			return;
	
		}
		Array filteredPoints[Vector2]
		Array filteredPressures[float]
		
		filteredPoints.Append(s.points.Front());
		filteredPressures.Append(s.pressures.Front());
		
		float previousAngle  = 0.0f;
		
		foreach(int i in GD.Range(1, s.points.Size()))
		{
			var prevPoint  = s.points[i-1];
			var point  = s.points[i];
			var pressure  = s.pressures[i];
			
			// Distance between 2 points must be greater than x
			var distance  = prevPoint.DistanceTo(point);
			
			// Angle between points must be beigger than x deg
			var angle  = RadToDeg(prevPoint.AngleToPoint(point));
			float angleDiff = Mathf.Abs(Mathf.Abs(angle) - Mathf.Abs(previousAngle));
			previousAngle = angle;
			
			if(distance > MINDistance || angleDiff >= ANGLEThreshold)
			{
				filteredPoints.Append(point);
				filteredPressures.Append(pressure);
			}
			else
			{
				pointsRemoved += 1;
	
		// add back last point
			}
		}
		if(!filtered_points.Back().IsEqualApprox(s.points.Back()))
		{
			filteredPoints.Append(s.points.Back());
			filteredPressures.Append(s.pressures.Back());
	
		}
		s.points = filteredPoints;
		s.pressures = filteredPressures;
	
	
	}
	
	
	
}
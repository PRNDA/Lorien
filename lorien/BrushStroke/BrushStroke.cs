
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BrushStroke : Node2D
{
	 
	// ------------------------------------------------------------------------------------------------
	public const int MAXPoints 			:= 1000
	public const float MAXPressureDiff 	:= 0.05f
	public const float MINPressureValue 	:= 0.1f
	public const float MAXPressureValue 	:= 1.0f
	public const string COLLIDERNodeName 	:= "StrokeCollider"
	public const string GROUPOnscreen 		:= "onscreen_stroke"
	
	public const Vector2 MAXVector2 := new Vector2(2147483647, 2147483647)
	public const var MINVector2 := -MAX_VECTOR2
	
	// ------------------------------------------------------------------------------------------------
	@onready Line2D _line2d = GetNode("Line2D");
	@onready VisibleOnScreenNotifier2D _visibilityNotifier = GetNode("VisibleOnScreenNotifier2D");
	
	public Color color: get = getColor, set = setColor;
	public int size
	Array points[Vector2]
	Array pressures[float]
	public Vector2 topLeftPos
	public Vector2 bottomRightPos
	
	// ------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_line2d.width_curve = new Curve()
		_line2d.texture = BrushStrokeTexture.texture;
		
		_visibilityNotifier.screen_entered.Connect(Func() -> addToGroup Void(GROUPOnscreen));
		_visibilityNotifier.screen_exited.Connect(Func() -> removeFromGroup Void(GROUPOnscreen));
		
		int roundingMode = Settings.GetValue(
			Settings.RENDERING_BRUSH_ROUNDING, Config.DEFAULT_BRUSH_ROUNDING
		);
		
		switch( roundingMode)
		{
			case Types.BrushRoundingType.FLAT:
				_line2d.end_cap_mode = Line2D.LINE_CAP_NONE;
				_line2d.begin_cap_mode = Line2D.LINE_CAP_NONE;
				break;
			case Types.BrushRoundingType.ROUNDED:
				_line2d.end_cap_mode = Line2D.LINE_CAP_ROUND;
				_line2d.begin_cap_mode = Line2D.LINE_CAP_ROUND;
		
				break;
		}
		Refresh();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String _ToString()
	{  
		return "Color: %s, Size: %d, Points: %s" % [color, size, points]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void AddPoint(Vector2 point, float pressure)
	{  
		// Smooth out pressure Values (on Linux i sometimes get really high pressure spikes)
		if(!pressures.IsEmpty())
		{
			float lastPressure = pressures.Back();
			var pressureDiff  = pressure - lastPressure;
			if(Mathf.Abs(pressureDiff) > MAXPressureDiff)
			{
				pressure = lastPressure + Mathf.Sign(pressureDiff) * MAXPressureDiff;
			}
		}
		pressure = Mathf.Clamp(pressure, MINPressureValue, MAXPressureValue);
		
		points.Append(point);
		pressures.Append(pressure);
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void RemoveLastPoint()
	{  
		if(!points.IsEmpty())
		{
			points.PopBack();
			pressures.PopBack();
			_line2d.points.RemoveAt(_line2d.points.Size() - 1);
			_line2d.width_curve.RemovePoint(_line2d.width_curve.GetPointCount() - 1);
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void RemoveAllPoints()
	{  
		if(!points.IsEmpty())
		{
			points.Clear();
			pressures.Clear();
			_line2d.points = PackedVector2Array();
			_line2d.width_curve.ClearPoints();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void EnableCollider(bool enable)
	{  
		// Remove current collider
		StaticBody2D body = GetNodeOrNull(COLLIDERNodeName);
		if(body != null)
		{
			RemoveChild(body);
			body.QueueFree();
		
		// Create new collider
		}
		if(enable)
		{
			body = new StaticBody2D()
			body.name = COLLIDERNodeName;
			int idx  = 0;
			while(idx < points.Size()-1)
			{
				var col  = new CollisionShape2D()
				var shape  = new SegmentShape2D()
				shape.a = points[idx];
				shape.b = points[idx + 1];
				col.shape = shape;
				body.AddChild(col);
				idx += 1;
			}
			AddChild(body);
	
	// ------------------------------------------------------------------------------------------------
		}
	}
	
	public void Refresh()
	{  
		_line2d.ClearPoints();
		_line2d.width_curve.ClearPoints();
		
		if(points.IsEmpty())
		{
			return;
		
		}
		_line2d.default_color = color;
		_line2d.width = size;
		
		int pIdx  = 0;
		var topLeft  = MAXVector2;
		var bottomRight  = MINVector2;
		float curveStep = 1.0 / pressures.Size();
		foreach(Vector2 point in points)
		{
			// Add the point
			_line2d.AddPoint(point);
			float pressure = pressures[pIdx];
			_line2d.width_curve.AddPoint(new Vector2(curveStep * pIdx, pressure / MAXPressureValue));
			pIdx += 1;
				
			// Update the extreme values
			topLeft.x = Mathf.Min(topLeft.x, point.x);
			topLeft.y = Mathf.Min(topLeft.y, point.y);
			bottomRight.x = Mathf.Max(bottomRight.x, point.x);
			bottomRight.y = Mathf.Max(bottomRight.y, point.y);
			
		}
		topLeftPos = topLeft;
		bottomRightPos = bottomRight;
		_visibilityNotifier.rect = Utils.CalculateRect(topLeft, bottomRight);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetColor(Color c)
	{  
		color = c;
		if(_line2d != null)
		{
			_line2d.default_color = color;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Color GetColor()
	{  
		return color;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Clear()
	{  
		points.Clear();
		pressures.Clear();
		_line2d.ClearPoints();
		_line2d.width_curve.ClearPoints();
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BrushCursor : BaseCursor
{
	 
	// -------------------------------------------------------------------------------------------------
	public void _Draw()
	{  
		var radius  = _brushSize/2.0;
		DrawArc(Vector2.ZERO, radius*_pressure, 0, PI*2, 32, Color.BLACK, 0.5, true);
		//draw_circle(Vector2.ZERO, radius*0.08, Color.BLACK)
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetPressure(float pressure)
	{  
		if(pressure <= 1.0)
		{
			_pressure = pressure;
			QueueRedraw();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void ChangeSize(int brushSize)
	{  
		Super(brushSize);
		QueueRedraw();
	
	
	}
	
	
	
}
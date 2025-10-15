
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class DebugDraw : Node2D
{
	 
	//
	// This is used to draw debug stuff like bounding boxes etc.
	//
	
	// -------------------------------------------------------------------------------------------------
	Array _boundingBoxes[Rect2]
	
	// -------------------------------------------------------------------------------------------------
	public void SetBoundingBoxes(Array boxes[Rect2])
	{  
		_boundingBoxes = boxes;
		QueueRedraw();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Draw()
	{  
		foreach(var box in _boundingBoxes)
		{
			DrawRect(box, Color.RED, false);
	
	
		}
	}
	
	
	
}
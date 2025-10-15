
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class SelectionRectangle : Node2D
{
	 
	public const var OUTLINEColor = Color.WHITE;
	public static readonly Color FILLColor = new Color(1.0, 1.0, 1.0, 0.05);
	
	// -------------------------------------------------------------------------------------------------
	@onready Control _canvas = GetNode("../../");
	public Vector2 startPosition
	public Vector2 endPosition
	
	// -------------------------------------------------------------------------------------------------
	public void Reset()
	{  
		startPosition = Vector2.ZERO;
		endPosition = Vector2.ZERO;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Draw()
	{  
		if(!(startPosition - endPosition).IsZeroApprox())
		{
			material.SetShaderParameter("background_color", _canvas.GetBackgroundColor());
			DrawRect(new Rect2(startPosition, endPosition - startPosition), FILLColor);
			DrawRect(new Rect2(startPosition, endPosition - startPosition), OUTLINEColor, false, 1.0);
	
	
		}
	}
	
	
	
}
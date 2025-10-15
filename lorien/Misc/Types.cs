
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Types : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	enum Tool {
		BRUSH,
		RECTANGLE,
		CIRCLE,
		LINE,
		ERASER,
		SELECT,
	}
	
	// -------------------------------------------------------------------------------------------------
	enum GridPattern {
		DOTS,
		LINES,
		NONE
	}
	
	// -------------------------------------------------------------------------------------------------
	static Array UIThemeArray[String] = new Array(){"dark", "light"};
	
	// -------------------------------------------------------------------------------------------------
	enum UITheme {
		DARK,
		LIGHT
	}
	
	// -------------------------------------------------------------------------------------------------
	enum BrushRoundingType {
		FLAT = 0,
		ROUNDED = 1;
	}
	
	// -------------------------------------------------------------------------------------------------
	enum UIScale {
		AUTO,
		CUSTOM
	}
	
	// -------------------------------------------------------------------------------------------------
	public class CanvasInfo:
		int pointCount
		int strokeCount
		float currentPressure
		int selectedLines
		bool penInverted
	
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class SelectionCursor : BaseCursor
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var MOVETexture = GD.Load("res://Assets/Cursors/move_cursor.png");
	public const var SELECTTexture = GD.Load("res://Assets/Textures/selection_cursor.png");
	
	enum Mode {
		MOVE,
		SELECT
	}
	
	// -------------------------------------------------------------------------------------------------
	public var mode  = Mode.SELECT: get = getMode, set = setMode;
	
	// -------------------------------------------------------------------------------------------------
	public void _OnZoomChanged(float zoomValue)
	{  
		scale = Vector2.ONE / zoomValue;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetMode(Mode m)
	{  
		mode = m;
		switch( mode)
		{
			case Mode.MOVE: texture = MOVETexture;
				break;
			case _: texture = SELECTTexture;
	
	// -------------------------------------------------------------------------------------------------
				break;
		}
	}
	
	public int GetMode()
	{  
		return mode;
	
	
	}
	
	
	
}
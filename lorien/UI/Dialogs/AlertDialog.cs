
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class AlertDialog : AcceptDialog
{
	 
	// ------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		closeRequested.Connect(hide);
	
	
	}
	
	
	
}
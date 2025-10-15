
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class GlobalSignals : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public signal languageChanged;
	[Signal] delegate void KeybindingChanged(KeybindingsManager action.Action);
	
	
	
	
}
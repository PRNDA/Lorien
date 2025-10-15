
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class UnsavedChangesDialog : PanelContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public signal saveChanges;
	public signal discardChanges;
	
	@onready Button _saveButton = %SaveButton
	@onready Button _discardButton = %DiscardButton
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		GetParent().close_requested.Connect(GetParent().hide);
		
		_saveButton.pressed.Connect(Func() -> void:
			GetParent().Hide();
			saveChanges.Emit();
		);
		
		_discardButton.pressed.Connect(Func() -> void: 
			GetParent().Hide();
			discardChanges.Emit();
		);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetText(String text)
	{  
		GetNode("Label").text = text;
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class DeletePaletteDialog : MarginContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public signal paletteDeleted;
	
	// -------------------------------------------------------------------------------------------------
	@onready Label _text = GetNode("Container/Label");
	@onready Button _deleteButton = GetNode("Container/HBoxContainer/DeleteButton");
	@onready Button _cancelButton = GetNode("Container/HBoxContainer/CancelButton");
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		GetParent().about_to_popup.Connect(_onAboutToPopup);
		_deleteButton.pressed.Connect(_onDeletePressed);
		_cancelButton.pressed.Connect(_onCancelPressed);
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnAboutToPopup()
	{  
		var palette  = PaletteManager.GetActivePalette();
		_text.text = Tr("DELETE_PALETTE_DIALOG_TEXT") + " " + palette.name;
		GetParent().Hide();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnDeletePressed()
	{  
		var palette  = PaletteManager.GetActivePalette();
		if(!palette.builtin)
		{
			PaletteManager.RemovePalette(palette);
			PaletteManager.Save();
			paletteDeleted.Emit();
			GetParent().Hide();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnCancelPressed()
	{  
		GetParent().Hide();
	
	
	}
	
	
	
}
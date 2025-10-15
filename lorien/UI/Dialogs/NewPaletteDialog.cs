
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class NewPaletteDialog : MarginContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void NewPaletteCreated(Palette palette);
	
	// -------------------------------------------------------------------------------------------------
	@onready LineEdit _lineEdit = GetNode("Container/LineEdit");
	@onready Button _saveButton = GetNode("Container/HBoxContainer/SaveButton");
	@onready Button _cancelButton = GetNode("Container/HBoxContainer/CancelButton");
	
	public bool duplicateCurrentPalette  = false;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_saveButton.pressed.Connect(_onSavebuttonPressed);
		_cancelButton.pressed.Connect(_onCancelbuttonPressed);
		
		GetParent().about_to_popup.Connect(_onAboutToPopup);
		GetParent().close_requested.Connect(_onCloseRequested);
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnSaveButtonPressed()
	{  
		var palleteName  = _lineEdit.text;
		if(!pallete_name.IsEmpty())
		{
			Palette palette
			if(duplicateCurrentPalette)
			{
				palette = PaletteManager.DuplicatePalette(PaletteManager.GetActivePalette(), palleteName);
			}
			else
			{
				palette = PaletteManager.CreateCustomPalette(palleteName);
			
			}
			if(palette != null)
			{
				PaletteManager.Save();
				newPaletteCreated.Emit(palette)
				duplicateCurrentPalette = false;
				GetParent().Hide();
				
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _OnCancelButtonPressed()
	{  
		_lineEdit.Clear();
		GetParent().Hide();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCloseRequested()
	{  
		_lineEdit.Clear();
		GetParent().Hide();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnAboutToPopup()
	{  
		// Set title
		if(duplicateCurrentPalette)
		{
			GetParent().title = Tr("NEW_PALETTE_DIALOG_DUPLICATE_TITLE");
		}
		else
		{
			GetParent().title = Tr("NEW_PALETTE_DIALOG_CREATE_TITLE");
		
		// TODO: Grab focus
	
	
		}
	}
	
	
	
}
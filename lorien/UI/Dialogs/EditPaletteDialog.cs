
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class EditPaletteDialog : MarginContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var PALETTEButton = GD.Load("res://UI/Components/PaletteButton.tscn");
	
	// -------------------------------------------------------------------------------------------------
	public signal paletteChanged;
	
	// -------------------------------------------------------------------------------------------------
	@onready LineEdit _nameLineEdit = GetNode("HBoxContainer/VBoxContainer/NameLineEdit");
	@onready ColorPicker _colorPicker = GetNode("HBoxContainer/ColorPicker");
	@onready GridContainer _colorGrid = GetNode("HBoxContainer/VBoxContainer/ColorGrid");
	@onready Button _addColorButton = GetNode("HBoxContainer/VBoxContainer/AddColorButton");
	@onready Button _removeColorButton = GetNode("HBoxContainer/VBoxContainer/RemoveColorButton");
	
	public Palette _palette
	public PaletteButton _activeButton = null;
	public int _activeButtonIndex  = -1;
	public bool _disableColorPickerCallback  = false;
	public bool _paletteEdited  = false;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		GetParent().close_requested.Connect(_onEditpalettedialogCloseRequested);
		_colorPicker.color_changed.Connect(_onColorpickerColorChanged);
		_nameLineEdit.text_changed.Connect(_onNamelineeditTextChanged);
		_addColorButton.pressed.Connect(_onAddcolorbuttonPressed);
		_removeColorButton.pressed.Connect(_onRemovecolorbuttonPressed);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Setup(Palette palette, int colorIndex)
	{  
		// Reset internal stuff
		_palette = palette;
		_paletteEdited = false;
		_disableColorPickerCallback = false;
		
		// Clear color grid
		foreach(var c in _colorGrid.GetChildren())
		{
			_colorGrid.RemoveChild(c);
			c.QueueFree();
		
		// Fill color grid
		}
		int index  = 0;
		foreach(Color color in palette.colors)
		{
			PaletteButton button = PALETTEButton.Instantiate();
			_colorGrid.AddChild(button);
			button.color = color;
			button.pressed.Connect(_onPlatteButtonPressed.Bind(button, index));
			index += 1;
		
		// Set name
		}
		_nameLineEdit.text = palette.name;
		
		// Select active color
		_activeButtonIndex = colorIndex;
		_activeButton = _colorGrid.GetChild(_activeButtonIndex);
		_activeButton.selected = true;
		_colorPicker.color = _activeButton.color;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPlatteButtonPressed(PaletteButton button, int index)
	{  
		if(_activeButton != null)
		{
			_activeButton.selected = false;
		}
		button.selected = true;
		_activeButton = button;
		_colorPicker.color = button.color;
		_activeButtonIndex = index;
		_disableColorPickerCallback = true;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnColorPickerColorChanged(Color color)
	{  
		if(_disableColorPickerCallback)
		{
			_disableColorPickerCallback = false;
		}
		else if(_activeButton != null)
		{
			_paletteEdited = true;
			_activeButton.color = color;
			_palette.colors[_activeButtonIndex] = color;
			
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnEditPaletteDialogCloseRequested()
	{  
		if(_paletteEdited)
		{
			PaletteManager.Save();
			paletteChanged.Emit();
		}
		GetParent().Hide();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnNameLineEditTextChanged(String newText)
	{  
		_paletteEdited = true;
		_palette.name = newText;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnAddColorButtonPressed()
	{  
		if(_palette.colors.Size() < Config.MAX_PALETTE_SIZE)
		{
			_paletteEdited = true;
			var newColor  = _palette.colors[_activeButtonIndex];
			
			// Create a new color array with the new color
			Array arr  = new Array(){};
			foreach(var c in _palette.colors)
			{
				arr.Append(c);
			}
			arr.Append(newColor);
			_palette.colors = PackedColorArray(arr);
			
			// Add the color button
			PaletteButton button = PALETTEButton.Instantiate();
			_colorGrid.AddChild(button);
			button.color = newColor;
			button.pressed.Connect(_onPlatteButtonPressed.Bind(button, _colorGrid.GetChildCount() - 1));
			_OnPlatteButtonPressed(button, _colorGrid.GetChildCount() - 1);
		
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnRemoveColorButtonPressed()
	{  
		if(_palette.colors.Size() > Config.MIN_PALETTE_SIZE)
		{
			_paletteEdited = true;
			
			// Create a new color array with the color removed
			Array arr[Color]
			int index  = 0;
			foreach(Color c in _palette.colors)
			{
				if(index != _activeButtonIndex)
				{
					arr.Append(c);
				}
				index += 1;
			}
			_palette.colors = PackedColorArray(arr);
			
			_colorGrid.RemoveChild(_activeButton) ;
			
			int buttonIndex = 0;
			foreach(PaletteButton button in _colorGrid.GetChildren())
			{
				button.pressed.Disconnect(_onPlatteButtonPressed);
				button.pressed.Connect(_onPlatteButtonPressed.Bind(button, buttonIndex));
				buttonIndex += 1;
				
			}
			_activeButtonIndex = Mathf.Min(_activeButtonIndex, _colorGrid.GetChildCount() - 1);
			_activeButton = _colorGrid.GetChild(_activeButtonIndex);
			_OnPlatteButtonPressed(_activeButton, _colorGrid.GetChildCount() - 1);
	
	
		}
	}
	
	
	
}
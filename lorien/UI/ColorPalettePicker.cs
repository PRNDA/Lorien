
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class ColorPalettePicker : PanelContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var PALETTEButton = GD.Load("res://UI/Components/PaletteButton.tscn");
	
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void ColorChanged(Color color);
	public signal closed;
	
	// -------------------------------------------------------------------------------------------------
	@export NodePath addNewPaletteDialogPath
	@export NodePath editPaletteDialog
	@export NodePath deletePaletteDialog
	@export NodePath toolbarPath
	
	@onready Toolbar _toolbar = GetNode(toolbarPath);
	@onready OptionButton _paletteSelectionButton = GetNode("MarginContainer/VBoxContainer/Buttons/PaletteSelectionButton");
	@onready GridContainer _colorGrid = GetNode("MarginContainer/VBoxContainer/ColorGrid");
	@onready TextureButton _editButton = GetNode("MarginContainer/VBoxContainer/Buttons/EditColorButton");
	@onready TextureButton _newButton = GetNode("MarginContainer/VBoxContainer/Buttons/AddPaletteButton");
	@onready TextureButton _duplicateButton = GetNode("MarginContainer/VBoxContainer/Buttons/DuplicatePaletteButton");
	@onready TextureButton _deleteButton = GetNode("MarginContainer/VBoxContainer/Buttons/DeletePaletteButton");
	
	public PaletteButton _activePaletteButton
	public int _activeColorIndex  = -1;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		UpdatePalettes();
		
		_paletteSelectionButton.item_selected.Connect(_onPaletteselectionbuttonItemSelected);
		_newButton.pressed.Connect(_onAddpalettebuttonPressed);
		_editButton.pressed.Connect(_onEditcolorbuttonPressed);
		_duplicateButton.pressed.Connect(_onDuplicatepalettebuttonPressed);
		_deleteButton.pressed.Connect(_onDeletepalettebuttonPressed);
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Input(InputEvent event)
	{  
		if(!visible)
		{
			return;
			
		}
		if(event is InputEventMouseButton && event.pressed)
		{
			var shouldHide  = !Utils.IsMouseInControl(this);
			shouldHide = shouldHide && !Utils.IsMouseInControl(_toolbar.GetBrushColorButton());
			shouldHide = shouldHide && !get_parent().IsDialogOpen();
			shouldHide = shouldHide && !_palette_selection_button.GetPopup().visible;
			shouldHide = shouldHide && !AlertDialog.visible;
			if(shouldHide)
			{
				_Close();
			}
		}
		else if(event is InputEventKey && event.pressed && event.keycode == KEYEscape)
		{
			_Close();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Color GetActiveColor()
	{  
		if(_activePaletteButton != null)
		{
			return _activePaletteButton.color;
		}
		return Color.WHITE;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int GetActiveColorIndex()
	{  
		return _activeColorIndex;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void UpdatePalettes(int colorIndex = 0)
	{  
		// Add palettes to the dropdown
		_paletteSelectionButton.Clear();
		foreach(var palette in PaletteManager.palettes)
		{
			_paletteSelectionButton.AddItem(palette.name);
		
		// Load the active palette
		}
		var activePalette  = PaletteManager.GetActivePalette();
		_paletteSelectionButton.selected = PaletteManager.GetActivePaletteIndex();
		_CreateButtons(activePalette);
		_ActivatePaletteButton(_colorGrid.GetChild(colorIndex), colorIndex);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Close()
	{  
		foreach(var btn in _colorGrid.GetChildren())
		{
			btn.ClearHoverState();
		}
		Hide();
		closed.Emit();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _CreateButtons(Palette palette)
	{  
		// Remove old buttons
		_activePaletteButton = null;
		foreach(var c in _colorGrid.GetChildren())
		{
			_colorGrid.RemoveChild(c);
			c.QueueFree();
		
		// Add new ones
		}
		int index  = 0;
		foreach(var color in palette.colors)
		{
			PaletteButton button = PALETTEButton.Instantiate();
			_colorGrid.AddChild(button);
			button.color = color;
			button.pressed.Connect(_onPlatteButtonPressed.Bind(button, index));
			index += 1;
		
		// Adjust ui size
		}
		size = GetCombinedMinimumSize();
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ActivatePaletteButton(PaletteButton button, int colorIndex)
	{  
		if(_activePaletteButton != null)
		{
			_activePaletteButton.selected = false;
		}
		_activePaletteButton = button;
		_activeColorIndex = colorIndex;
		_activePaletteButton.selected = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPlatteButtonPressed(PaletteButton button, int index)
	{  
		_ActivatePaletteButton(button, index);
		colorChanged.Emit(button.color);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPaletteSelectionButtonItemSelected(int index)
	{  
		PaletteManager.SetActivePaletteByIndex(index);
		PaletteManager.Save();
		
		var palette  = PaletteManager.GetActivePalette();
		_CreateButtons(palette);
		_ActivatePaletteButton(_colorGrid.GetChild(0), 0);
		_AdjustPosition();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnAddPaletteButtonPressed()
	{  
		NewPaletteDialog dialog = GetNode(addNewPaletteDialogPath);
		dialog.duplicate_current_palette = false;
		dialog.GetParent().PopupCentered();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnEditColorButtonPressed()
	{  
		var palette  = PaletteManager.GetActivePalette();
		if(palette.builtin)
		{
			AlertDialog.dialog_text = Tr("ALERT_EDITING_BUILTIN_PALETTE");
			AlertDialog.PopupCentered();
		}
		else//
		{
			Hide();
			EditPaletteDialog editPopup = GetNode(editPaletteDialog);
			editPopup.Setup(PaletteManager.GetActivePalette(), _activeColorIndex);
			editPopup.GetParent().PopupCentered();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnDuplicatePaletteButtonPressed()
	{  
		NewPaletteDialog dialog = GetNode(addNewPaletteDialogPath);
		dialog.duplicate_current_palette = true;
		dialog.GetParent().PopupCentered();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnDeletePaletteButtonPressed()
	{  
		if(PaletteManager.GetActivePalette().builtin)
		{
			AlertDialog.dialog_text = Tr("ALERT_DELETING_BUILTIN_PALETTE");
			AlertDialog.PopupCentered();
		}
		else
		{
			DeletePaletteDialog dialog = GetNode(deletePaletteDialog);
			dialog.GetParent().PopupCentered();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void Toggle()
	{  
		visible = !visible;
		_AdjustPosition();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _AdjustPosition()
	{  
		float colorButtonPosition = _toolbar.GetBrushColorButton().position.x;
		// If palette extends beyond the window
		if(colorButtonPosition + size.x > _toolbar.size.x)
		{
			int sizeOffset = _toolbar.size.x - size.x;
			// If window size is big enough to show the entire Palette (horizontally)
			if(sizeOffset >= 0)
			{
				position.x = sizeOffset;
			}
			else if(_colorGrid.GetCombinedMinimumSize().x < _toolbar.size.x)
			{
				position.x = 0;
			}
			else
			{
				float colorButtonSize = _toolbar.GetBrushColorButton().size.x;
				// Brackets = Distance of window center from left side of color button
				// Distance / size = ratio Where (0 <= ratio <= 1) scrolls through color picker
				// (ratio < 0) clamps to left side of color picker, (ratio > 1) clamps to right side
				float intervalPosition = (_toolbar.scroll_horizontal + _toolbar.size.x / 2 - colorButtonPosition) / colorButtonSize * sizeOffset;
				position.x = Mathf.Clamp(intervalPosition, sizeOffset, 0);
			}
		}
		else if(position.x != colorButtonPosition)
		{
			position.x = colorButtonPosition - _toolbar.scroll_horizontal;
	
	
		}
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class PaletteButton : Control
{
	 
	// -------------------------------------------------------------------------------------------------
	public signal pressed;
	
	// -------------------------------------------------------------------------------------------------
	@onready TextureRect _colorTexture = GetNode("Color");
	@onready TextureRect _selectionTexture = GetNode("Selection");
	
	public bool selected  = false: set = setSelected;
	public var color  = Color.WHITE: set = setColor;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_colorTexture.modulate.a = 0;
		
		guiInput.Connect(_onPalettebuttonGuiInput);
		mouseEntered.Connect(_onPalettebuttonMouseEntered);
		mouseExited.Connect(_onPalettebuttonMouseExited);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetSelected(bool s)
	{  
		selected = s;
		_selectionTexture.modulate = selected ? _GetSelectionColor() : color
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ClearHoverState()
	{  
		if(!selected)
		{
			_selectionTexture.modulate = color;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void SetColor(Color c)
	{  
		color = c;
		_colorTexture.modulate = c;
		if(!selected)
		{
			_selectionTexture.modulate = c;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Color _GetSelectionColor()
	{  
		return Color.BLACK;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Color _GetHoverColor()
	{  
		return Color.BLACK;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPaletteButtonGuiInput(InputEvent event)
	{  
		if(event is InputEventMouseButton && !event.pressed && event.button_index == MOUSEButtonLeft)
		{
			pressed.Emit();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnPaletteButtonMouseEntered()
	{  
		if(!selected)
		{
			_selectionTexture.modulate = _GetHoverColor();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnPaletteButtonMouseExited()
	{  
		_selectionTexture.modulate = selected ? _GetSelectionColor() : color
	
	
	}
	
	
	
}
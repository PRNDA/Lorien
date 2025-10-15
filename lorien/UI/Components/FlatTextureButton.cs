
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class FlatTextureButton : TextureButton
{
	 
	// -------------------------------------------------------------------------------------------------
	[Export] public var hoverTint  = Color.WHITE;
	[Export] public var pressedTint  = Color.WHITE;
	[Export] public Color disabledTint  = new Color(0.4, 0.4, 0.4);
	public Color _normalTint
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_normalTint = selfModulate;
		mouseEntered.Connect(_onMouseEntered);
		mouseExited.Connect(_onMouseExited);
		toggled.Connect(_onToggled);
		_UpdateTint();
		Settings.changed_theme.Connect(_onThemeChanged);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ExitTree()
	{  
		mouseEntered.Disconnect(_onMouseEntered);
		mouseExited.Disconnect(_onMouseExited);
		toggled.Disconnect(_onToggled);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnMouseEntered()
	{  
		CallDeferred("_update_tint");
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnMouseExited()
	{  
		CallDeferred("_update_tint");
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Toggle()
	{  
		buttonPressed = !button_pressed;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnToggled(bool _toggledOn)
	{  
		_UpdateTint();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetIsDisabled(bool value)
	{  
		disabled = value;
		_UpdateTint();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _UpdateTint()
	{  
		if(disabled)
		{
			selfModulate = disabledTint;
		}
		else if(buttonPressed)
		{
			selfModulate = pressedTint;
		}
		else if(IsHovered())
		{
			selfModulate = hoverTint;
		}
		else
		{
			selfModulate = _normalTint;
			
		}
	}
	
	public void _OnThemeChanged(String path)
	{  
		if(path == "dark")
		{
			_normalTint = Color.WHITE;
		}
		else
		{
			_normalTint = Color.BLACK;
		}
		selfModulate = _normalTint;
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class KeybindItem : HBoxContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void ActionRebindRequested(KeybindingsManager action.Action, InputEventKey event);
	
	// -------------------------------------------------------------------------------------------------
	@onready Label _label = GetNode("Label");
	@onready Button _button = GetNode("Button");
	
	KeybindingsManager _action.Action = null;
	public bool _rebinding  = false;
	public int _pressedKeyCounter  = 0;
	public InputEventKey _lastEvent = null;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		Settings.changed_theme.Connect(_onThemeChanged);
		
		_button.pressed.Connect(Func() -> void:
			_lastEvent = null;
			_rebinding = true;
			_button.text = "Press buttons to rebind...";
		);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetAction(KeybindingsManager action.Action)
	{  
		_label.text = action.display_name;
		_button.text = OS.GetKeycodeString(action.event.GetKeycodeWithModifiers());
		_action = action;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _UpdateButtonText()
	{  
		var code  = _lastEvent.GetKeyLabelWithModifiers();
		_button.text = OS.GetKeycodeString(code);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _DoRebind()
	{  
		_UpdateButtonText();
		actionRebindRequested.Emit(_action, _lastEvent);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Input(InputEvent event)
	{  
		if(_rebinding && event is InputEventKey)
		{
			if(event.IsPressed())
			{
				_pressedKeyCounter += 1;
				_lastEvent = event;
				_UpdateButtonText();
			}
			else
			{
				_pressedKeyCounter -= 1;
			
			}
			if(_pressedKeyCounter == 0)
			{
				_rebinding = false;
				_DoRebind();
				
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _OnThemeChanged(String path)
	{  
		String themePath = GD.Str("res://UI/Themes/", path, "/theme.tres");
		String toolBarPath = GD.Str("res://UI/Themes/", path, "/toolbar.tres");
		GD.Print(themePath);
		Theme theme = GD.Load(themePath);
		SetTheme(theme);
		QueueRedraw();
	
	
	}
	
	
	
}
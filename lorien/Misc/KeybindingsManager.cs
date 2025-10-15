
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class KeybindingsManager : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public class Action:
		String name
		String displayName
		InputEventKey event
		
		public String EventLabel()
		{	  
			return event.AsTextKeycode();
	
	// -------------------------------------------------------------------------------------------------
		}
	
	Array _actions[Action]
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		foreach(var action in GetActions())
		{
			var event  = Settings.GetKeybinding(action.name, action.event);
			RebindAction(action, event);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Array[Action] GetActions()
	{  
		if(_actions.IsEmpty())
		{
			foreach(String actionName in InputMap.GetActions())
			{
				if(!action_name.BeginsWith("ui_") && !action_name.BeginsWith("player_"))
				{
					var events  = InputMap.ActionGetEvents(actionName);
					if(events.Size() > 0)
					{
						var event  = events[0];
						event = Settings.GetKeybinding(actionName, event);
						
						var action  = new Action()
						action.event = event;
						action.name = actionName;
						action.display_name = Tr("ACTION_" + actionName);
						_actions.Append(action);
			
					}
				}
			}
		}
		return _actions;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Action GetAction(String actionName)
	{  
		foreach(Action action in _actions)
		{
			if(action.name == actionName)
			{
				return action;
			}
		}
		return null;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Dictionary GetActionMap()
	{  
		Dictionary dict
		foreach(Action action in _actions)
		{
			dict[action.name] = action;
		
		}
		return dict;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RebindAction(Action action, InputEventKey event)
	{  
		action.event = event;
		InputMap.ActionEraseEvents(action.name);
		InputMap.ActionAddEvent(action.name, event);
	
	
	}
	
	
	
}

using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class StatePersistence : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public const string DEFAULTSection 					:= "states"
	public const string WINDOWSize 						:= "window_size"
	public const string WINDOWMaximized 					:= "window_maximized"
	public const string OPENProjects 					:= "open_projects"
	public const string ACTIVEProject 					:= "active_project"
	
	// -------------------------------------------------------------------------------------------------
	public var _configFile  = new ConfigFile()
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_configFile = new ConfigFile()
		_LoadState();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int _LoadState()
	{  
		var err  = _configFile.Load(Config.STATE_PATH);
		if(err == ERRFileNotFound)
		{
		}
		else if(err != OK)
		{
			GD.PrintErr("Failed to load state file");
		
		}
		return err;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int _SaveState()
	{  
		var err  = _configFile.Save(Config.STATE_PATH);
		if(err == ERRFileNotFound)
		{
		}
		else if(err != OK)
		{
			GD.PrintErr("Failed to load state file");
		
		}
		return err;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public System.Object GetValue(String key, System defaultValue.Object = null)
	{  
		return _configFile.GetValue(DEFAULTSection, key, defaultValue);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetValue(String key, System value.Object = null)
	{  
		_configFile.SetValue(DEFAULTSection, key, value);
		_SaveState();
	
	
	}
	
	
	
}
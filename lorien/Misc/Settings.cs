
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Settings : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public const string SETTINGSSection 					:= "settings"
	public const string KEYBINDINGSSection				:= "keybindings"
	
	// -------------------------------------------------------------------------------------------------
	public const string GENERALPressureSensitivity 		:= "general_pressure_sensitvity"
	public const string GENERALConstantPressure			:= "general_constant_pressure"
	public const string GENERALStabilizerStrength		:= "general_stabilizer_strength"
	public const string GENERALDefaultBrushSize 		:= "general_default_brush_size"
	public const string GENERALDefaultProjectDir		:= "general_default_project_dir"
	public const string GENERALLanguage					:= "general_language"
	public const string GENERALToolPressure				:= "general_tool_pressure"
	public const string GENERALTabletDriver 			:= "general_tablet_driver"
	public const string COLORPaletteUuidLastUsed		:= "general_color_palette_uuid_last_used" // TODO: move this to state.cfg
	
	// -------------------------------------------------------------------------------------------------
	public const string APPEARANCETheme 					:= "appearance_theme"
	public const string APPEARANCEUiScaleMode  		:= "appearance_ui_scale_mode"
	public const string APPEARANCEUiScale				:= "appearance_ui_scale"
	public const string APPEARANCEGridPattern			:= "appearance_grid_pattern"
	public const string APPEARANCEGridSize				:= "appearance_grid_size"
	public const string APPEARANCECanvasColor 			:= "appearance_canvas_color"
	
	// -------------------------------------------------------------------------------------------------
	public const string RENDERINGForegroundFps			:= "rendering_foreground_fps"
	public const string RENDERINGBackgroundFps			:= "rendering_background_fps"
	public const string RENDERINGBrushRounding			:= "rendering_brush_rounding"
	
	// -------------------------------------------------------------------------------------------------
	public var _configFile  = new ConfigFile()
	public var _i18n  = new I18nParser()
	public PackedStringArray locales
	public PackedStringArray languageNames
	
	//--------------------------------------------------------------------------------------------------
	[Signal] delegate void ChangedTheme(String path);
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_configFile = new ConfigFile()
		_LoadSettings();
		ReloadLocales();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ReloadLocales()
	{  
		var parseResult  = _i18n.ReloadLocales();
		TranslationServer.SetLocale(GetValue(GENERALLanguage, "en"));
		locales = parseResult.locales;
		languageNames = parseResult.language_names;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int _LoadSettings()
	{  
		var err  = _configFile.Load(Config.CONFIG_PATH);
		if(err == ERRFileNotFound)
		{
		}
		else if(err != OK)
		{
			GD.PrintErr("Failed to load settings file");
		
		}
		return err;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int _SaveSettings()
	{  
		var err  = _configFile.Save(Config.CONFIG_PATH);
		if(err == ERRFileNotFound)
		{
		}
		else if(err != OK)
		{
			GD.PrintErr("Failed to save settings file");
		
		}
		return err;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public System.Object GetValue(String key, System defaultValue.Object = null)
	{  
		return _configFile.GetValue(SETTINGSSection, key, defaultValue);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetValue(String key, System value.Object = null)
	{  
		_configFile.SetValue(SETTINGSSection, key, value);
		_SaveSettings();
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public InputEventKey GetKeybinding(String actionName, System defaultValue.Object = null)
	{  
		return _configFile.GetValue(KEYBINDINGSSection, actionName, defaultValue);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetKeybinding(String actionName, InputEventKey event)
	{  
		_configFile.SetValue(KEYBINDINGSSection, actionName, event);
		_SaveSettings();
	
	
	}
	
	
	
}
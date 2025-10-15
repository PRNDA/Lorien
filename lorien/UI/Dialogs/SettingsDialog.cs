
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class SettingsDialog : PanelContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var KEYBINDItem = GD.Load("res://UI/Components/KeybindItem.tscn");
	
	// -------------------------------------------------------------------------------------------------
	public const int THEMEDarkIndex 	:= 0
	public const int THEMELightIndex := 1
	
	public const int GRIDPatternDotsIndex 	:= 0
	public const int GRIDPatternLinesIndex 	:= 1
	public const int GRIDPatternNoneIndex 	:= 2
	
	public const int UIScaleAutoIndex := 0
	public const int UIScaleCustomIndex := 1
	
	public const int BRUSHStrokeCapFlat 	:= 0
	public const int BRUSHStrokeCapRound 	:= 1
	
	// -------------------------------------------------------------------------------------------------
	public signal uiScaleChanged;
	[Signal] delegate void CanvasColorChanged(Color color);
	[Signal] delegate void GridSizeChanged(int size);
	[Signal] delegate void GridPatternChanged(Types pattern.GridPattern);
	[Signal] delegate void ConstantPressureChanged(bool state);
	
	
	// -------------------------------------------------------------------------------------------------
	@onready Button _generalTab = %GeneralTab
	@onready Button _appearanceTab = %AppearanceTab
	@onready Button _renderingTab = %RenderingTab
	@onready Button _keybindingsTab = %KeybindingsTab
	@onready ScrollContainer _generalContainer = %GeneralContainer
	@onready ScrollContainer _appearanceContainer = %AppearanceContainer
	@onready ScrollContainer _renderingContainer = %RenderingContainer
	@onready ScrollContainer _keybindingsContainer = %KeybindingsContainer
	
	@onready SpinBox _pressureSensitivity = %PressureSensitivity
	@onready CheckBox _constantPressure = %ConstantPressure
	@onready SpinBox _brushSize = %DefaultBrushSize
	@onready SpinBox _toolPressure = %DefaultToolPressure
	@onready SpinBox _stabilizerStrength = %StabilizerStrength
	@onready LineEdit _projectDir = %DefaultProjectDir
	@onready OptionButton _language = %Language
	@onready OptionButton _tabletDriver = %TabletDriver
	@onready OptionButton _theme = %Theme
	@onready ColorPickerButton _canvasColor= %CanvasColor
	@onready OptionButton _uiScaleMode = %UIScaleOptions
	@onready SpinBox _uiScale = %UIScale
	@onready SpinBox _gridSize = %GridSize
	@onready OptionButton _gridPattern = %GridPattern
	@onready SpinBox _foregroundFps = %ForgroundFramerate
	@onready SpinBox _backgroundFps = %BackgroundFramerate
	@onready OptionButton _brushRounding = %BrushRounding
	@onready VBoxContainer _keybindItemList = %KeybindItemList
	@onready Label _restartLabel = %RestartLabel
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_SetValues();
		GetParent().close_requested.Connect(GetParent().hide);
		_EnableTab(_generalTab, _generalContainer);
		
		_pressureSensitivity.value_changed.Connect(_onPressureSensitivityChanged);
		_constantPressure.toggled.Connect(_onConstantPressureToggled);
		_stabilizerStrength.value_changed.Connect(_onStabilizerStrengthChanged);
		_brushSize.value_changed.Connect(_onDefaultBrushSizeChanged);
		_toolPressure.value_changed.Connect(_onDefaultToolPressureChanged);
		_projectDir.text_changed.Connect(_onDefaultProjectDirChanged);
		_language.item_selected.Connect(_onLanguageSelected);
		_tabletDriver.item_selected.Connect(_onTabletDriverSelected);
		_theme.item_selected.Connect(_onThemeSelected);
		_uiScaleMode.item_selected.Connect(_onUiScaleModeSelected);
		_uiScale.value_changed.Connect(_onUiScaleChanged);
		_canvasColor.color_changed.Connect(_onCanvasColorChanged);
		_gridPattern.item_selected.Connect(_onGridPatternSelected);
		_gridSize.value_changed.Connect(_onGridSizeChanged);
		_brushRounding.item_selected.Connect(_onBrushRoundingSelected);
		_foregroundFps.value_changed.Connect(_onForegroundFpsChanged);
		_backgroundFps.value_changed.Connect(_onBackgroundFpsChanged);
		
		_generalTab.pressed.Connect(Func() -> _enableTab Void(_generalTab, _generalContainer));
		_appearanceTab.pressed.Connect(Func() -> _enableTab Void(_appearanceTab, _appearanceContainer));
		_renderingTab.pressed.Connect(Func() -> _enableTab Void(_renderingTab, _renderingContainer));
		_keybindingsTab.pressed.Connect(Func() -> _enableTab Void(_keybindingsTab, _keybindingsContainer));
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SetValues()
	{  
		int brushSize = Settings.GetValue(Settings.GENERAL_DEFAULT_BRUSH_SIZE, Config.DEFAULT_BRUSH_SIZE);
		String projectDir = Settings.GetValue(Settings.GENERAL_DEFAULT_PROJECT_DIR, "");
		String locale = Settings.GetValue(Settings.GENERAL_LANGUAGE, "en");
		String driver = Settings.GetValue(Settings.GENERAL_TABLET_DRIVER, DisplayServer.TabletGetCurrentDriver());
		float toolPressure = Settings.GetValue(Settings.GENERAL_TOOL_PRESSURE, Config.DEFAULT_TOOL_PRESSURE);
		float pressureSensitivity = Settings.GetValue(Settings.GENERAL_PRESSURE_SENSITIVITY, Config.DEFAULT_PRESSURE_SENSITIVITY);
		bool constantPressure = Settings.GetValue(Settings.GENERAL_CONSTANT_PRESSURE, Config.DEFAULT_CONSTANT_PRESSURE);
		float stabilizerStrength = Settings.GetValue(Settings.GENERAL_STABILIZER_STRENGTH, Config.DEFAULT_STABILIZER_STRENGTH);
		
		Color canvasColor = Settings.GetValue(Settings.APPEARANCE_CANVAS_COLOR, Config.DEFAULT_CANVAS_COLOR);
		Types uiTheme.UITheme = Settings.GetValue(Settings.APPEARANCE_THEME, Config.DEFAULT_APPEARANCE_THEME);
		float uiScale = Settings.GetValue(Settings.APPEARANCE_UI_SCALE, Config.DEFAULT_UI_SCALE);
		Types uiScaleMode.UIScale = Settings.GetValue(Settings.APPEARANCE_UI_SCALE_MODE, Config.DEFAULT_UI_SCALE_MODE);
		Types gridPattern.GridPattern = Settings.GetValue(Settings.APPEARANCE_GRID_PATTERN, Config.DEFAULT_GRID_PATTERN);
		int gridSize = Settings.GetValue(Settings.APPEARANCE_GRID_SIZE, Config.DEFAULT_GRID_SIZE);
		
		int foregroundFps = Settings.GetValue(Settings.RENDERING_FOREGROUND_FPS, Config.DEFAULT_FOREGROUND_FPS);
		int backgroundFps = Settings.GetValue(Settings.RENDERING_BACKGROUND_FPS, Config.DEFAULT_BACKGROUND_FPS);
		
		switch( uiTheme)
		{
			case Types.UITheme.DARK: _theme.selected = THEMEDarkIndex;
				break;
			case Types.UITheme.LIGHT: _theme.selected = THEMELightIndex;
	
				break;
		}
		switch( uiScaleMode) 
		{
			case Types.UIScale.AUTO: 
				_uiScaleMode.selected = UIScaleAutoIndex;
				_uiScale.SetEditable(false);
				break;
			case Types.UIScale.CUSTOM: 
				_uiScaleMode.selected = UIScaleCustomIndex;
				_uiScale.SetEditable(true);
			
				break;
		}
		_SetLanguages(locale);
		_SetTabletDrivers(driver);
		_SetRounding();
		_SetKeybindings();
		_SetUiScaleRange();
		
		_constantPressure.button_pressed = constantPressure;
		_pressureSensitivity.value = pressureSensitivity;
		_stabilizerStrength.value = stabilizerStrength;
		_brushSize.value = brushSize;
		_toolPressure.value = toolPressure;
		_canvasColor.color = canvasColor;
		_gridSize.value = gridSize;
		switch( gridPattern)
		{
			case Types.GridPattern.DOTS: _gridPattern.selected = GRIDPatternDotsIndex;
				break;
			case Types.GridPattern.LINES: _gridPattern.selected = GRIDPatternLinesIndex;
				break;
			case Types.GridPattern.NONE: _gridPattern.selected = GRIDPatternNoneIndex;
				break;
		}
		_projectDir.text = projectDir;
		_foregroundFps.value = foregroundFps;
		_backgroundFps.value = backgroundFps;
		_uiScale.value = uiScale;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SetRounding()
	{  
		_brushRounding.selected = Settings.GetValue(
			Settings.RENDERING_BRUSH_ROUNDING, 
			Config.DEFAULT_BRUSH_ROUNDING
		);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _EnableTab(Button tab, Control container)
	{  
		_generalTab.modulate = Color.WHITE;
		_appearanceTab.modulate = Color.WHITE;
		_renderingTab.modulate = Color.WHITE;
		_keybindingsTab.modulate = Color.WHITE;
		tab.modulate = new Color("92ffe4");
		
		_generalContainer.Hide();
		_appearanceContainer.Hide();
		_renderingContainer.Hide();
		_keybindingsContainer.Hide();
		container.Show();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SetLanguages(String currentLocale)
	{  
		// Technically, Settings.language_names is useless from here on out, but I figure it's probably
		// gonna come in handy in the future
		Array sortedLanguages  = new Array(Settings.language_names);
		var unsortedLanguages  = sortedLanguages.Duplicate();
		// English appears at the top, so it mustn't be sorted alphabetically with the rest
		sortedLanguages.Erase("English");
		sortedLanguages.Sort();
		
		// Add English before the rest + a separator so that it doesn't look weird for the alphabetical 
		// order to start after it
		_language.AddItem("English", unsortedLanguages.Find("English"));
		_language.AddSeparator();
		foreach(String lang in sortedLanguages)
		{
			_language.AddItem(lang, unsortedLanguages.Find(lang));
		
		// Set selected
		}
		Array id  = new Array(Settings.locales).Find(currentLocale);
		_language.selected = _language.GetItemIndex(id);
	
	//--------------------------------------------------------------------------------------------------
	}
	
	public void _SetTabletDrivers(String currentDriver)
	{  
		foreach(int i in DisplayServer.TabletGetDriverCount())
		{
			var driver  = DisplayServer.TabletGetDriverName(i);
	
			_tabletDriver.AddItem(driver);
			if(currentDriver == driver)
			{
				_tabletDriver.selected = i;
		
	//--------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _SetKeybindings()
	{  
		foreach(KeybindingsManager action.Action in KeybindingsManager.GetActions())
		{
			KeybindItem item = KEYBINDItem.Instantiate();
			item.action_rebind_requested.Connect(_onActionKeybindingChanged);
			_keybindItemList.AddChild(item);
			item.SetAction(action);
	
	//--------------------------------------------------------------------------------------------------
		}
	}
	
	public void _SetUiScaleRange()
	{  
		var ss  = DisplayServer.ScreenGetSize();
		float viewportWidth = ProjectSettings.GetSetting("display/window/size/viewport_width");
		float viewportHeight = ProjectSettings.GetSetting("display/window/size/viewport_height");
		float screenScaleMax = (ss.x * ss.y) / (viewportWidth * viewportHeight);
		float screenScaleMin = ss.x / viewportWidth;
		_uiScale.min_value = Mathf.Max(screenScaleMin / 2, 0.5);
		_uiScale.max_value = screenScaleMax + 1.5;
	
	//--------------------------------------------------------------------------------------------------
	}
	
	public float GetMaxUiScale()
	{  
		return _uiScale.max_value;
	
	//--------------------------------------------------------------------------------------------------
	}
	
	public float GetMinUiScale()
	{  
		return _uiScale.min_value;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnDefaultBrushSizeChanged(int value)
	{  
		Settings.SetValue(Settings.GENERAL_DEFAULT_BRUSH_SIZE, (int)(value));
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCanvasColorChanged(Color color)
	{  
		Settings.SetValue(Settings.APPEARANCE_CANVAS_COLOR, color);
		canvasColorChanged.Emit(color);
		//emit_signal("canvas_color_changed", color)
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnGridSizeChanged(int value)
	{  
		Settings.SetValue(Settings.APPEARANCE_GRID_SIZE, value);
		gridSizeChanged.Emit(value);
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnGridPatternSelected(int index)
	{  
		int pattern = Types.GridPattern.NONE;
		switch( index)
		{
			case GRIDPatternDotsIndex: 	pattern = Types.GridPattern.DOTS;
				break;
			case GRIDPatternLinesIndex: 	pattern = Types.GridPattern.LINES;
				break;
		}
		Settings.SetValue(Settings.APPEARANCE_GRID_PATTERN, pattern);
		gridPatternChanged.Emit(pattern);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnPressureSensitivityChanged(float value)
	{  
		Settings.SetValue(Settings.GENERAL_PRESSURE_SENSITIVITY, value);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnDefaultProjectDirChanged(String text)
	{  
		text = text.Replace("\\", "/");
		
		if(DirAccess.DirExistsAbsolute(text))
		{
			Settings.SetValue(Settings.GENERAL_DEFAULT_PROJECT_DIR, text);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnForegroundFpsChanged(int value)
	{  
		Settings.SetValue(Settings.RENDERING_FOREGROUND_FPS, value);
	
		// Settings FPS so user instantly Sees fps Change else fps only changes after unfocusing
		Engine.max_fps = value;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBackgroundFpsChanged(int value)
	{  
		// Background Fps need to be a minimum of 5 so you can smoothly reopen the window
		Settings.SetValue(Settings.RENDERING_BACKGROUND_FPS, value);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnThemeSelected(int index)
	{  
		Types uiTheme.UITheme
		switch( index)
		{
			case THEMEDarkIndex: uiTheme = Types.UITheme.DARK;
				break;
			case THEMELightIndex: uiTheme = Types.UITheme.LIGHT;
		
				break;
		}
		String themeName = Types.UIThemeArray[index];
		
		Settings.SetValue(Settings.APPEARANCE_THEME, index);
		Settings.changed_theme.Emit(themeName);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushRoundingSelected(int index)
	{  
		switch( index)
		{
			case BRUSHStrokeCapFlat:
				Settings.SetValue(Settings.RENDERING_BRUSH_ROUNDING, Types.BrushRoundingType.FLAT);
				break;
			case BRUSHStrokeCapRound:
				Settings.SetValue(Settings.RENDERING_BRUSH_ROUNDING, Types.BrushRoundingType.ROUNDED);
				break;
		}
		_restartLabel.Show();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnLanguageSelected(int idx)
	{  
		var id  = _language.GetItemId(idx);
		String locale = Settings.locales[id];
		
		Settings.SetValue(Settings.GENERAL_LANGUAGE, locale);
		TranslationServer.SetLocale(locale);
		GlobalSignals.language_changed.Emit();
		_restartLabel.Show();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnTabletDriverSelected(int idx)
	{  
		var driver  = _tabletDriver.GetItemText(idx);
		Settings.SetValue(Settings.GENERAL_TABLET_DRIVER, driver);
		DisplayServer.TabletSetCurrentDriver(driver);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnUiScaleModeSelected(int index)
	{  
		switch( index)
		{
			case UIScaleAutoIndex:
				_uiScale.SetEditable(false);
				Settings.SetValue(Settings.APPEARANCE_UI_SCALE_MODE, Types.UIScale.AUTO);
				break;
			case UIScaleCustomIndex:
				_uiScale.SetEditable(true);
				Settings.SetValue(Settings.APPEARANCE_UI_SCALE_MODE, Types.UIScale.CUSTOM);
				break;
		}
		uiScaleChanged.Emit();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnUiScaleChanged(float value)
	{  
		Settings.SetValue(Settings.APPEARANCE_UI_SCALE, value);
		uiScaleChanged.Emit();
		_restartLabel.Show();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnDefaultToolPressureChanged(float value)
	{  
		Settings.SetValue(Settings.GENERAL_TOOL_PRESSURE, value);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnStabilizerStrengthChanged(float value)
	{  
		Settings.SetValue(Settings.GENERAL_STABILIZER_STRENGTH, value);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnConstantPressureToggled(bool buttonPressed)
	{  
		Settings.SetValue(Settings.GENERAL_CONSTANT_PRESSURE, buttonPressed);
		constantPressureChanged.Emit(buttonPressed)
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnActionKeybindingChanged(KeybindingsManager action.Action, InputEventKey event)
	{  
		KeybindingsManager.RebindAction(action, event);
		Settings.SetKeybinding(action.name, action.event);
		GlobalSignals.keybinding_changed.Emit(action);
	
	
	}
	
	
	
}
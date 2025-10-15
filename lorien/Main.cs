
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Main : Control
{
	 
	// -------------------------------------------------------------------------------------------------
	@onready InfiniteCanvas _canvas = GetNode("InfiniteCanvas");
	@onready InfiniteCanvasGrid _canvasGrid = GetNode("InfiniteCanvas/SubViewport/Grid");
	@onready Statusbar _statusbar = GetNode("Statusbar");
	@onready Menubar _menubar = GetNode("Topbar/Menubar");
	@onready Toolbar _toolbar = GetNode("Topbar/Toolbar");
	@onready FileDialog _fileDialog = GetNode("FileDialog");
	@onready FileDialog _exportDialog = GetNode("ExportDialog");
	@onready Window _aboutWindow = GetNode("AboutWindow");
	@onready Window _settingsWindow = GetNode("SettingsWindow");
	@onready SettingsDialog _settingsDialog = GetNode("SettingsWindow/SettingsDialog");
	@onready ColorPalettePicker _brushColorPicker = GetNode("BrushColorPicker");
	@onready MainMenu _mainMenu = GetNode("MainMenu");
	@onready Window _unsavedChangesWindow = GetNode("UnsavedChangesWindow");
	@onready UnsavedChangesDialog _unsavedChangesDialog = GetNode("UnsavedChangesWindow/UnsavedChangesDialog");
	@onready Window _newPaletteWindow = GetNode("NewPaletteWindow");
	@onready NewPaletteDialog _newPaletteDialog = GetNode("NewPaletteWindow/NewPaletteDialog");
	@onready DeletePaletteDialog _deletePaletteDialog = GetNode("DeletePaletteWindow/DeletePaletteDialog");
	@onready Window _deletePaletteWindow = GetNode("DeletePaletteWindow");
	@onready Window _editPaletteWindow = GetNode("EditPaletteWindow");
	@onready EditPaletteDialog _editPaletteDialog = GetNode("EditPaletteWindow/EditPaletteDialog");
	
	public int _lastInputTime  = 0;
	public bool _uiVisible  = true ;
	public bool _exitRequested  = false;
	public Project _dirtyProjectToClose = null;
	public bool _playerEnabled  = false;
	
	public signal fileDialogFinished;
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		// Init stuff
		GD.Randomize();
		Engine.max_fps = Settings.GetValue(Settings.RENDERING_FOREGROUND_FPS, Config.DEFAULT_FOREGROUND_FPS);
		GetWindow().title = "Lorien v%s" % Config.VERSION_STRING;
		GetTree().auto_accept_quit = false;
	
		var docsFolder  = OS.GetSystemDir(OS.SYSTEM_DIR_DOCUMENTS);
		_fileDialog.current_dir = Settings.GetValue(Settings.GENERAL_DEFAULT_PROJECT_DIR, docsFolder);
		_exportDialog.current_dir = Settings.GetValue(Settings.GENERAL_DEFAULT_PROJECT_DIR, docsFolder);
		
		// Set tablet driver
		String driver = Settings.GetValue(Settings.GENERAL_TABLET_DRIVER, DisplayServer.TabletGetCurrentDriver());
		DisplayServer.TabletSetCurrentDriver(driver);
		
		// Signals
		GetWindow().files_dropped.Connect(_onFilesDropped);
		
		_canvas.mouse_entered.Connect(_onInfinitecanvasMouseEntered);
		_canvas.mouse_exited.Connect(_onInfinitecanvasMouseExited);
		
		_brushColorPicker.closed.Connect(_onBrushcolorpickerClosed);
		_brushColorPicker.color_changed.Connect(_onBrushcolorpickerColorChanged);
		
		_newPaletteDialog.new_palette_created.Connect(_onNewpalettedialogNewPaletteCreated);
		_deletePaletteDialog.palette_deleted.Connect(_onDeletepalettedialogPaletteDeleted);
		_editPaletteDialog.palette_changed.Connect(_onEditpalettedialogPaletteChanged);
		
		_toolbar.undo_action.Connect(_onUndoAction);
		_toolbar.redo_action.Connect(_onRedoAction);
		_toolbar.clear_canvas.Connect(_onClearCanvas);
		_toolbar.open_project.Connect(_onOpenProject);
		_toolbar.toggle_brush_color_picker.Connect(_onToggleBrushColorPicker);
		_toolbar.new_project.Connect(_onCreateNewProject);
		_toolbar.save_project.Connect(_onSaveProject);
		_toolbar.brush_size_changed.Connect(_onBrushSizeChanged);
		_toolbar.tool_changed.Connect(_onToolChanged);
		
		_menubar.create_new_project.Connect(_onCreateNewProject);
		_menubar.project_selected.Connect(_onProjectSelected);
		_menubar.project_closed.Connect(_onProjectClosed);
		
		_mainMenu.open_project.Connect(_onOpenProject);
		_mainMenu.save_project.Connect(_onSaveProject);
		_mainMenu.save_project_as.Connect(_onSaveProjectAs);
		_mainMenu.open_settings_dialog.Connect(_onOpenSettingsDialog);
		_mainMenu.open_url.Connect(_onOpenUrl);
		_mainMenu.open_about_dialog.Connect(_onOpenAboutDialog);
		_mainMenu.export_svg.Connect(_exportSvg);
		_mainMenu.quit.Connect(_onQuit);
		
		_unsavedChangesDialog.save_changes.Connect(_onSaveUnsavedChanges);
		_unsavedChangesDialog.discard_changes.Connect(_onDiscardUnsavedChanges);
		
		_exportDialog.file_selected.Connect(_onExportConfirmed);
		
		_settingsDialog.ui_scale_changed.Connect(_onScaleChanged);
		_settingsDialog.grid_size_changed.Connect(_onGridSizeChanged);
		_settingsDialog.grid_pattern_changed.Connect(_onGridPatternChanged);
		_settingsDialog.canvas_color_changed.Connect(_onCanvasColorChanged);
		_settingsDialog.constant_pressure_changed.Connect(_onConstantPressureChanged);
		
		Settings.changed_theme.Connect(_onThemeChanged);
		
		// Initialize scale
		_OnScaleChanged();
		
		// Create the default project
		_CreateActiveDefaultProject();
		
		// Open project passed as CLI argument
		foreach(String arg in OS.GetCmdlineArgs())
		{
			if(Utils.IsValidLorienFile(arg))
			{
				_OnOpenProject(arg);
		
		// Apply state from previous session
			}
		}
		_ApplyState();
		
		// Set theme
		var themeIndex = Settings.GetValue(Settings.APPEARANCE_THEME, Config.DEFAULT_APPEARANCE_THEME);
		String themeName = Types.UIThemeArray[themeIndex];
		Settings.changed_theme.Emit(themeName);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public async void _Notification(int what)
	{  
		if(NOTIFICATIONWmCloseRequest == what)
		{
			_OnQuit();
		}
		else if(NOTIFICATIONApplicationFocusIn == what)
		{
			Engine.max_fps = Settings.GetValue(Settings.RENDERING_FOREGROUND_FPS, Config.DEFAULT_FOREGROUND_FPS);
			if(!_is_mouse_on_ui() && _canvas != null && !is_dialog_open())
			{
				await GetTree().CreateTimer(0.12).timeout
				_canvas.Enable();
				
			}
		}
		else if(NOTIFICATIONApplicationFocusOut == what)
		{
			Engine.max_fps = Settings.GetValue(Settings.RENDERING_BACKGROUND_FPS, Config.DEFAULT_BACKGROUND_FPS);
			if(_canvas != null)
			{
				_canvas.Disable();
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _ExitTree()
	{  
		_menubar.RemoveAllTabs();
		ProjectManager.RemoveAllProjects();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Process(float delta)
	{  
		// Lower fps if user is idle
		var idle  = (Time.GetTicksMsec() - _lastInputTime) > Config.BACKGROUND_IDLE_TIME_THRESHOLD;
		if(!_player_enabled && !_canvas.IsDrawing() && idle)
		{
			Engine.max_fps = Settings.GetValue(Settings.RENDERING_BACKGROUND_FPS, Config.DEFAULT_BACKGROUND_FPS);
		
		// Upate statusbar
		}
		_statusbar.SetStrokeCount(_canvas.info.stroke_count);
		_statusbar.SetPointCount(_canvas.info.point_count);
		_statusbar.SetPressure(_canvas.info.current_pressure);
		_statusbar.SetCameraPosition(_canvas.GetCameraOffset());
		_statusbar.SetCameraZoom(_canvas.GetCameraZoom());
		_statusbar.SetFps(Engine.GetFramesPerSecond());
		
		// Update tab title
		Project activeProject = ProjectManager.GetActiveProject();
		if(activeProject != null)
		{
			_menubar.UpdateTabTitle(activeProject);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _UnhandledInput(InputEvent event)
	{  
		// Idle time over; let's set the fps high again
		_lastInputTime = Time.GetTicksMsec();
		Engine.max_fps = Settings.GetValue(Settings.RENDERING_FOREGROUND_FPS, Config.DEFAULT_FOREGROUND_FPS);
		
		if(!is_dialog_open())
		{
			if(Utils.IsActionPressed("toggle_player", event))
			{
				_TogglePlayer();
			
			}
			if(!_player_enabled)
			{
				if(Utils.IsActionPressed("shortcut_new_project", event))
				{
					_OnCreateNewProject();
				}
				else if(Utils.IsActionPressed("shortcut_open_project", event))
				{
					_toolbar._OnOpenProjectPressed();
				}
				else if(Utils.IsActionPressed("shortcut_save_project", event))
				{
					_OnSaveProject();
				}
				else if(Utils.IsActionPressed("shortcut_close_project", event))
				{
					if(ProjectManager.GetProjectCount() > 0)
					{
						_OnProjectClosed(ProjectManager.GetActiveProject().id);
					}
				}
				else if(Utils.IsActionPressed("shortcut_export_project", event))
				{
					_ExportSvg();
				}
				else if(Utils.IsActionPressed("shortcut_quit", event))
				{
					_OnQuit();
				}
				else if(Utils.IsActionPressed("shortcut_undo", event))
				{
					_OnUndoAction();
				}
				else if(Utils.IsActionPressed("shortcut_redo", event))
				{
					_OnRedoAction();
				}
				else if(Utils.IsActionPressed("shortcut_brush_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.BRUSH);
				}
				else if(Utils.IsActionPressed("shortcut_rectangle_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.RECTANGLE);
				}
				else if(Utils.IsActionPressed("shortcut_circle_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.CIRCLE);
				}
				else if(Utils.IsActionPressed("shortcut_line_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.LINE);
				}
				else if(Utils.IsActionPressed("shortcut_eraser_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.ERASER);
				}
				else if(Utils.IsActionPressed("shortcut_select_tool", event))
				{
					_toolbar.EnableTool(Types.Tool.SELECT);
				}
				else if(Utils.IsActionPressed("toggle_zen_mode", event))
				{
					_ToggleZenMode();
				}
				else if(Utils.IsActionPressed("toggle_fullscreen", event))
				{
					_ToggleFullscreen();
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _TogglePlayer()
	{  
		_playerEnabled = !_player_enabled;
		_canvas.EnablePlayer(_playerEnabled);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SaveState()
	{  
		// Open projects
		Array openProjects[String]
		foreach(Project project in ProjectManager.GetOpenProjects())
		{
			openProjects.Append(project.filepath);
		}
		StatePersistence.SetValue(StatePersistence.OPEN_PROJECTS, openProjects);
		
		// Active project
		var activeProjectPath  = ProjectManager.GetActiveProject().filepath;
		StatePersistence.SetValue(StatePersistence.ACTIVE_PROJECT, activeProjectPath);
		
		// Window related stuff
		StatePersistence.SetValue(StatePersistence.WINDOW_SIZE, GetWindow().size);
		StatePersistence.SetValue(StatePersistence.WINDOW_MAXIMIZED, (GetWindow().mode == Window.MODE_MAXIMIZED));
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public async void _ApplyState()
	{  
		// Window related stuff
		bool isMaximized = StatePersistence.GetValue(StatePersistence.WINDOW_MAXIMIZED, false);
		Vector2 defaultWinSize  = new Vector2(1440, 810);
		Vector2 winSize = StatePersistence.GetValue(StatePersistence.WINDOW_SIZE, defaultWinSize);
		
		if(isMaximized)
		{
			GetWindow().mode = (true) ? Window.MODE_MAXIMIZED : Window.MODE_WINDOWED
		}
		else
		{
			GetWindow().size = winSize;
			GetWindow().MoveToCenter();
		}
		await GetTree().CreateTimer(0.12).timeout
		
		// Open projects
		Array openProjects = StatePersistence.GetValue(StatePersistence.OPEN_PROJECTS, new Array());
		foreach(String path in openProjects)
		{
			_OnOpenProject(path);
				
		// Active project
		}
		String activeProjectPath = StatePersistence.GetValue(StatePersistence.ACTIVE_PROJECT, "");
		var activeProject  = ProjectManager.GetOpenProjectByFilepath(activeProjectPath);
		if(activeProject != null)
		{
			_MakeProjectActive(activeProject);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnQuit()
	{  
		if(ProjectManager.HasUnsavedChanges())
		{
			_exitRequested = true;
			_unsavedChangesWindow.PopupCentered();
		}
		else
		{
			_SaveState();
			GetTree().Quit();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _ToggleZenMode()
	{  
		_uiVisible = !_ui_visible;
		_menubar.GetParent().visible = _uiVisible;
		_menubar.visible = _uiVisible;
		_statusbar.visible = _uiVisible;
		_toolbar.visible = _uiVisible;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnFilesDropped(PackedStringArray files)
	{  
		foreach(String file in files)
		{
			if(Utils.IsValidLorienFile(file))
			{
				_OnOpenProject(file);
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _MakeProjectActive(Project project)
	{  
		ProjectManager.MakeProjectActive(project);
		_canvas.UseProject(project);
		
		if(!_menubar.HasTab(project))
		{
			_menubar.MakeTab(project);
		}
		_menubar.SetTabActive(project);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool _IsMouseOnUi()
	{  
		var onUi  = Utils.IsMouseInControl(_menubar);
		onUi = onUi || Utils.IsMouseInControl(_toolbar);
		onUi = onUi || Utils.IsMouseInControl(_statusbar);
		onUi = onUi || Utils.IsMouseOnWindow(_fileDialog);
		onUi = onUi || Utils.IsMouseOnWindow(_aboutWindow);
		onUi = onUi || Utils.IsMouseOnWindow(_settingsWindow);
		onUi = onUi || Utils.IsMouseInControl(_brushColorPicker);
		onUi = onUi || Utils.IsMouseOnWindow(_newPaletteWindow);
		onUi = onUi || Utils.IsMouseOnWindow(_editPaletteWindow);
		onUi = onUi || Utils.IsMouseOnWindow(_deletePaletteWindow);
		return onUi;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool IsDialogOpen()
	{  
		return _aboutWindow.visible || _settingsWindow.visible || \
				_newPaletteWindow.visible || _editPaletteWindow.visible || \
				_deletePaletteWindow.visible || _fileDialog.visible || \
				_unsavedChangesWindow.visible || AlertDialog.visible;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _CreateActiveDefaultProject()
	{  
		Project defaultProject = ProjectManager.AddProject();
		_MakeProjectActive(defaultProject);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SaveProject(Project project)
	{  
		var metaData  = ProjectMetadata.MakeDict(_canvas);
		project.meta_data = metaData;
		ProjectManager.SaveProject(project);
		_menubar.UpdateTabTitle(project);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCreateNewProject()
	{  
		_CreateActiveDefaultProject();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnProjectSelected(int projectId)
	{  
		Project project = ProjectManager.GetProjectById(projectId);
		_MakeProjectActive(project);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnProjectClosed(int projectId)
	{  
		// Ask the user to save changes
		Project project = ProjectManager.GetProjectById(projectId);
		if(project.dirty)
		{
			_dirtyProjectToClose = project;
			_unsavedChangesWindow.PopupCentered();
		}
		else
		{
			_CloseProject(projectId);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _CloseProject(int projectId)
	{  
		Project activeProject = ProjectManager.GetActiveProject();
		Project project = ProjectManager.GetProjectById(projectId);
		var activeProjectClosed  = activeProject.id == project.id;
		
		// Remove project
		ProjectManager.RemoveProject(project);
		_menubar.RemoveTab(project);
		
		// Choose new project if active tab was closed
		if(activeProjectClosed)
		{
			if(ProjectManager.GetProjectCount() == 0)
			{
				_CreateActiveDefaultProject();
			}
			else
			{
				int newProjectId = _menubar.GetFirstProjectId();
				Project newProject = ProjectManager.GetProjectById(newProjectId);
				_MakeProjectActive(newProject);
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _ToggleFullscreen()
	{  
		switch( GetWindow().mode)
		{
			case Window.MODE_EXCLUSIVE_FULLSCREEN:
			case Window.MODE_FULLSCREEN:
				GetWindow().mode = Window.MODE_WINDOWED;
				break;
			case _:
				GetWindow().mode = Window.MODE_FULLSCREEN;
	
	// -------------------------------------------------------------------------------------------------
				break;
		}
	}
	
	public void _OnBrushColorChanged(Color brushColor)
	{  
		_canvas.SetBrushColor(brushColor);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushSizeChanged(int brushSize)
	{  
		_canvas.SetBrushSize(brushSize);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnGridSizeChanged(int gridSize)
	{  
		_canvasGrid.SetGridSize(gridSize);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnGridPatternChanged(int pattern)
	{  
		_canvasGrid.SetGridPattern(pattern);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCanvasColorChanged(Color canvasColor)
	{  
		_canvas.SetBackgroundColor(canvasColor);
		_canvasGrid.SetCanvasColor(canvasColor);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnClearCanvas()
	{  
		_canvas.Clear() ;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool _OnOpenProject(String filepath)
	{  
		// Check if file exists
		if(!FileAccess.FileExists(filepath))
		{
			return false;
		
		}
		Project project = ProjectManager.GetOpenProjectByFilepath(filepath);
		Project activeProject = ProjectManager.GetActiveProject();
		
		// Project already open. Just switch to tab
		if(project != null)
		{
			if(project != activeProject)
			{
				_MakeProjectActive(project);
			}
			return true;
		
		// Remove/Replace active project if !changed && Unsaved (default project)
		}
		if(activeProject.filepath.IsEmpty() && !active_project.dirty)
		{
			ProjectManager.RemoveProject(activeProject);
			_menubar.RemoveTab(activeProject);
		
		// Create && open it
		}
		project = ProjectManager.AddProject(filepath);
		_MakeProjectActive(project);
		
		return true;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public async void _OnSaveProjectAs()
	{  
		Project activeProject = ProjectManager.GetActiveProject();
		_canvas.Disable();
		_fileDialog.file_mode = FileDialog.FILE_MODE_SAVE_FILE;
		_fileDialog.Invalidate();
		_fileDialog.current_file = activeProject.filepath.GetFile();
		_fileDialog.file_selected.Connect(_onFileSelectedToSaveProject);
		_fileDialog.close_requested.Connect(_onFileDialogClosed);
		_fileDialog.canceled.Connect(_onFileDialogCanceled);
		_fileDialog.PopupCentered();
		await fileDialogFinished
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnSaveProject()
	{  
		Project activeProject = ProjectManager.GetActiveProject();
		if(activeProject.filepath.IsEmpty())
		{
			_canvas.Disable();
			_fileDialog.file_mode = FileDialog.FILE_MODE_SAVE_FILE;
			_fileDialog.Invalidate();
			_fileDialog.file_selected.Connect(_onFileSelectedToSaveProject);
			_fileDialog.close_requested.Connect(_onFileDialogClosed);
			_fileDialog.canceled.Connect(_onFileDialogCanceled);
			_fileDialog.PopupCentered();
		}
		else
		{
			_SaveProject(activeProject);
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnFileDialogCanceled()
	{  
		fileDialogFinished.Emit();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnFileDialogClosed()
	{  
		_fileDialog.disfile_selected.Connect(_onFileSelectedToSaveProject);
		_fileDialog.disclose_requested.Connect(_onFileDialogClosed);
		fileDialogFinished.Emit();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnFileSelectedToSaveProject(String filepath)
	{  
		Project activeProject = ProjectManager.GetActiveProject();
		activeProject.filepath = filepath;
		Await(_SaveProject(activeProject));
		fileDialogFinished.Emit();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCanvasBackgroundChanged(Color color)
	{  
		_canvas.SetBackgroundColor(color);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnUndoAction()
	{  
		Project project = ProjectManager.GetActiveProject();
		if(project.undo_redo.HasUndo())
		{
			project.undo_redo.Undo();
			
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnRedoAction()
	{  
		Project project = ProjectManager.GetActiveProject();
		if(project.undo_redo.HasRedo())
		{
			project.undo_redo.Redo() ;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnToolChanged(int toolType)
	{  
		_canvas.UseTool(toolType);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnSaveUnsavedChanges()
	{  
		if(_exitRequested)
		{
			foreach(var project in ProjectManager.GetOpenProjects())
			{
				ProjectManager.MakeProjectActive(project);
				if(project.filepath.IsEmpty() && project.loaded && project.dirty)
				{
					Await(_OnSaveProjectAs());
				}
				else if(!project.filepath.IsEmpty() && project.loaded && project.dirty)
				{
					Await(_OnSaveProject());
				}
			}
			_SaveState();
			GetTree().Quit();
		}
		else
		{
			if(_dirtyProjectToClose != null)
			{
				ProjectManager.SaveProject(_dirtyProjectToClose);
				_CloseProject(_dirtyProjectToClose.id);
				_dirtyProjectToClose = null;
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _OnDiscardUnsavedChanges()
	{  
		if(_exitRequested)
		{
			_SaveState();
			GetTree().Quit();
		}
		else
		{
			if(_dirtyProjectToClose != null)
			{
				_CloseProject(_dirtyProjectToClose.id);
				_dirtyProjectToClose = null;
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _OnOpenAboutDialog()
	{  
		_aboutWindow.Popup();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnOpenSettingsDialog()
	{  
		_settingsWindow.Popup();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public async void _OnOpenUrl(String url)
	{  
		OS.ShellOpen(url);
		await GetTree().CreateTimer(0.1).timeout
		_canvas.Disable();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnInfiniteCanvasMouseEntered()
	{  
		if(!is_dialog_open() && !_is_mouse_on_ui())
		{
			_canvas.Enable();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnInfiniteCanvasMouseExited()
	{  
		_canvas.Disable();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnExportConfirmed(String path)
	{  
		switch( path.GetExtension())
		{
			{"svg",
				Project project = ProjectManager.GetActiveProject();
				if(project != null)
				{
					var background  = _canvas.GetBackgroundColor();
					var svg  = new SvgExporter()
					svg.ExportSvg(project.strokes, background, path);
				}
			case _:
				GD.PrintErr("Unsupported format");
		
				break;
		}
		if(!is_dialog_open() && !_is_mouse_on_ui())
		{
			_canvas.Enable();
	
	// --------------------------------------------------------------------------------------------------
		}
	}}
	
	public void _ExportSvg()
	{  
		_exportDialog.filters = new Array(){"*.svg ; Scalable Vector graphics"};
		_exportDialog.current_file = "lorien.svg";
		_exportDialog.Popup();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnToggleBrushColorPicker()
	{  
		_brushColorPicker.Toggle();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushColorPickerColorChanged(Color color)
	{  
		_toolbar.SetBrushColor(color);
		_canvas.SetBrushColor(color);
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushColorPickerClosed()
	{  
		if(!_is_mouse_on_ui())
		{
			_canvas.Enable();
	
	// --------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnNewPaletteDialogNewPaletteCreated(Palette palette)
	{  
		PaletteManager.SetActivePalette(palette);
		_brushColorPicker.UpdatePalettes();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _UpdateBrushColor()
	{  
		int colorIndex = Mathf.Min(_brushColorPicker.GetActiveColorIndex(), 
			PaletteManager.GetActivePalette().colors.Size() - 1);
		_brushColorPicker.UpdatePalettes(colorIndex);
		_toolbar.SetBrushColor(_brushColorPicker.GetActiveColor());
		_canvas.SetBrushColor(_brushColorPicker.GetActiveColor());
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnEditPaletteDialogPaletteChanged()
	{  
		_UpdateBrushColor();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnDeletePaletteDialogPaletteDeleted()
	{  
		_UpdateBrushColor();
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnScaleChanged()
	{  
		int autoScale = Settings.GetValue(Settings.APPEARANCE_UI_SCALE_MODE, Config.DEFAULT_UI_SCALE_MODE);
		float newScale
		switch( autoScale)
		{
			case Types.UIScale.AUTO:   newScale = _GetPlatformUiScale();
				break;
			case Types.UIScale.CUSTOM: newScale = Settings.GetValue(Settings.APPEARANCE_UI_SCALE, Config.DEFAULT_UI_SCALE);
				break;
		}
		newScale = Mathf.Clamp(newScale, _settingsDialog.GetMinUiScale(), _settingsDialog.GetMaxUiScale());
		
		// TODO(gd4): the whole scaling stuff changed a lot in Godot 4; need to figure this out later.
		// See: https://www.reddit.com/r/godot/comments/14h4iir/how_can_i_set_the_stretch_mode_and_aspect_in/
		GetTree().root.content_scale_factor = newScale;
		GetWindow().min_size = Config.MIN_WINDOW_SIZE * newScale;
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnConstantPressureChanged(bool enable)
	{  
		_canvas.EnableConstantPressure(enable);
			
	// --------------------------------------------------------------------------------------------------
	}
	
	public float _GetPlatformUiScale()
	{  
		String platform = OS.GetName();
		float scl
		switch( platform)
		{
			{"OSX",     scl = DisplayServer.ScreenGetScale()
			{"Windows", scl = DisplayServer.ScreenGetDpi() / 96.0;
			case _:         scl = _GetGeneralUiScale();
				break;
		}
		return scl;
	
	// --------------------------------------------------------------------------------------------------
	}}}
	
	public float _GetGeneralUiScale()
	{  
		// Adapted from Godot EditorSettings::GetAutoDisplayScale()
		// https://github.com/godotengine/godot/blob/3.x/editor/editor_settings.cpp
		int smallestDimension = Mathf.Min(DisplayServer.ScreenGetSize().x, DisplayServer.ScreenGetSize().y);
		if(DisplayServer.ScreenGetDpi() >= 192 && smallestDimension >= 1400)
		{
			return Config.DEFAULT_UI_SCALE * 2;
		}
		else if(smallestDimension >= 1700)
		{
			return Config.DEFAULT_UI_SCALE * 1.5;
		}
		return Config.DEFAULT_UI_SCALE;
	
	// --------------------------------------------------------------------------------------------------
	}
	
	public void _OnThemeChanged(String path)
	{  
		String themePath = GD.Str("res://UI/Themes/", path, "/theme.tres");
		String toolBarPath = GD.Str("res://UI/Themes/", path, "/toolbar.tres");
		GD.Print(themePath);
		Theme theme = GD.Load(themePath);
		StyleBoxFlat toolbarTheme = GD.Load(toolBarPath);
		SetTheme(theme);
		_toolbar.SetTheme(theme);
		_toolbar.AddThemeStyleboxOverride("panel", toolbarTheme);
		_toolbar.QueueRedraw();
		_statusbar.SetTheme(theme);
		_statusbar.QueueRedraw();
		_menubar.SetTheme(theme);
		_menubar.QueueRedraw();
		_mainMenu.SetTheme(theme);
		GD.Print(_settingsDialog);
		_settingsDialog.SetTheme(theme);
		_settingsDialog.QueueRedraw();
		QueueRedraw();
		GD.Print(theme);
	
	
	}
	
	
	
}
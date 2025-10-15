
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Toolbar : ScrollContainer
{
	 
	public signal newProject;
	[Signal] delegate void OpenProject(String filepath);
	public signal saveProject;
	public signal clearCanvas;
	public signal undoAction;
	public signal redoAction;
	public signal toggleBrushColorPicker;
	[Signal] delegate void BrushSizeChanged(float size);
	[Signal] delegate void ToolChanged(Types t.Tool);
	
	// -------------------------------------------------------------------------------------------------
	public static readonly Color BUTTONHoverColor = new Color("50ffd6");
	public static readonly Color BUTTONClickColor = new Color("50ffd6");
	public const var BUTTONNormalColor = Color.WHITE;
	
	// -------------------------------------------------------------------------------------------------
	@export NodePath fileDialogPath
	
	@onready FlatTextureButton _newButton = GetNode("Console/Left/NewFileButton");
	@onready FlatTextureButton _saveButton = GetNode("Console/Left/SaveFileButton");
	@onready FlatTextureButton _openButton = GetNode("Console/Left/OpenFileButton");
	@onready FlatTextureButton _undoButton = GetNode("Console/Left/UndoButton");
	@onready FlatTextureButton _redoButton = GetNode("Console/Left/RedoButton");
	@onready Button _colorButton = GetNode("Console/Left/ColorButton");
	@onready Label _brushSizeLabel = GetNode("Console/Left/BrushSizeLabel");
	@onready HSlider _brushSizeSlider = GetNode("Console/Left/BrushSizeSlider");
	@onready FlatTextureButton _toolBtnBrush = GetNode("Console/Left/BrushToolButton");
	@onready FlatTextureButton _toolBtnRectangle = GetNode("Console/Left/RectangleToolButton");
	@onready FlatTextureButton _toolBtnCircle = GetNode("Console/Left/CircleToolButton");
	@onready FlatTextureButton _toolBtnLine = GetNode("Console/Left/LineToolButton");
	@onready FlatTextureButton _toolBtnEraser = GetNode("Console/Left/EraserToolButton");
	@onready FlatTextureButton _toolBtnSelection = GetNode("Console/Left/SelectionToolButton");
	
	public FlatTextureButton _lastActiveToolButton
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		// Set inintial values
		int brushSize = Settings.GetValue(Settings.GENERAL_DEFAULT_BRUSH_SIZE, Config.DEFAULT_BRUSH_SIZE);
		_brushSizeLabel.text = GD.Str(brushSize);
		_brushSizeSlider.value = brushSize;
		_lastActiveToolButton = _toolBtnBrush;
		
		// Tooltips (dynamic because they include keybindings)
		foreach(KeybindingsManager action.Action in KeybindingsManager.GetActions())
		{
			_OnKeybindingChanged(action);
		
		// Signals
		}
		ProjectManager.active_project_changed.Connect(_onActiveProjectChanged);
		GlobalSignals.keybinding_changed.Connect(_onKeybindingChanged);
		
		_newButton.pressed.Connect(Func() -> newProject void.Emit());
		_undoButton.pressed.Connect(Func() -> undoAction void.Emit());
		_redoButton.pressed.Connect(Func() -> redoAction void.Emit());
		_openButton.pressed.Connect(_onOpenProjectPressed);
		_saveButton.pressed.Connect(Func() -> saveProject void.Emit());
		_colorButton.pressed.Connect(Func() -> toggleBrushColorPicker void.Emit());
		_brushSizeSlider.value_changed.Connect(_onBrushSizeChanged);
		_toolBtnBrush.pressed.Connect(_onBrushToolPressed);
		_toolBtnRectangle.pressed.Connect(_onRectangleToolPressed);
		_toolBtnCircle.pressed.Connect(_onCircleToolPressed);
		_toolBtnLine.pressed.Connect(_onLineToolPressed);
		_toolBtnEraser.pressed.Connect(_onEraserToolPressed);
		_toolBtnSelection.pressed.Connect(_onSelectToolPressed);
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void EnableTool(Types toolType.Tool)
	{  
		TextureButton btn
		switch( toolType)
		{
			case Types.Tool.BRUSH: btn = _toolBtnBrush;
				break;
			case Types.Tool.LINE: btn = _toolBtnLine;
				break;
			case Types.Tool.ERASER: btn = _toolBtnEraser;
				break;
			case Types.Tool.SELECT: btn = _toolBtnSelection;
				break;
			case Types.Tool.RECTANGLE: btn = _toolBtnRectangle;
				break;
			case Types.Tool.CIRCLE: btn = _toolBtnCircle;
		
				break;
		}
		btn.Toggle();
		_ChangeActiveToolButton(btn);
		toolChanged.Emit(toolType);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetBrushColor(Color color)
	{  
		_colorButton.Get("theme_override_styles/normal").bg_color = color;
		var lum  = color.r * 0.2126 + color.g * 0.7152 + color.b * 0.0722;
		var textColor  = lum > 0.4 ? Color.BLACK : Color.WHITE	
		_colorButton.Set("theme_override_colors/font_color", textColor);
		_colorButton.Set("theme_override_colors/font_hover_color", textColor);
		_colorButton.Set("theme_override_colors/font_pressed_color", textColor);
		_colorButton.Set("theme_override_colors/font_focus_color", textColor);
		_colorButton.text = "#" + color.ToHtml(false);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Control GetBrushColorButton()
	{  
		return _colorButton;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnKeybindingChanged(KeybindingsManager action.Action)
	{  
		var label  = action.EventLabel();
		string fmt  = "%s (%s)";
		switch( action.name)
		{
			{"shortcut_new_project", _newButton.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_NEW_FILE")}, label]
			{"shortcut_open_project", _openButton.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_OPEN_FILE")}, label]
			{"shortcut_save_project", _saveButton.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_SAVE_FILE")}, label]
			{"shortcut_undo", _undoButton.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_UNDO")}, label]
			{"shortcut_redo", _redoButton.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_REDO")}, label]
			{"shortcut_brush_tool", _toolBtnBrush.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_BRUSH_TOOL")}, label]
			{"shortcut_rectangle_tool", _toolBtnRectangle.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_RECTANGLE_TOOL")}, label]
			{"shortcut_circle_tool", _toolBtnCircle.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_CIRCLE_TOOL")}, label]
			{"shortcut_line_tool", _toolBtnLine.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_LINE_TOOL")}, label]
			{"shortcut_eraser_tool", _toolBtnEraser.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_ERASER_TOOL")}, label]
			{"shortcut_select_tool", _toolBtnSelection.tooltip_text = fmt % [Tr("TOOLBAR_TOOLTIP_SELECT_TOOL")}, label]
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnOpenProjectPressed()
	{  
		FileDialog fileDialog = GetNode(fileDialogPath);
		fileDialog.file_mode = FileDialog.FILE_MODE_OPEN_FILE;
		fileDialog.file_selected.Connect(_onProjectSelectedToOpen);
		fileDialog.close_requested.Connect(_onFileDialogClosed);
		fileDialog.Invalidate();
		fileDialog.PopupCentered();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnProjectSelectedToOpen(String filepath)
	{  
		openProject.Emit(filepath);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnFileDialogClosed()
	{  
		FileDialog fileDialog = GetNode(fileDialogPath);
		Utils.RemoveSignalConnections(fileDialog, "file_selected");
		Utils.RemoveSignalConnections(fileDialog, "close_requested");
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushSizeChanged(float value)
	{  
		var newSize  = (int)(value)
		_brushSizeLabel.text = "%d" % newSize;
		brushSizeChanged.Emit(newSize);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnBrushToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnBrush);
		toolChanged.Emit(Types.Tool.BRUSH);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnRectangleToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnRectangle);
		toolChanged.Emit(Types.Tool.RECTANGLE);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnCircleToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnCircle);
		toolChanged.Emit(Types.Tool.CIRCLE)	;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnLineToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnLine);
		toolChanged.Emit(Types.Tool.LINE);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnEraserToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnEraser);
		toolChanged.Emit(Types.Tool.ERASER);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnSelectToolPressed()
	{  
		_ChangeActiveToolButton(_toolBtnSelection);
		toolChanged.Emit(Types.Tool.SELECT);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ChangeActiveToolButton(TextureButton btn)
	{  
		if(_lastActiveToolButton != null)
		{
			_lastActiveToolButton.Toggle();
		}
		_lastActiveToolButton = btn;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnActiveProjectChanged(Project previousProject, Project currentProject)
	{  
		_UpdateUndoRedoButtons();
		
		if(previousProject != null)
		{
			previousProject.dirtied.Disconnect(_onProjectDirtied);
			previousProject.undo_redo.version_changed.Disconnect(_onUndoOrRedoOccured);
		
		}
		if(currentProject != null)
		{
			currentProject.dirtied.Connect(_onProjectDirtied);
			currentProject.undo_redo.version_changed.Connect(_onUndoOrRedoOccured);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _OnProjectDirtied()
	{  
		_UpdateUndoRedoButtons();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnUndoOrRedoOccured()
	{  
		_UpdateUndoRedoButtons();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _UpdateUndoRedoButtons()
	{  
		Project activeProject = ProjectManager.GetActiveProject();
		if(activeProject == null)
		{
			_undoButton.SetIsDisabled(true);
			_redoButton.SetIsDisabled(true);
			return;
		
		}
		_undoButton.SetIsDisabled(!active_project.undo_redo.HasUndo());
		_redoButton.SetIsDisabled(!active_project.undo_redo.HasRedo());
	
	
	}
	
	
	
}
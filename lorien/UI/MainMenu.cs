
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class MainMenu : PopupMenu
{
	 
	// -------------------------------------------------------------------------------------------------
	public signal openAboutDialog;
	public signal openSettingsDialog;
	[Signal] delegate void OpenUrl(String url);
	[Signal] delegate void OpenProject(String filepath);
	public signal saveProject;
	public signal saveProjectAs;
	public signal exportSvg;
	public signal quit;
	
	// -------------------------------------------------------------------------------------------------
	public const int ITEMOpen 		:= 0
	public const int ITEMSave 		:= 1
	public const int ITEMSaveAs 		:= 2
	public const int ITEMExport 		:= 3
	public const int ITEMSettings 	:= 4
	public const int ITEMManual 		:= 5
	public const int ITEMBugTracker 	:= 6
	public const int ITEMAbout 		:= 7
	public const int ITEMQuit 		:= 8
	
	// -------------------------------------------------------------------------------------------------
	@export NodePath fileDialogPath
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_SetItems();
		
		idPressed.Connect(_onItemPressed);
		GlobalSignals.language_changed.Connect(_setItems);
		GlobalSignals.keybinding_changed.Connect(Func(KeybindingsManager action.Action) -> void: 
			_SetItems();
		);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SetItems()
	{  
		Clear();
		
		var openAction  = KeybindingsManager.GetAction("shortcut_open_project");
		var saveAction  = KeybindingsManager.GetAction("shortcut_save_project");
		var exportAction  = KeybindingsManager.GetAction("shortcut_export_project");
		var quitAction  = KeybindingsManager.GetAction("shortcut_quit");
		
		AddItem(Tr("MENU_OPEN"), ITEMOpen, openAction.event.GetKeycodeWithModifiers());
		AddItem(Tr("MENU_SAVE"), ITEMSave, saveAction.event.GetKeycodeWithModifiers());
		AddItem(Tr("MENU_SAVE_AS"), ITEMSaveAs);
		AddItem(Tr("MENU_EXPORT"), ITEMExport, exportAction.event.GetKeycodeWithModifiers());
		AddItem(Tr("MENU_SETTINGS"), ITEMSettings);
		AddSeparator();
		AddItem(Tr("MENU_MANUAL"), ITEMManual);
		AddItem(Tr("MENU_BUG_TRACKER"), ITEMBugTracker);
		AddItem(Tr("MENU_ABOUT"), ITEMAbout);
		AddItem(Tr("MENU_QUIT"), ITEMQuit, quitAction.event.GetKeycodeWithModifiers());
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _OnItemPressed(int id)
	{  
		switch( id)
		{
			case ITEMOpen: _OnOpenProject()
				break;
			case ITEMSave: saveProject.Emit()
				break;
			case ITEMSaveAs: saveProjectAs.Emit()
				break;
			case ITEMExport: exportSvg.Emit()
				break;
			case ITEMSettings: openSettingsDialog.Emit()
				break;
			case ITEMManual: openUrl.Emit("https://github.com/mbrlabs/lorien/blob/main/docs/manuals/manual_v0.6.0.md")
				break;
			case ITEMBugTracker: openUrl.Emit("https://github.com/mbrlabs/lorien/issues")
				break;
			case ITEMAbout: openAboutDialog.Emit()
				break;
			case ITEMQuit: quit.Emit()
	
	// -------------------------------------------------------------------------------------------------
				break;
		}
	}
	
	public void _OnOpenProject()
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
	
	
	}
	
	
	
}
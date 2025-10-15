
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Menubar : Panel
{
	 
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void ProjectSelected(int projectId);
	[Signal] delegate void ProjectClosed(int projectId);
	public signal createNewProject;
	
	// -------------------------------------------------------------------------------------------------
	@onready TextureButton _menuButton = GetNode("Left/MenuButton");
	@onready TextureButton _newFileButton = GetNode("Left/NewFileButton");
	@onready TabBar _tabBar = GetNode("Left/TabBar");
	
	@export NodePath _mainMenuPath
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_menuButton.pressed.Connect(_onMenuButtonPressed);
		
		_newFileButton.pressed.Connect(Func() -> void:
			createNewProject.Emit();
		);
		
		_tabBar.tab_close_pressed.Connect(Func(int index) -> void:
			var project  = _tabBar.GetTabMetadata(index) as Project;
			_tabBar.RemoveTab(index);
			projectClosed.Emit(project.id);
		);
		
		_tabBar.tab_clicked.Connect(Func(int index) -> void:
			var project  = _tabBar.GetTabMetadata(index) as Project;
			projectSelected.Emit(project.id);
		);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void MakeTab(Project project)
	{  
		_tabBar.AddTab(project.GetSceneFilePath());
		_tabBar.SetTabMetadata(_tabBar.tab_count - 1, project);
		_UpdateTabbarSize();
	 
	// ------------------------------------------------------------------------------------------------
	}
	
	public bool HasTab(Project project)
	{  
		foreach(int i in _tabBar.tab_count)
		{
			var p  = _tabBar.GetTabMetadata(i) as Project;
			if(project == p)
			{
				return true;
			}
		}
		return false;
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void RemoveTab(Project project)
	{  
		foreach(int i in _tabBar.tab_count)
		{
			var p  = _tabBar.GetTabMetadata(i) as Project;
			if(project == p)
			{
				_tabBar.RemoveTab(i);
				_UpdateTabbarSize();
				return;
	
	
	// ------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void RemoveAllTabs()
	{  
		_tabBar.ClearTabs();
		_UpdateTabbarSize();
	
	// ------------------------------------------------------------------------------------------------
	}
	
	public void UpdateTabTitle(Project project)
	{  
		foreach(int i in _tabBar.tab_count)
		{
			var p  = _tabBar.GetTabMetadata(i) as Project;
			if(project == p)
			{
				var newTitle  = project.GetSceneFilePath();
				if(project.dirty)
				{
					if(newTitle == "PROJECT_NAME_UNTITLED")
					{
						newTitle = "PROJECT_NAME_UNTITLED_UNSAVED";
					}
					else
					{
						newTitle += " (*)";
					}
				}
				_tabBar.SetTabTitle(i, newTitle);
				_UpdateTabbarSize();
				return;
	
	// ------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void SetTabActive(Project project)
	{  
		foreach(int i in _tabBar.tab_count)
		{
			var p  = _tabBar.GetTabMetadata(i) as Project;
			if(project == p)
			{
				_tabBar.current_tab = i;
				return;
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _OnMenuButtonPressed()
	{  
		MainMenu menu = GetNode(_mainMenuPath);
		menu.PopupOnParent(_menuButton.GetRect());
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int GetFirstProjectId()
	{  
		if(_tabBar.tab_count == 0)
		{
			return -1;
		}
		else
		{
			var project  = _tabBar.GetTabMetadata(0) as Project;
			return project.id;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void _UpdateTabbarSize()
	{  
		int width  = 0;
		foreach(int i in _tabBar.tab_count)
		{
			width += _tabBar.GetTabRect(i).size.x;
			
		}
		_tabBar.custom_minimum_size.x = Mathf.Min(width, GetViewportRect().size.x - 128);
	
	
	}
	
	
	
}
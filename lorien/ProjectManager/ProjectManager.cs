
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class ProjectManager : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void ActiveProjectChanged(Project previousProject, Project currentProject);
	
	Array _openProjects[Project]
	
	public Project _activeProject:
		Set(value):
			if(_activeProject == value)
			{
				return;
			}
			Project previousProject = _activeProject;
			_activeProject = value;
			activeProjectChanged.Emit(previousProject, _activeProject);
	
	// -------------------------------------------------------------------------------------------------
	public void ReadProjectList()
	{  
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void MakeProjectActive(Project project)
	{  
		if(!project.loaded)
		{
			_LoadProject(project);
		}
		_activeProject = project;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Project GetActiveProject()
	{  
		return _activeProject;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveProject(Project project)
	{  
		var index  = _openProjects.Find(project);
		if(index >= 0)
		{
			_openProjects.RemoveAt(index);
		
		}
		if(project == _activeProject)
		{
			_activeProject = null;
		
		}
		project.Clear();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveAllProjects()
	{  
		foreach(var project in _openProjects)
		{
			RemoveProject(project);
		}
		_openProjects.Clear();
		_activeProject = null;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Project AddProject(String filepath = "")
	{  
		// Check if already open
		if(!filepath.IsEmpty())
		{
			var p  = GetOpenProjectByFilepath(filepath);
			if(p != null)
			{
				PrintDebug("Project already in open project list");
				return p;
		
			}
		}
		var project  = new Project()
		project.id = _openProjects.Size();
		project.filepath = filepath;
		project.loaded = project.filepath.IsEmpty() ;// empty/unsaved/new projects are loaded by definition
		_openProjects.Append(project);
		return project;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SaveProject(Project project)
	{  
		Serializer.SaveProject(project);
		project.dirty = false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SaveAllProjects()
	{  
		foreach(var p in _openProjects)
		{
			if(!p.filepath.IsEmpty() && p.loaded && p.dirty)
			{
				SaveProject(p);
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void _LoadProject(Project project)
	{  
		if(!project.loaded)
		{
			Serializer.LoadProject(project);
			project.loaded = true;
		}
		else
		{
			PrintDebug("Trying to load already loaded project");
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Project GetOpenProjectByFilepath(String filepath)
	{  
		foreach(Project p in _openProjects)
		{
			if(p.filepath == filepath)
			{
				return p;
			}
		}
		return null;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Project GetProjectById(int id)
	{  
		foreach(Project p in _openProjects)
		{
			if(p.id == id)
			{
				return p;
			}
		}
		return null;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool HasUnsavedChanges()
	{  
		foreach(Project p in _openProjects)
		{
			if(p.dirty)
			{
				return true; 
			}
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool HasUnsavedProjects()
	{  
		foreach(Project p in _openProjects)
		{
			if(p.dirty && p.filepath.IsEmpty())
			{
				return true;
			}
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int GetProjectCount()
	{  
		return _openProjects.Size();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool IsActiveProject(Project project)
	{  
		return _activeProject == project;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Array[Project] GetOpenProjects()
	{  
		return _openProjects;
	
	
	}
	
	
	
}
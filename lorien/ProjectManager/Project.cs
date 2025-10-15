
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Project : Godot.Object
{
	 
	// Emitted whenever something marks the project as dirty, even if it's already dirty.
	public signal dirtied;
	
	int id // this is used at runtime only && will !be persisted; project ids are !garanteed to be the same between restarts
	public UndoRedo undoRedo
	
	public bool dirty  = false:
		Set(value):
			dirty = value;
			if(value == true)
			{
				dirtied.Emit();
	
			}
	public bool loaded  = false;
	
	public String filepath
	public Dictionary metaData
	Array strokes[BrushStroke]
	
	// -------------------------------------------------------------------------------------------------
	public void _Init()
	{  
		undoRedo = new UndoRedo()
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Notification(int what)
	{  
		if(what == NOTIFICATIONPredelete)
		{
			if(undoRedo != null)
			{
				undoRedo.Free();
	
	// -------------------------------------------------------------------------------------------------
			}
		}
	}
	
	public void Clear()
	{  
		undoRedo.Free();
		undoRedo = null;
		metaData.Clear();
		strokes.Clear();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void AddStroke(BrushStroke stroke)
	{  
		strokes.Append(stroke);
		dirty = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveLastStroke()
	{  
		if(!strokes.IsEmpty())
		{
			strokes.PopBack();
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public String GetSceneFilePath()
	{  
		if(filepath.IsEmpty())
		{
			return "PROJECT_NAME_UNTITLED";
		}
		return filepath.GetFile();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String _ToString()
	{  
		return "%s: id: %d, loaded: %s, dirty: %s" % [filepath, id, loaded, dirty]
	
	
	}
	
	
	
}
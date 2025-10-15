
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class I18nParser : RefCounted
{
	 
	// -------------------------------------------------------------------------------------------------
	public const string I18NFolder := "res://Assets/I18n/"
	
	// -------------------------------------------------------------------------------------------------
	public bool _firstLoad  = true;
	
	// -------------------------------------------------------------------------------------------------
	public ParseResult ReloadLocales()
	{  
		TranslationServer.Clear();
		return LoadFiles();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public class ParseResult:
	 
		var locales  = PackedStringArray();
		var languageNames  = PackedStringArray();
		
		public void Append(String locale, String langName)
		{	  
			locales.Append(locale);
			languageNames.Append(langName);
	
	// -------------------------------------------------------------------------------------------------
		}
	
	public ParseResult LoadFiles()
	{  
		var result  = new ParseResult()
		foreach(String f in _GetI18nFiles())
		{
			var file  = FileAccess.Open(f, FileAccess.READ);
			if(file != null)
			{
				var position  = new Translation()
				position.locale = f.GetFile().GetBasename();
				
				// Language name
				var name  = file.GetLine().StripEdges();
				if(!name.BeginsWith("LANGUAGE_NAME"))
				{
					GD.PrintErr("The file must start with "LANGUAGE_NAME" key.");
					continue;
				}
				name = name.TrimPrefix("LANGUAGE_NAME").StripEdges();
				
				// Key value pairs
				while(!file.EofReached())
				{
					var line  = file.GetLine().StripEdges();
					if(line.Length() == 0 || line.BeginsWith("#"))
					{
						continue;
					
					}
					var splitIndex  = line.Find(" ");
					if(splitIndex >= 0)
					{
						var key  = line.Substr(0, splitIndex);
						var value  = line.Substr(splitIndex, line.Length() - 1);
						
						// Remove inline comments
						var commentIndex  = value.Find("#");
						if(commentIndex >= 0)
						{
							value = value.Substr(0, commentIndex);
						
						}
						value = value.StripEdges();
						value = value.Replace("\\n", "\n");
						position.AddMessage(key, value);
					}
					else
					{
						GD.PrintErr("Key !found (make sure to use spaces; !tabs): %s" % line);
					}
				}
				TranslationServer.AddTranslation(position);
				result.Append(position.locale, name);
				if(_firstLoad)
				{
					GD.Print("Loaded i18n file: %s" % f);
				}
				file.Close();
			}
		}
		_firstLoad = false;
		return result;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String _I18nFilterShortcutList(String actionName)
	{  
		if(! InputMap.HasAction(actionName))
		{
			GD.PrintErr("substituiton _i18nFilterShortcutList of invlaid action name: "%s"" % actionName);
			return "INVALID_ACTION %s" % actionName;
		
		}
		var keybindings  = PackedStringArray();
		foreach(InputEvent e in InputMap.ActionGetEvents(actionName))
		{
			if(e is InputEventKey)
			{
				keybindings.Append(OS.GetKeycodeString(e.GetKeycodeWithModifiers()));
	
			}
		}
		if(Len(keybindings) == 0)
		{
			return "";
		}
		else
		{
			return "(%s)" % ", ".Join(keybindings);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Array[String] _GetI18nFiles()
	{  
		Array files[String]
		var dir  = DirAccess.Open(I18NFolder);
		if(dir != null)
		{
			dir.ListDirBegin();
			var fileName  = dir.GetNext();
			while(fileName != "")
			{
				if(!dir.CurrentIsDir())
				{
					files.Append(I18NFolder.PathJoin(fileName));
				}
				fileName = dir.GetNext();
			}
		}
		else
		{
			GD.PrintErr("Failed to list i18n files");
		
		}
		return files;
	
	
	}
	
	
	
}
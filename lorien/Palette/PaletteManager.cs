
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class PaletteManager : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public const var DEAFULTPalette := GD.Load("res://Palette/default_palette.tres")
	public const int UUIDLength := 32
	public const string UUIDDefaultPalette := "defaultpalette"
	public const string KEYName := "name"
	public const string KEYColors := "colors"
	
	// -------------------------------------------------------------------------------------------------
	public class PaletteSorter:
		public bool SortDescending(Palette a, Palette b)
		{	  
			return a.name < b.name;
	
	// -------------------------------------------------------------------------------------------------
		}
	
	Array palettes[Palette]
	public int _activePaletteIndex
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_LoadPalettes();
		_Sort();
		
		// Activate last used palette
		String activePaletteUuid = Settings.GetValue(
			Settings.COLOR_PALETTE_UUID_LAST_USED, UUIDDefaultPalette
		);
		
		var index  = _FindPaletteIndexByUuid(activePaletteUuid);
		if(index < 0)
		{
			index = _FindPaletteIndexByUuid(UUIDDefaultPalette);
		}
		SetActivePaletteByIndex(index);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool Save()
	{  
		var file  = new ConfigFile()
		foreach(Palette p in palettes)
		{
			if(!p.builtin)
			{
				file.SetValue(p.uuid, KEYName, p.name);
				file.SetValue(p.uuid, KEYColors, p.colors);
			}
		}
		return file.Save(Config.PALETTES_PATH) == OK;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public Palette CreateCustomPalette(String paletteName)
	{  
		var palette  = new Palette()
		palette.name = paletteName;
		palette.builtin = false;
		palette.uuid = Utils.GenerateUuid(UUIDLength);
		palette.colors = PackedColorArray(new Array(){Color.WHITE, Color.BLACK});
		palettes.Append(palette);
		_Sort();
		
		return palette;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Palette DuplicatePalette(Palette palette, String newPaletteName)
	{  
		var newPalette  = new Palette()
		newPalette.name = newPaletteName;
		newPalette.builtin = false;
		newPalette.colors = palette.colors ;// TODO: make sure this is passed by-value
		palettes.Append(newPalette);
		_Sort();
		
		return newPalette;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool RemovePalette(Palette palette)
	{  
		if(!palette.builtin)
		{
			var index  = _FindPaletteIndexByUuid(palette.uuid);
			if(index >= 0)
			{
				if(index == _activePaletteIndex)
				{
					_activePaletteIndex = 0;
				}
				palettes.RemoveAt(index);
				return true;
			}
		}
		return false;
			
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetActivePaletteByIndex(int index)
	{  
		if(index < palettes.Size())
		{
			Settings.SetValue(Settings.COLOR_PALETTE_UUID_LAST_USED, palettes[index].uuid);
			_activePaletteIndex = index;
		}
		else
		{
			GD.PrintErr("Invalid palette index: %d" % index);
			
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void SetActivePalette(Palette palette)
	{  
		var index  = _FindPaletteIndexByUuid(palette.uuid);
		if(index >= 0)
		{
			Settings.SetValue(Settings.COLOR_PALETTE_UUID_LAST_USED, palette.uuid);
			_activePaletteIndex = index;
		}
		else
		{
			GD.PrintErr("Cold !find palette: %s" % palette.name);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public Palette GetActivePalette()
	{  
		return palettes[_activePaletteIndex];
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int GetActivePaletteIndex()
	{  
		return _activePaletteIndex;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _Sort()
	{  
		palettes.SortCustom(Callable(PaletteSorter, "sort_descending"));
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public int _FindPaletteIndexByUuid(String uuid)
	{  
		int index  = 0;
		foreach(Palette p in palettes)
		{
			if(p.uuid == uuid)
			{
				return index;
			}
			index += 1;
		}
		return -1;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool _LoadPalettes()
	{  
		// Built-in palette
		palettes.Append(DEAFULTPalette);
		
		// Load file
		var file  = new ConfigFile()
		if(file.Load(Config.PALETTES_PATH) != OK)
		{
			return false;
		
		// Create palettes
		}
		foreach(String uuid in file.GetSections())
		{
			var palette  = new Palette()
			palette.builtin = false;
			palette.uuid = uuid;
			palette.name = file.GetValue(uuid, KEYName);
			palette.colors = file.GetValue(uuid, KEYColors);
			if(palette.colors != null && palette.name != null)
			{
				palettes.Append(palette);
				
			}
		}
		return true;
	
	
	}
	
	
	
}

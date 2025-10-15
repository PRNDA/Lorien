
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Serializer : Godot.Object
{
	 
	// TODO: !IMPORTANT! all of this needs validation
	// TODO: !IMPORTANT! all of this needs validation
	// TODO: !IMPORTANT! all of this needs validation
	
	// -------------------------------------------------------------------------------------------------
	public const var BRUSHStroke = GD.Load("res://BrushStroke/BrushStroke.tscn");
	public const var COMPRESSIONMethod = FileAccess.COMPRESSION_DEFLATE;
	public const int POINTElemSize := 3
	
	public const int VERSIONNumber := 1
	public const int TYPEBrushStroke := 0
	public const int TYPEEraserStrokeDeprecated := 1 // Deprecated since v0; will be ignored when read; structually the same as normal brush stroke
	
	// -------------------------------------------------------------------------------------------------
	public void SaveProject(Project project)
	{  
		var startTime  = Time.GetTicksMsec();
		
		// Open file
		var file  = FileAccess.OpenCompressed(project.filepath, FileAccess.WRITE, COMPRESSIONMethod);
		if(file == null)
		{
			PrintDebug("Failed to open file for writing: %s" % project.filepath);
			return;
		
		// Meta data
		}
		file.Store32(VERSIONNumber);
		file.StorePascalString(_DictToMetadataStr(project.meta_data));
		
		// Stroke data
		foreach(BrushStroke stroke in project.strokes)
		{
			// Type
			file.Store8(TYPEBrushStroke);
			
			// Color
			file.Store8(stroke.color.r8);
			file.Store8(stroke.color.g8);
			file.Store8(stroke.color.b8);
			
			// Brush size
			file.Store16((int)(stroke.size));
			
			// Number of points
			file.Store16(stroke.points.Size());
			
			// Points
			int pIdx  = 0;
			foreach(var p in stroke.points)
			{
				// Add globalPosition offset which is != 0 when moved by move tool; but mostly it should just add 0
				file.StoreFloat(p.x + stroke.global_position.x);
				file.StoreFloat(p.y + stroke.global_position.y);
				int pressure = Mathf.Clamp((int)(stroke.pressures[pIdx] * 255), 0, 255);
				file.Store8(pressure);
				pIdx += 1;
	
		// Done
			}
		}
		file.Close();
		GD.Print("Saved %s in %d ms" % [project.filepath, (Time.GetTicksMsec() - startTime)]);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void LoadProject(Project project)
	{  
		var startTime  = Time.GetTicksMsec();
	
		// Open file
		var file  = FileAccess.OpenCompressed(project.filepath, FileAccess.READ, COMPRESSIONMethod);
		if(file == null)
		{
			PrintDebug("Failed to load file: %s" % project.filepath);
			return;
		
		// Clear potential previous data
		}
		project.strokes.Clear();
		project.meta_data.Clear();
		
		// Meta data
		var _versionNumber  = file.Get32();
		var metaDataStr  = file.GetPascalString();
		project.meta_data = _MetadataStrToDict(metaDataStr);
		
		// Brush strokes
		while(true)
		{
			// Type
			var type  = file.Get8();
			
			switch( type)
			{
				case TYPEBrushStroke:
				case TYPEEraserStrokeDeprecated:
					BrushStroke brushStroke = BRUSHStroke.Instantiate();
					
					// Color
					var r  = file.Get8();
					var g  = file.Get8();
					var b  = file.Get8();
					brushStroke.color = new Color(r/255.0, g/255.0, b/255.0, 1.0);
					
					// Brush size
					brushStroke.size = file.Get16();
						
					// Number of points
					var pointCount  = file.Get16();
	
					// Points
					foreach(int i in pointCount)
					{
						var x  = file.GetFloat();
						var y  = file.GetFloat();
						var pressure  = (float)(file.Get8()) / 255.0;
						brushStroke.points.Append(new Vector2(x, y));
						brushStroke.pressures.Append(pressure);
					
					}
					if(type == TYPEEraserStrokeDeprecated)
					{
						GD.Print("Skipped deprecated eraser stroke: %d points" % pointCount);
					}
					else
					{
						project.strokes.Append(brushStroke);
					}
					break;
				case _:
					GD.PrintErr("Invalid type");
			
			// are we done yet?
					break;
			}
			if(file.GetPosition() >= file.GetLength()-1 || file.EofReached())
			{
				break;
		
		// Done
			}
		}
		file.Close();
		GD.Print("Loaded %s in %d ms" % [project.filepath, (Time.GetTicksMsec() - startTime)]);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String _DictToMetadataStr(Dictionary d)
	{  
		string metaStr  = "";
		foreach(System k.Object in d.Keys())
		{
			System v.Object = d[k];
			if(k is String && v is String)
			{
				metaStr += "%s=%s," % [k, v]
			}
			else
			{
				PrintDebug("Metadata should be String key-value pairs only!");
			}
		}
		return metaStr;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Dictionary _MetadataStrToDict(String s)
	{  
		Dictionary metaDict  = new Dictionary(){};
		foreach(String kv in s.Split(",", false))
		{
			PackedStringArray kvSplit = kv.Split("=", false);
			if(kvSplit.Size() != 2)
			{
				PrintDebug("Invalid metadata key-value pair: %s" % kv);
			}
			else
			{
				metaDict[kvSplit[0]] = kvSplit[1];
			}
		}
		return metaDict;
	
	
	}
	
	
	
}
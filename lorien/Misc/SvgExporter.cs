
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class SvgExporter : RefCounted
{
	 
	// TODOs
	// - Stroke width / pressue data
	
	// -------------------------------------------------------------------------------------------------
	public const float EDGEMargin := 0.025f
	
	// -------------------------------------------------------------------------------------------------
	public void ExportSvg(Array strokes[BrushStroke], Color background, String path)
	{  
		var startTime  = Time.GetTicksMsec();
		
		// Open file
		var file  = FileAccess.Open(path, FileAccess.WRITE);
		if(file == null)
		{
			GD.PrintErr("Failed to open file for writing");
			return;
		
		// Calculate total canvas dimensions
		}
		var maxDim  = BrushStroke.MIN_VECTOR2;
		var minDim  = BrushStroke.MAX_VECTOR2;
		foreach(BrushStroke stroke in strokes)
		{
			minDim.x = Mathf.Min(minDim.x, stroke.top_left_pos.x + stroke.global_position.x);
			minDim.y = Mathf.Min(minDim.y, stroke.top_left_pos.y + stroke.global_position.y);
			maxDim.x = Mathf.Max(maxDim.x, stroke.bottom_right_pos.x + stroke.global_position.x);
			maxDim.y = Mathf.Max(maxDim.y, stroke.bottom_right_pos.y + stroke.global_position.y);
		}
		var size  = maxDim - minDim;
		var marginSize  = size * EDGEMargin;
		size += marginSize*2.0;
		var origin  = minDim - marginSize;
		
		// Write svg to file
		_SvgStart(file, origin, size);
		_SvgRect(file, origin, size, background);
		foreach(BrushStroke stroke in strokes)
		{
			_SvgPolyline(file, stroke);
		}
		_SvgEnd(file);
		
		// Flush && close the file
		file.Flush();
		file.Close();
		GD.Print("Exported %s in %d ms" % [path, (Time.GetTicksMsec() - startTime)]);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SvgStart(FileAccess file, Vector2 origin, Vector2 size)
	{  
		Array params  = new Array(){origin.x, origin.y, size.x, size.y};
		string svg  = "<svg version=\"1.1\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"%.1f %.1f %.1f %.1f\">\n" % params;
		file.StoreString(svg);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SvgEnd(FileAccess file)
	{  
		file.StoreString("</svg>") ;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SvgRect(FileAccess file, Vector2 origin, Vector2 size, Color color)
	{  
		Array params  = new Array(){origin.x, origin.y, size.x, size.y, color.ToHtml(false)};
		string rect  = "<rect x=\"%.1f\" y=\"%.1f\" width=\"%.1f\" height=\"%.1f\" fill=\"#%s\" />\n" % params;
		file.StoreString(rect);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _SvgPolyline(FileAccess file, BrushStroke stroke)
	{  
		file.StoreString("<polyline points=\"");
		int idx  = 0;
		var pointCount  = stroke.points.Size();
		foreach(Vector2 point in stroke.points)
		{
			point += stroke.global_position;
			if(idx < pointCount-1)
			{
				file.StoreString("%.1f %.1f," % [point.x, point.y]);
			}
			else
			{
				file.StoreString("%.1f %.1f" % [point.x, point.y]);
			}
			idx += 1;
		}
		file.StoreString("\" style=\"none fill;stroke:#%s;stroke-width:2\"/>\n" % stroke.color.ToHtml(false));
	
	
	}
	
	
	
}
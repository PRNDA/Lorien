
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class ProjectMetadata : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public const string CAMERAZoom := "camera_zoom"
	public const string CAMERAOffsetX := "camera_offset_x"
	public const string CAMERAOffsetY := "camera_offset_y"
	
	// -------------------------------------------------------------------------------------------------
	public Dictionary MakeDict(InfiniteCanvas canvas)
	{  
		Camera2D cam = canvas.GetCamera3d();
		
		return new Dictionary(){
			CAMERAOffsetX: GD.Str(cam.offset.x),
			CAMERAOffsetY: GD.Str(cam.offset.y),
			CAMERAZoom: GD.Str(cam.zoom.x),
		};
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ApplyFromDict(Dictionary metaData, InfiniteCanvas canvas)
	{  
		Camera2D cam = canvas.GetCamera3d();
		
		String newCamZoomStr = metaData.Get(CAMERAZoom, "1.0");
		String newCamOffsetXStr = metaData.Get(CAMERAOffsetX, "0.0");
		String newCamOffsetYStr = metaData.Get(CAMERAOffsetY, "0.0");
		
		cam.offset = new Vector2((float)(newCamOffsetXStr), (float)(newCamOffsetYStr));
		cam.SetZoomLevel((float)(newCamZoomStr));
	
	
	}
	
	
	
}
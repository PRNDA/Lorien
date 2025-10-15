
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Utils : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	public const string UUIDAlphabet := "abcdefghijklmnopqrstuvwxyz0123456789"
	
	// -------------------------------------------------------------------------------------------------
	public Vector2 GetNativeMousePositionOnScreen()
	{  
		return new Vector2(GetWindow().position) + GetViewport().GetMousePosition();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveSignalConnections(Node node, String signalName)
	{  
		foreach(var conn in node.GetSignalConnectionList(signalName))
		{
			node.Disconnect(conn["signal"], Callable(conn["target"], conn["method"]));
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public bool IsMouseInControl(Control control)
	{  
		if(control.visible)
		{
			var pos  = GetViewport().GetMousePosition();
			var rect  = control.GetGlobalRect();
			return rect.HasPoint(pos);
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool IsMouseOnWindow(Window window)
	{  
		if(window.visible)
		{
			var pos  = GetViewport().GetMousePosition();
			var rect  = window.GetViewport().GetVisibleRect();
			return rect.HasPoint(pos);
		}
		return false;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Rect2 CalculateRect(Vector2 startPos, Vector2 endPos)
	{  
		Rect2 area  = new Rect2(startPos, endPos - startPos);
		if(endPos.x < startPos.x && endPos.y < startPos.y)
		{
			area.position = endPos;
			area.end = startPos;
		}
		else if(endPos.x < startPos.x && endPos.y > startPos.y)
		{
			area.position = new Vector2(endPos.x, startPos.y);
			area.end = new Vector2(startPos.x, endPos.y);
		}
		else if(endPos.x > startPos.x && endPos.y < startPos.y)
		{
			area.position = new Vector2(startPos.x, endPos.y);
			area.end = new Vector2(endPos.x, startPos.y);
		}
		return area;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Dictionary CalculteBoundingBoxes(Array strokes[BrushStroke], float margin = 0.0)
	{  
		Dictionary result  = new Dictionary(){};
		foreach(BrushStroke stroke in strokes)
		{
			var topLeft  = stroke.position + stroke.top_left_pos;
			var bottomRight  = stroke.position + stroke.bottom_right_pos;
			var boundingBox  = CalculateRect(topLeft, bottomRight);
			if(margin > 0)
			{
				boundingBox = boundingBox.Grow(margin);
			}
			result[stroke] = boundingBox;
		}
		return result;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public String ReturnTimestampString()
	{  
		var today  = Time.GetDatetimeDictFromSystem();
		return "%s%s%s_%s%s%s" % [today.day, today.month, today.year, today.hour, today.minute, today.second]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void RemoveGroupFromAllNodes(String group)
	{  
		foreach(var n in GetTree().GetNodesInGroup(group))
		{
			n.RemoveFromGroup(group);
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public bool IsValidLorienFile(String filepath)
	{  
		return filepath.EndsWith(".lorien");
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String GenerateUuid(int length)
	{  
		string s  = "";
		foreach(int i in length)
		{
			var idx  = RandfRange(0, UUIDAlphabet.Length()-1);
			s += UUIDAlphabet[idx];
		}
		return s;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public String TranslateAction(String actionName)
	{  
		return TranslationServer.Translate("ACTION_" + actionName);
	
	// ------------------------------------------------------------------------------------------------
	// See: https://github.com/mbrlabs/Lorien/pull/168#discussion_r908251372 for details
	// Does an _exact match for the given key stroke.
	}
	
	public bool IsActionPressed(String actionName, InputEvent event)
	{  
		return InputMap.ActionHasEvent(actionName, event) && event.IsPressed() && !event.IsEcho();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public bool IsActionReleased(String actionName, InputEvent event)
	{  
		return InputMap.ActionHasEvent(actionName, event) && event.IsReleased() && !event.IsEcho();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
	{  
		var q0  = p0.Lerp(p1, t);
		var q1  = p1.Lerp(p2, t);
		var q2  = p2.Lerp(p3, t);
		var r0  = q0.Lerp(q1, t);
		var r1  = q1.Lerp(q2, t);
		return r0.Lerp(r1, t);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public Vector2 QuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
	{  
		var q0  = p0.Lerp(p1, t);
		var q1  = p1.Lerp(p2, t);
		return q0.Lerp(q1, t);
	
	
	}
	
	
	
}

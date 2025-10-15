
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Statusbar : Panel
{
	 
	// -------------------------------------------------------------------------------------------------
	@onready Label _strokesLabel = GetNode("MarginContainer/HBoxContainer/Right/StrokesLabel");
	@onready Label _pointsLabel = GetNode("MarginContainer/HBoxContainer/Right/PointsLabel");
	@onready Label _pressureLabel = GetNode("MarginContainer/HBoxContainer/Left/PressureLabel");
	@onready Label _positionLabel = GetNode("MarginContainer/HBoxContainer/Left/PositionLabel");
	@onready Label _zoomLabel = GetNode("MarginContainer/HBoxContainer/Left/ZoomLabel");
	@onready Label _fpsLabel = GetNode("MarginContainer/HBoxContainer/Left/FpsLabel");
	
	public String _strPosition
	public String _strZoom
	public String _strPressure
	public String _strFps
	public String _strStrokeCount
	public String _strPointCount
	
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		_ApplyLanguage();
		GlobalSignals.language_changed.Connect(_applyLanguage);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ApplyLanguage()
	{  
		_strPosition = Tr("STATUSBAR_POSITION");
		_strZoom = Tr("STATUSBAR_ZOOM");
		_strPressure = Tr("STATUSBAR_PRESSURE");
		_strFps = Tr("STATUSBAR_FPS");
		_strStrokeCount = Tr("STATUSBAR_STROKES");
		_strPointCount = Tr("STATUSBAR_POINTS");
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetCameraPosition(Vector2 pos)
	{  
		_positionLabel.text = "%s: %d, %d" % [_strPosition, pos.x, pos.y]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetCameraZoom(float zoom)
	{  
		_zoomLabel.text = "%s: %.1f" % [_strZoom, zoom]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetFps(int fps)
	{  
		_fpsLabel.text = "%s: %d" % [_strFps, Engine.GetFramesPerSecond()]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetPressure(float pressure)
	{  
		if(pressure >= 0.01)
		{
			_pressureLabel.text = "%s: %.2f" % [_strPressure, pressure]
		}
		else
		{
			_pressureLabel.text = "%s: -" % _strPressure;
	
	// -------------------------------------------------------------------------------------------------
		}
	}
	
	public void SetStrokeCount(int brushStrokeCount)
	{  
		_strokesLabel.text = "%s: %d" % [_strStrokeCount, brushStrokeCount]
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void SetPointCount(int pointCount)
	{  
		_pointsLabel.text = "%s: %d" % [_strPointCount, pointCount]
	
	
	}
	
	
	
}
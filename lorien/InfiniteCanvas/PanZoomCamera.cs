
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class PanZoomCamera : Camera2D
{
	 
	// -------------------------------------------------------------------------------------------------
	[Signal] delegate void ZoomingToggled(bool value);
	[Signal] delegate void ZoomChanged(float value);
	[Signal] delegate void PanningToggled(bool value);
	[Signal] delegate void PositionChanged(Vector2 value);
	
	// -------------------------------------------------------------------------------------------------
	public const float ZOOMIncrement := 1.1f
	public const float MINZoomLevel := 0.1f
	public const int MAXZoomLevel := 100
	public const int KEYBOARDPanConstant := 20
	
	// -------------------------------------------------------------------------------------------------
	public bool _isInputEnabled  = true;
	public bool _panActive  = false;
	public bool _zoomActive  = false;
	public float _currentZoomLevel  = 1.0f;
	public Vector2 _startMousePos  = new Vector2(0.0, 0.0);
	
	// -------------------------------------------------------------------------------------------------
	private __TYPE _touchEvents = new Dictionary(){};
	public float _touchLastDragDistance  = 0.0f;
	public var _touchLastDragMedian  = Vector2.ZERO;
	private __TYPE _multidragValid = false;
	
	// -------------------------------------------------------------------------------------------------
	public void SetZoomLevel(float zoomLevel)
	{  
		_currentZoomLevel = _ToNearestZoomStep(zoomLevel);
		zoom = new Vector2(_currentZoomLevel, _currentZoomLevel);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void DoCenter(Vector2 screenSpaceCenterPoint)
	{  
		//var screenSpaceCenter := GetViewport().GetSize() / 2
		
		// TODO(gd4): no idea if this is the eqivialnt of the above line
		Vector2 screenSpaceCenter  = new Vector2(DisplayServer.WindowGetSize().x, DisplayServer.WindowGetSize().y);
		
		var delta  = screenSpaceCenter - screenSpaceCenterPoint;
		GetViewport().WarpMouse(screenSpaceCenter);
		_DoPan(delta);
		
		
	}
	
	public void TouchEvent(__TYPE event)
	{  
		// Keep track of the fingers on the screen
		if(event is InputEventScreenTouch)
		{
			if(event.pressed)
			{
				_touchEvents[event.index] = event;
				_multidragValid = false;
			}
			else
			{
				_touchEvents.Erase(event.index);
				//_touch_last_drag_distance = 0;
			}
			GetViewport().SetInputAsHandled();
	
		}
		if(event is InputEventScreenDrag)
		{
			_touchEvents[event.index] = event;
			// At least one fing drag
			if(_touchEvents.Size() == 1)
			{
				_DoPan(event.relative);
			}
			if(_touchEvents.Size() == 2)
			{
				Array events = new Array(){};
				foreach(var key in _touchEvents.Keys())
				{
					events.Append(_touchEvents.Get(key));
	
				}
				var medianPoint = Vector2.ZERO;
				foreach(var e in events)
				{
					medianPoint += e.position;
				}
				medianPoint /= events.Size()
				if(_multidragValid)
				{
					_DoPan(medianPoint - _touchLastDragMedian);
				}
				_touchLastDragMedian = medianPoint;
				medianPoint = GetCanvasTransform().AffineInverse() * medianPoint;
				medianPoint = GetGlobalTransform().AffineInverse() * medianPoint;
	
				var dragDistance = events[0].position.DistanceTo(events[1].position);
				var delta = (dragDistance - _touchLastDragDistance) * _currentZoomLevel / 800;
				if(_multidragValid)
				{
					_ZoomCanvas(_currentZoomLevel + delta, medianPoint);
				}
				_touchLastDragDistance = dragDistance;
				_multidragValid = true;
			}
			GetViewport().SetInputAsHandled();
	
		}
	}
	
	public void _Input(__TYPE event)
	{  
		TouchEvent(event);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void ToolEvent(InputEvent event)
	{  
		if(_isInputEnabled)
		{
			if(event is InputEventKey)
			{
				if(Utils.IsActionPressed("canvas_pan_key", event))
				{
					_panActive = true;
					panningToggled.Emit(true);
				}
				if(Utils.IsActionReleased("canvas_pan_key", event))
				{
					_panActive = false;
					panningToggled.Emit(false);
				}
			}
			if(event is InputEventMouseButton)
			{
				
				// Scroll wheel up/down to zoom
				if(event.button_index == MOUSEButtonWheelDown)
				{
					if(event.pressed)
					{
						_DoZoomScroll(-1);
					}
				}
				else if(event.button_index == MOUSEButtonWheelUp)
				{
					if(event.pressed)
					{
						_DoZoomScroll(1);
				
				// MMB press to begin pan; ctrl+MMB press to begin zoom
					}
				}
				if(event.button_index == MOUSEButtonMiddle)
				{
					if(!event.ctrl_pressed)
					{
						_panActive = event.IsPressed();
						panningToggled.Emit(_panActive);
						_zoomActive = false;
						zoomingToggled.Emit(false);
					}
					else
					{
						_zoomActive = event.IsPressed();
						zoomingToggled.Emit(_zoomActive);
						_panActive = false;
						panningToggled.Emit(false);
						_startMousePos = GetLocalMousePosition();
						
					}
				}
			}
			else if(event is InputEventMouseMotion)
			{
				// MMB drag to pan; ctrl+MMB drag to zoom
				if(_panActive)
				{
					_DoPan(event.relative);
				}
				else if(_zoomActive)
				{
					_DoZoomDrag(event.relative.y);
	
	// -------------------------------------------------------------------------------------------------
				}
			}
		}
	}
	
	public void _DoPan(Vector2 pan)
	{  
		offset -= pan * (1.0 / _currentZoomLevel);
		positionChanged.Emit(offset);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _DoZoomScroll(int step)
	{  
		var newZoom  = _ToNearestZoomStep(_currentZoomLevel) * Mathf.Pow(ZOOMIncrement, step);
		_ZoomCanvas(newZoom, GetLocalMousePosition());
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _DoZoomDrag(float delta)
	{  
		delta *= _currentZoomLevel / 100
		_ZoomCanvas(_currentZoomLevel - delta, _startMousePos);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void _ZoomCanvas(float targetZoom, Vector2 anchor)
	{  
		targetZoom = Mathf.Clamp(targetZoom, MINZoomLevel, MAXZoomLevel);
		
		if(targetZoom == _currentZoomLevel)
		{
			return;
	
		// Pan canvas to keep content fixed under the cursor
		}
		var zoomCenter  = anchor - offset;
		var ratio  = _currentZoomLevel / targetZoom - 1.0;
		offset -= zoomCenter * ratio;
		
		_currentZoomLevel = targetZoom;
		
		zoom = new Vector2(_currentZoomLevel, _currentZoomLevel);
		zoomChanged.Emit(_currentZoomLevel);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public float _ToNearestZoomStep(float zoomLevel)
	{  
		zoomLevel = Mathf.Clamp(zoomLevel, MINZoomLevel, MAXZoomLevel);
		zoomLevel = Mathf.Round(Mathf.Log(zoomLevel) / Mathf.Log(ZOOMIncrement));
		return Mathf.Pow(ZOOMIncrement, zoomLevel);
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void EnableInput()
	{  
		_isInputEnabled = true;
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void DisableInput()
	{  
		_isInputEnabled = false;
		
	// -------------------------------------------------------------------------------------------------
	}
	
	public Vector2 Xform(Vector2 pos)
	{  
		return (pos * zoom) + offset;
	
	//--------------------------------------------------------------------------------------------------
	}
	
	public void _Notification(int what)
	{  
		if(what == NOTIFICATIONWmMouseExit)
		{
			_panActive = false;
	
	
		}
	}
	
	
	
}
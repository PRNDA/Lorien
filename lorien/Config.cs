
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Config : Godot.Object
{
	 
	public const int VERSIONMajor					:= 0
	public const int VERSIONMinor					:= 7
	public const int VERSIONPatch					:= 0
	public const string VERSIONStatus				:= "-beta1"
	public static string VERSIONString			 = "%d.%d.%d%s" % [VERSIONMajor, VERSIONMinor, VERSIONPatch, VERSIONStatus]
	public const string CONFIGPath 					:= "user://settings_v4.cfg"
	public const string PALETTESPath					:= "user://palettes.cfg"
	public const string STATEPath					:= "user://state.cfg"
	public const int MAXPaletteSize 				:= 40
	public const int MINPaletteSize 				:= 1
	public const int BACKGROUNDIdleTimeThreshold := 250 // in ms
	public const Vector2 MINWindowSize				:= new Vector2(320, 256)
	public const Color DEFAULTCanvasColor 			:= new Color("202124")
	public const var DEFAULTBrushColor 			:= Color.WHITE
	public const int DEFAULTBrushSize			:= 10
	public const float DEFAULTPressureSensitivity  := 1.0f
	public const bool DEFAULTConstantPressure		:= false
	public const float DEFAULTToolPressure			:= 0.5f
	public const float DEFAULTStabilizerStrength 	:= 0.5f
	public const Color DEFAULTSelectionColor 		:= new Color("#2a967c")
	public const int DEFAULTForegroundFps 		:= 144
	public const int DEFAULTBackgroundFps		:= 10
	public const var DEFAULTBrushRounding		:= Types.BrushRoundingType.ROUNDED
	public const var DEFAULTUiScaleMode 		:= Types.UIScale.AUTO
	public const float DEFAULTUiScale  			:= 1.0f
	public const var DEFAULTGridPattern 			:= Types.GridPattern.DOTS
	public const float DEFAULTGridSize 			:= 25.0f
	public const int DEFAULTAppearanceTheme		:= 0
	
	
	
	
}
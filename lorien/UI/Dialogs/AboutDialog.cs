
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class AboutDialog : PanelContainer
{
	 
	// -------------------------------------------------------------------------------------------------
	public void _Ready()
	{  
		GetParent().close_requested.Connect(GetParent().hide);
		%VersionLabel.text = "Lorien v%s" % Config.VERSION_STRING;
		%GithubLinkButton.pressed.Connect(Func() -> OS void.ShellOpen("https://github.com/mbrlabs/Lorien"))
		%LicenseButton.pressed.Connect(Func() -> OS void.ShellOpen("https://github.com/mbrlabs/Lorien/blob/main/LICENSE"))
		%GodotButton.pressed.Connect(Func() -> OS void.ShellOpen("https://godotengine.org/"))
		%KennyButton.pressed.Connect(Func() -> OS void.ShellOpen("https://www.kenney.nl/assets/platformer-art-deluxe"))
		%RemixIconsButton.pressed.Connect(Func() -> OS void.ShellOpen("https://remixicon.com/"))
	
	
	}
	
	
	
}
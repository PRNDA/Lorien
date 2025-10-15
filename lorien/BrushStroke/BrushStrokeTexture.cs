
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class BrushStrokeTexture : Node
{
	 
	// -------------------------------------------------------------------------------------------------
	// Note:
	//
	// This code is taken from: https://github.com/godot-extended-libraries/godot-antialiased-line2d
	// which has been released under the MIT license
	// -------------------------------------------------------------------------------------------------
	
	// Generates the antialiased Line2D texture that will be used by the various nodes.
	// We do this in a singleton to perform this generation once at load, rather than once
	// for every AntialiasedLine2D node. This generation can take several dozen milliseconds,
	// so it would cause stuttering if performed during gameplay.
	
	public ImageTexture texture
	
	public void _Ready()
	{  
		// Generate a texture with custom Mipmaps (1-pixel feather on the top && bottom sides).
		// The texture must be square for mipmaps to work correctly. The texture's in-memory size is still
		// pretty Low (less than 200 KB), so this should !cause any performance problems.
		//var data  = PackedByteArray();
		//foreach(int mipmap in [256, 128, 64, 32, 16, 8, 4, 2, 1])
		//{
			//foreach(int y in mipmap)
			//{
				//foreach(int x in mipmap)
				//{
					//// White. If you need a different color for the Line2D, change the `default_color` property.
					//data.PushBack(255);
	//
					//// The last two mips are very thin. They require special handling to prevent lines
					//// from disappearing entirely.
					//if(mipmap >= 4)
					//{
						//if(y == 0 || y == mipmap - 1)
						//{
							//// Fully transparent.
							//data.PushBack(0);
						//}
						//else
						//{
							//// Fully opaque.
							//data.PushBack(255);
						//}
					//}
					//else if(mipmap == 2)
					//{
						//// Line will be a bit misaligned, but it'll look smoother than using lower alpha
						//// for both pixels.
						//if(y == 1)
						//{
							//// Fully transparent.
							//data.PushBack(0);
						//}
						//else
						//{
							//// Fully opaque.
							//data.PushBack(255);
						//}
					//}
					//else // mipmap == 1
					//{
						//// Average of 0 && 255 (there is only one pixel).
						//data.PushBack(128);
	//
					//}
				//}
			//}
		//}
		//var image  = Image.CreateFromData(256, 256, true, Image.FORMAT_LA8, data);
		//texture = ImageTexture.CreateFromImage(image);
	//
	
	}
	
	
	
}

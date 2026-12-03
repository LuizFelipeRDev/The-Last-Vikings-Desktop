using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class MessageFrame
{
	private UITiledFramebox frame;

	private FrameBoxSimpleHeading heading;

	public MessageFrame(string Heading)
	{
		int tilesDown = 7;
		if (Sengine.ScreenRatioUpwardsMultiplier.Y > 1f)
		{
		}
		frame = new UITiledFramebox(9, tilesDown, SceneData.PixelScale);
		frame.vLocation.Y = 370f;
		frame.vLocation.X = 512f;
		frame.SetScreenRatioToSmallerVertically();
		heading = new FrameBoxSimpleHeading(frame, Heading);
		if (frame.title == "")
		{
			frame.title = " ";
		}
	}

	public void DrawFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		frame.DrawFramebox(pointspritebatch, Offset);
		heading.DrawFrameBoxSimpleHeading(Offset + frame.vLocation, pointspritebatch);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

internal class UnderFrame : GameObject
{
	private Vector2 vScale;

	public UnderFrame()
	{
		vScale = new Vector2(1024f, 200f);
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(ColourData.StandardDarkBGCenter);
		DrawOrigin.X = 0.5f;
		SetAlpha(0.8f);
	}

	public void DrawUnderFrame(SpriteBatch pointspritebatch, float LerperOffset)
	{
		if (LerperOffset != 0f)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, new Vector2(512f, Sengine.ReferenceScreenRes.Y + LerperOffset), vScale);
		}
	}
}

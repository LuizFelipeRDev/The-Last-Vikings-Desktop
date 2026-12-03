using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.GameUI.Distance;

internal class FaceBookIcon : GameObject
{
	public FaceBookIcon(bool IsBig = false)
	{
		DrawRect = new Rectangle(102, 124, 25, 25);
		if (IsBig)
		{
			DrawRect = new Rectangle(563, 68, 32, 32);
		}
		SetDrawOriginToCentre();
	}

	public void DrawFacebookIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

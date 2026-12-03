using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class ViewFriendsIcon : GameObject
{
	public ViewFriendsIcon()
	{
		DrawRect = new Rectangle(563, 101, 32, 32);
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public void DrawViewFriendsIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

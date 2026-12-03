using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class FriendCodeIcon : GameObject
{
	public FriendCodeIcon(bool IsBig = false)
	{
		DrawRect = new Rectangle(351, 434, 32, 32);
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public void DrawFriendCodeIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

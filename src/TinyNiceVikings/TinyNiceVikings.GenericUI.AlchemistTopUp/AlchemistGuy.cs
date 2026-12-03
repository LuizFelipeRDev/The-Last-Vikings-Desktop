using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp;

internal class AlchemistGuy : GameObject
{
	public AlchemistGuy(bool ButtonCanBePressed)
	{
		DrawRect = new Rectangle(731, 73, 31, 31);
		scale = 2f;
		SetDrawOriginToCentre();
		DrawOrigin.Y -= 6f;
		if (0 == 0)
		{
			vLocation.X -= 40f;
		}
	}

	public void UpdateAlchemistGuy(float DeltaTime)
	{
	}

	public void DrawAlchemistGuy(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.PeopleSheet, Offset);
	}
}

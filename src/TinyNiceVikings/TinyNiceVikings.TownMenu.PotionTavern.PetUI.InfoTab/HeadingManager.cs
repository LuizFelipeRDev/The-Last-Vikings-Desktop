using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;

internal class HeadingManager : GameObject
{
	public HeadingManager(float Width)
	{
		DrawRect = new Rectangle(951, 525, 73, 13);
		scale = 4f;
		DrawOrigin = new Vector2(DrawRect.Width - 6, 0f);
		vLocation.X = Width + 9f;
	}

	public void UpdateHeadingManager()
	{
	}

	public void DrawHeadingManager(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

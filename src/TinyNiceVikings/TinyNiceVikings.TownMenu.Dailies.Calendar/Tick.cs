using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class Tick : GameObject
{
	public Tick()
	{
		DrawRect = new Rectangle(100, 150, 27, 20);
		SetDrawOriginToCentre();
		scale = 3f;
	}

	public void DrawTick(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

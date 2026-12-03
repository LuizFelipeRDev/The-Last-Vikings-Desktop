using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class EventDataIcon : GameObject
{
	public EventDataIcon(bool IsBig = false)
	{
		DrawRect = new Rectangle(0, 551, 32, 32);
		scale = 3f;
		SetDrawOriginToCentre();
	}

	public void DrawEventDataIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

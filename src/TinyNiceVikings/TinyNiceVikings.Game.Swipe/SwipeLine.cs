using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.Swipe;

internal class SwipeLine : GameObject
{
	private Vector2 vScale = new Vector2(2.5f, 2.5f);

	public SwipeLine()
	{
		DrawRect = SwipeData.GetRectange(SwipeData.SPRITE.PEDAL);
		SetDrawOriginToCentre();
	}

	public void DrawLine(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, SwipeData.GetTexture(SwipeData.SPRITE.PEDAL), Vector2.Zero, vScale);
	}
}

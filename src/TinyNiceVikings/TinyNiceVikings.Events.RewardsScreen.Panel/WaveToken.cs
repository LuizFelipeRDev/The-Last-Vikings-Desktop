using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Events.RewardsScreen.Panel;

internal class WaveToken : GameObject
{
	public WaveToken()
	{
		DrawRect = new Rectangle(213, 78, 8, 10);
		SetDrawOriginToCentre();
		scale = 3f;
	}

	public void UpdateWaveToken()
	{
	}

	public void DrawWaveToken(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

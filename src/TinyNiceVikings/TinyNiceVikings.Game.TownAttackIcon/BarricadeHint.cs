using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class BarricadeHint : GameObject
{
	public BarricadeHint()
	{
		DrawRect = BarrierStatus.BarricadeRect;
		scale = 1f;
		SetDrawOriginToCentre();
		scale = 3f;
		DrawOrigin.X = 40f;
		DrawOrigin.Y = (float)DrawRect.Height + 12.5f;
	}

	public void DrawBarricadeHint(SpriteBatch pointspritebtch, Vector2 Offset)
	{
		Draw(pointspritebtch, AssetContainer.SpriteSheet2, Offset);
	}
}

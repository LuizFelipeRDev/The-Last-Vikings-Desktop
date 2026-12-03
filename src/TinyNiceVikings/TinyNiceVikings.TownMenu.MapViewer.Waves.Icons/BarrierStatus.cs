using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

internal class BarrierStatus : GameObject
{
	private bool IsForBarricade;

	internal static Rectangle BarricadeRect = new Rectangle(845, 0, 17, 17);

	public BarrierStatus(bool _IsForBarricade, bool BattleIsAvailable)
	{
		IsForBarricade = _IsForBarricade;
		if (BattleIsAvailable)
		{
			DrawRect = new Rectangle(442, 33, 17, 17);
		}
		else if (IsForBarricade)
		{
			DrawRect = BarricadeRect;
		}
		else
		{
			DrawRect = new Rectangle(863, 0, 17, 17);
		}
		scale = 2f;
		DrawOrigin = new Vector2(24f, 24f);
	}

	public void UpdateBarrierStatus(float DeltaTime)
	{
	}

	public void DrawBarrierStatus(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
	}
}

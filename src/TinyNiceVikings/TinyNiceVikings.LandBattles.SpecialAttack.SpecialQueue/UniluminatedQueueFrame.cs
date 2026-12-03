using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialQueue;

internal class UniluminatedQueueFrame : GameObject
{
	public UniluminatedQueueFrame(int Index)
	{
		int num = 0;
		if (Index >= SpecialAttackManager.MaximumQueuLength / 2)
		{
			num = 1;
		}
		if (SpecialAttackManager.MaximumQueuLength < 4)
		{
			num = 0;
		}
		float num2 = 40f;
		num = 1;
		num2 = 20f;
		vLocation = new Vector2(Index % 4 * 50, (float)num * num2 * Sengine.ScreenRatioUpwardsMultiplier.Y);
		DrawRect = new Rectangle(155, 937, 20, 20);
		scale = 2f;
	}

	public void DrawUniluminatedQueueFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}

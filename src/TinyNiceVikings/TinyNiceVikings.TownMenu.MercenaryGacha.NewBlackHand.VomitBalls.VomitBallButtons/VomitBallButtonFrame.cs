using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;

internal class VomitBallButtonFrame : GameObject
{
	private VomitButtonTextManager vomittextmanager;

	public VomitBallButtonFrame(GachaPair gacha, Player player)
	{
		DrawRect = new Rectangle(600, 0, 81, 106);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale * Sengine.UltraWideSreenDownardsMultiplier;
		vomittextmanager = new VomitButtonTextManager(gacha, player);
	}

	public void CheckCost(GachaPair gacha, Player player)
	{
		vomittextmanager.CheckCost(gacha, player);
	}

	public bool updateVomitBallButtonFrame(Vector2 BoxPosition, Player player, float DeltaTime, ref bool SomethingHasBeenPressed, bool LerperIsAtTarget, bool BlockTapAndMainDisplay, out bool GoToInfoScreen)
	{
		bool flag = false;
		GoToInfoScreen = false;
		if (!BlockTapAndMainDisplay && fAlpha == 1f && !SomethingHasBeenPressed)
		{
			if (vomittextmanager.UpdateVomitButtonTextManager(DeltaTime, player, vLocation + BoxPosition))
			{
				GoToInfoScreen = true;
			}
			if (player.player.touchinput.ReleaseTapArray[0].X > 0f && (!player.player.touchinput.DragActive || !(Math.Abs(player.player.touchinput.DragVector.Length()) > 50f)))
			{
				Vector2 vector = new Vector2(0f, 67f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
				flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + BoxPosition + vector, scale, DrawRect.Width, 23f * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.ReleaseTapArray[0]);
			}
			if (flag && LerperIsAtTarget && vomittextmanager.CanAffordThisGacha)
			{
				SomethingHasBeenPressed = true;
			}
			else if (flag && !LerperIsAtTarget)
			{
				flag = false;
			}
		}
		return flag;
	}

	public void DrawVomitBallButtonFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		vomittextmanager.DrawVomitButtonTextManager(pointspritebatch, vLocation + Offset);
	}
}

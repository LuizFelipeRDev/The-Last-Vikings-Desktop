using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class LevelButtonWoodenBG : GameObject
{
	private WoodenTextHandler texthandler;

	private bool IsTappable;

	private static GameObject ExtraBit;

	private bool UseExtraBit;

	public LevelButtonWoodenBG(LevellButtonType levelbuttontype, float _Scale, Player player)
	{
		UseExtraBit = false;
		if (levelbuttontype == LevellButtonType.SiegeTower_MoreHeroes || levelbuttontype == LevellButtonType.SiegeTower_MoreRecruits || levelbuttontype == LevellButtonType.SiegeTower_MoreBarSpeed || levelbuttontype == LevellButtonType.SiegeTower_TrainTroops)
		{
			DrawRect = new Rectangle(193, 416, 46, 45);
			texthandler = new WoodenTextHandler(levelbuttontype, _Scale, player);
			IsTappable = true;
		}
		else
		{
			UseExtraBit = true;
			DrawRect = new Rectangle(193, 392, 46, 23);
			if (ExtraBit == null)
			{
				ExtraBit = new GameObject();
				ExtraBit.DrawRect = new Rectangle(193, 396, 46, 19);
				ExtraBit.scale = _Scale;
				ExtraBit.SetDrawOriginToCentre();
				ExtraBit.DrawOrigin.Y = -4f;
			}
		}
		scale = _Scale;
		SetDrawOriginToCentre();
	}

	public bool UpdateLevelButtonWoodenBG(Player player, Vector2 Position)
	{
		bool result = false;
		if (IsTappable && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Position, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
		}
		return result;
	}

	public void DrawLevelButtonWoodenBG(SpriteBatch pointspritebatch, Vector2 Position)
	{
		Draw(pointspritebatch, AssetContainer.UISheetThree, Position);
		if (UseExtraBit)
		{
			ExtraBit.Draw(pointspritebatch, AssetContainer.UISheetThree, Position);
		}
		if (texthandler != null)
		{
			texthandler.DrawWoodenTextHandler(pointspritebatch, Position);
		}
	}
}

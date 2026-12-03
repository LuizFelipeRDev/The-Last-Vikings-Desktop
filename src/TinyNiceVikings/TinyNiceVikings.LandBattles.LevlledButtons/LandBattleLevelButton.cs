using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;

namespace TinyNiceVikings.LandBattles.LevlledButtons;

internal class LandBattleLevelButton : GameObject
{
	private LevelFrame levelframe;

	private SquareIconButton squareiconbutton;

	internal static Vector2 OffsetForLevelFrame;

	private LevelButtonWoodenBG BackGround;

	public LevellButtonType levelbuttontype;

	public LandBattleLevelButton(LevellButtonType _levelbuttontype, Player player, int NumberOfNuggets = -1)
	{
		levelbuttontype = _levelbuttontype;
		scale = 3f * Sengine.UltraWideSreenDownardsMultiplier;
		squareiconbutton = new SquareIconButton(scale, levelbuttontype);
		if (NumberOfNuggets == -1)
		{
			NumberOfNuggets = SiegeTowerCosts.GetNumberOfLevelsForThisPurchase(_levelbuttontype, player);
		}
		levelframe = new LevelFrame(NumberOfNuggets, scale);
		int newFilledIn = 0;
		switch (_levelbuttontype)
		{
		case LevellButtonType.SiegeTower_MoreHeroes:
			newFilledIn = player.siegetowerstatus.HeroQuarters_SubUpgradesPurchased;
			break;
		case LevellButtonType.SiegeTower_MoreRecruits:
			newFilledIn = player.siegetowerstatus.TroopCapacity_SubUpgradesPurchased;
			break;
		case LevellButtonType.SiegeTower_MoreBarSpeed:
			newFilledIn = player.siegetowerstatus.AttackStratgists_SubUpgradesPurchased;
			break;
		case LevellButtonType.SiegeTower_TrainTroops:
			newFilledIn = player.siegetowerstatus.TrainingRoom_SubUpgradesPurchased;
			break;
		}
		levelframe.SetNewFilledIn(newFilledIn);
		OffsetForLevelFrame = new Vector2(21f * scale, 0f);
		BackGround = new LevelButtonWoodenBG(levelbuttontype, scale, player);
	}

	public void DoFlash()
	{
		squareiconbutton.DoFlash();
	}

	public void setnewnuggetcount(int NewLevelsRequired)
	{
		levelframe.SetNewCount(NewLevelsRequired);
	}

	public void FillInThisManyNuggets(int CurrentSubLevelsEarned)
	{
		levelframe.SetNewFilledIn(CurrentSubLevelsEarned);
	}

	public void UpdateLandBattleLevelButtonDuringGame(float DeltaTime)
	{
		squareiconbutton.UpdateSquareIconButton(DeltaTime);
	}

	public bool UpdateLandBattleLevelButton(Player player, Vector2 Offset, float DeltaTime)
	{
		bool flag = false;
		levelframe.UpdateLevelFrame();
		squareiconbutton.UpdateSquareIconButton(DeltaTime);
		return BackGround.UpdateLevelButtonWoodenBG(player, Offset + vLocation + OffsetForLevelFrame * 0.5f);
	}

	public void DrawLandBattleLevelButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BackGround.DrawLevelButtonWoodenBG(pointspritebatch, Offset + vLocation + OffsetForLevelFrame * 0.5f);
		squareiconbutton.DrawSquareIconButton(pointspritebatch, Offset + vLocation);
		levelframe.DrawLevelFrame(pointspritebatch, Offset + vLocation + OffsetForLevelFrame);
	}
}

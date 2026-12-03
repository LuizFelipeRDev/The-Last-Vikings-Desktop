using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

internal class BattleBarIconStatusManager
{
	private List<ButtonContainer> levelbuttons;

	public BattleBarIconStatusManager(Player player)
	{
		levelbuttons = new List<ButtonContainer>();
		ButtonContainer item = new ButtonContainer(LevellButtonType.Game_ExtraAttack, player);
		levelbuttons.Add(item);
		item = new ButtonContainer(LevellButtonType.Game_ExtraCritical, player);
		levelbuttons.Add(item);
		item = new ButtonContainer(LevellButtonType.Game_ExtraEvade, player);
		levelbuttons.Add(item);
		item = new ButtonContainer(LevellButtonType.Game_ExtraBarSpeed, player);
		levelbuttons.Add(item);
		item = new ButtonContainer(LevellButtonType.Game_ReplenishATroop, player);
		levelbuttons.Add(item);
		if (FlagSettings.AllowSpecialOnBarOfChanceLandBattle)
		{
			item = new ButtonContainer(LevellButtonType.Game_Special, player);
			levelbuttons.Add(item);
		}
		for (int i = 0; i < levelbuttons.Count; i++)
		{
			levelbuttons[i].SetUpLerp(i);
		}
	}

	public void DeactivateIconsForBattle(bool IsLerpOff)
	{
		for (int i = 0; i < levelbuttons.Count; i++)
		{
			levelbuttons[i].SetUpLerp(i, IsLerpOff);
		}
	}

	public void TargetZoneSelected(TargetZone targetzonehit)
	{
		if (targetzonehit == TargetZone.Miss)
		{
			return;
		}
		LevellButtonType levellButtonType = LevellButtonType.None;
		switch (targetzonehit)
		{
		case TargetZone.LandBattle_ExtraAttack:
			levellButtonType = LevellButtonType.Game_ExtraAttack;
			break;
		case TargetZone.LandBattle_ExtraCritical:
			levellButtonType = LevellButtonType.Game_ExtraCritical;
			break;
		case TargetZone.LandBattle_ExtraEvade:
			levellButtonType = LevellButtonType.Game_ExtraEvade;
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			levellButtonType = LevellButtonType.Game_ExtraBarSpeed;
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			levellButtonType = LevellButtonType.Game_ReplenishATroop;
			break;
		case TargetZone.LandBattle_Special:
			levellButtonType = LevellButtonType.Game_Special;
			break;
		}
		for (int i = 0; i < levelbuttons.Count; i++)
		{
			if (levelbuttons[i].levelbuttontype == levellButtonType)
			{
				levelbuttons[i].HitThisZone();
			}
		}
	}

	public void UpdateBattleBarIconStatusManager(float DeltaTime)
	{
		int num = levelbuttons.Count;
		if (landBattkleTutorialManager.BattleBarContentsModifierIsActive && landBattkleTutorialManager.BlockAllButAttackInLandBattleBar)
		{
			num = 1;
		}
		for (int i = 0; i < num; i++)
		{
			levelbuttons[i].UpdateButtonContainer(DeltaTime);
		}
	}

	public void DrawBattleBarIconStatusManager(SpriteBatch pointspritebatch)
	{
		int num = levelbuttons.Count;
		if (landBattkleTutorialManager.BattleBarContentsModifierIsActive && landBattkleTutorialManager.BlockAllButAttackInLandBattleBar)
		{
			num = 1;
		}
		for (int i = 0; i < num; i++)
		{
			levelbuttons[i].DrawButtonContainer(pointspritebatch);
		}
	}
}

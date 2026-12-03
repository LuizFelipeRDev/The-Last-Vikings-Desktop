using System.Collections.Generic;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.RowBar;

internal class RowBarTargetZoneInfo
{
	public TargetZone targetzone;

	public int PowerLevel;

	public RowBarTargetZoneInfo(TargetZone _targetzone, int _PowerLevel)
	{
		targetzone = _targetzone;
		PowerLevel = _PowerLevel;
	}

	internal static int GetLandBattleZoneToIndex(TargetZone tz)
	{
		int result = 0;
		switch (tz)
		{
		case TargetZone.Miss:
			result = 0;
			break;
		case TargetZone.LandBattle_ExtraAttack:
			result = 1;
			break;
		case TargetZone.LandBattle_ExtraCritical:
			result = 2;
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			result = 3;
			break;
		case TargetZone.LandBattle_ExtraEvade:
			result = 4;
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			result = 5;
			break;
		case TargetZone.LandBattle_Special:
			result = 6;
			break;
		}
		return result;
	}

	internal static void SetUpRowBarTargets(ref List<RowBarTargetZoneInfo> rowbartargets, Player player, bool IsForLandBattle)
	{
		rowbartargets = new List<RowBarTargetZoneInfo>();
		if (IsForLandBattle)
		{
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.Miss, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_ExtraAttack, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_ExtraCritical, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_ReplenishATroop, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_ExtraEvade, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_ExtraBarSpeed, 0));
			rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.LandBattle_Special, 0));
			return;
		}
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.Miss, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.EasyRow, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.NormalRow, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.PerfectRow, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.Arrows, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.UpgradedEasyRow_NowMedium, 0));
		rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.UpgradedNormalRow_NowPerfect, 0));
		int asscensionLevel = player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel();
		for (int i = 0; i < HeroData.GetHeroInfo((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID).heroskills.Count; i++)
		{
			switch (HeroData.GetHeroInfo((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID).heroskills[i].heroskill)
			{
			case HEROSKILL.TeleportToNextCity:
				if (RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
				{
					rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.HeroSpecial_TeleportToNextCity, asscensionLevel));
				}
				else
				{
					rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP, asscensionLevel));
				}
				break;
			case HEROSKILL.MerchantSUpport_Barry__SWEEP:
				rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP, asscensionLevel));
				break;
			case HEROSKILL.LightningSpecialAttack_LB:
				rowbartargets.Add(new RowBarTargetZoneInfo(TargetZone.Special_ThorLightning, asscensionLevel));
				break;
			}
		}
	}
}

using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

internal class CurrentBattleIconStatus
{
	internal static float DamageMult;

	internal static float CritcalMult;

	internal static float EvadeMult;

	internal static float BarSpeedMult;

	internal static int VikingReplenish;

	internal static int Secials;

	internal static int ExtraVikingsSpawned;

	internal static void Reset()
	{
		DamageMult = 1f;
		CritcalMult = 1f;
		EvadeMult = 1f;
		BarSpeedMult = 1f;
		VikingReplenish = 0;
		Secials = 0;
		ExtraVikingsSpawned = 0;
	}

	internal static void SetValue(LevellButtonType levelbuttontype, float CurrentPercentageBoost)
	{
		switch (levelbuttontype)
		{
		case LevellButtonType.Game_ExtraAttack:
			DamageMult = CurrentPercentageBoost;
			break;
		case LevellButtonType.Game_ExtraCritical:
			CritcalMult = CurrentPercentageBoost;
			break;
		case LevellButtonType.Game_ExtraEvade:
			EvadeMult = CurrentPercentageBoost;
			break;
		case LevellButtonType.Game_ExtraBarSpeed:
			BarSpeedMult = CurrentPercentageBoost;
			break;
		case LevellButtonType.Game_ReplenishATroop:
			ExtraVikingsSpawned++;
			break;
		}
	}
}

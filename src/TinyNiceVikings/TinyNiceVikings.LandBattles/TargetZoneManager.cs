namespace TinyNiceVikings.LandBattles;

internal class TargetZoneManager
{
	internal static bool LandBattle_ExtraAttack_Enabled = true;

	internal static bool LandBattle_ExtraCritical_Enabled = false;

	internal static bool LandBattle_ExtraEvade_Enabled = false;

	internal static bool LandBattle_ExtraBarSpeed_Enabled = false;

	internal static bool LandBattle_ReplenishATroop_Enabled = false;

	internal static bool LandBattle_Special_Enabled = false;

	internal static void SetAfterLoadingPlayer(Player player)
	{
		LandBattle_ExtraAttack_Enabled = true;
		int landBattlesWon = player.stats.LandBattlesWon;
		if (landBattlesWon > 0 && player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_Revealed_Citical))
		{
			LandBattle_ExtraCritical_Enabled = true;
		}
		if (landBattlesWon > 1 && player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_RevealedShield))
		{
			LandBattle_ExtraEvade_Enabled = true;
		}
		if (landBattlesWon > 1 && player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_RevealedSpeedUp))
		{
			LandBattle_ExtraBarSpeed_Enabled = true;
		}
	}
}

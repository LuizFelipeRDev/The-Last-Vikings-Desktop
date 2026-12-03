using System;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class PlayerArmyHolder
{
	public Army CurrentPlayerLandBattleArmy;

	public Army CurrentPlayerLandBattleArmy_AtStartOfGame;

	public Army CurrentPlayerLandBattleArmyWithBuffs;

	public int HeroesAlive;

	public int VikingsAlive;

	private int VikingsAddedFromBar;

	public int playerarmysizeatStartOfGame_Plus_newRecruits;

	public PlayerArmyHolder(Player player)
	{
		CurrentPlayerLandBattleArmy = Army.VallidateLandBattleArmy(player);
		SetBuffArmy(player);
		CurrentPlayerLandBattleArmy_AtStartOfGame = new Army();
		CurrentPlayerLandBattleArmy_AtStartOfGame.PVP_PrimaryUnit = new GenericAttackUnit();
		CurrentPlayerLandBattleArmy_AtStartOfGame.PVP_PrimaryUnit.Combine(CurrentPlayerLandBattleArmy.PVP_PrimaryUnit);
		playerarmysizeatStartOfGame_Plus_newRecruits = CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
	}

	public void SetCharactersForDeath_UsingBattlePercent(float PercentLeftAliveOfCurrent, int NumberLeftAlive, Player player)
	{
		CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes = NumberLeftAlive;
		CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.AttackDmg = Math.Max(0f, CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.AttackDmg *= PercentLeftAliveOfCurrent);
		CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Critical = Math.Max(0f, CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Critical *= PercentLeftAliveOfCurrent);
		CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Evade = Math.Max(0f, CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Evade *= PercentLeftAliveOfCurrent);
		SetBuffArmy(player);
	}

	public void SetUpCountOfUnits()
	{
	}

	public void SetBuffArmy(Player player)
	{
		bool flag = false;
		if (VikingsAddedFromBar < CurrentBattleIconStatus.ExtraVikingsSpawned)
		{
			int num = CurrentBattleIconStatus.ExtraVikingsSpawned - VikingsAddedFromBar;
			CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes += num;
			GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
			if (FlagSettings.UseNewRoundingForAttackUnits)
			{
				genericAttackUnit.Critical = player.playerarmy.BasicUnitStrength.Critical * (float)num;
				genericAttackUnit.Evade = player.playerarmy.BasicUnitStrength.Evade * (float)num;
				genericAttackUnit.AttackDmg = player.playerarmy.BasicUnitStrength.AttackDmg * (float)num;
				flag = true;
			}
			else
			{
				flag = true;
				genericAttackUnit.Critical = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X * (float)num;
				genericAttackUnit.AttackDmg = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y * (float)num;
				genericAttackUnit.Evade = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z * (float)num;
			}
			CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Combine(genericAttackUnit);
			VikingsAddedFromBar = CurrentBattleIconStatus.ExtraVikingsSpawned;
		}
		CurrentPlayerLandBattleArmyWithBuffs = new Army();
		CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit = new GenericAttackUnit();
		CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Combine(CurrentPlayerLandBattleArmy.PVP_PrimaryUnit);
		CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.AttackDmg *= CurrentBattleIconStatus.DamageMult;
		CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Evade *= CurrentBattleIconStatus.EvadeMult;
		CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Critical *= CurrentBattleIconStatus.CritcalMult;
		CurrentPlayerLandBattleArmyWithBuffs.LANDBATTLE_TotalUnits_IncludingHeroes = CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
	}
}

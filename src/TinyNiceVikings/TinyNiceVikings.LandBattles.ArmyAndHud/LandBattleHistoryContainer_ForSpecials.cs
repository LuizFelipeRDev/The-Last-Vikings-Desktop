using System;
using System.Collections.Generic;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class LandBattleHistoryContainer_ForSpecials
{
	private BattleSimulatorManager battlesimulator;

	private int NumberOfEnemies;

	private GenericAttackUnit PlayerArmyPVP_PrimaryUnit;

	private GenericAttackUnit PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs;

	private GenericAttackUnit Enemy_attackunit;

	private GenericAttackUnit BuffToGivePlayer;

	private int playerArmyLANDBATTLE_TotalUnits_IncludingHeroes;

	private int PlayerUnitsAtEndOfBattle_UnmodifiedFromBattleStart;

	internal static int CureentAliveEnemies;

	internal static int EnemiesKilled;

	internal static int PlayersKilled;

	private int EnemiesThatWillBeKilled;

	private int PlayersThatWillBeKilled;

	internal static List<int> KillThisManyEnemiesNow;

	private bool HasDoneSpecialAttack;

	private int PlayerUnitsAtStartOfBattle;

	private static float PowerDebuff_HackForMultipleAttacks;

	public void StartNeBattle()
	{
		battlesimulator = new BattleSimulatorManager();
		BuffToGivePlayer = new GenericAttackUnit();
		PowerDebuff_HackForMultipleAttacks = 0f;
	}

	public void VallidateUnitCount(AttackingGroupController playerAttackingGroupController)
	{
		int numberOfCharactersAlive = playerAttackingGroupController.GetNumberOfCharactersAlive();
		if (numberOfCharactersAlive != playerArmyLANDBATTLE_TotalUnits_IncludingHeroes)
		{
			playerArmyLANDBATTLE_TotalUnits_IncludingHeroes = numberOfCharactersAlive;
		}
	}

	public bool DoBattle(TownName towntoDoBattleIn, Army playerArmy, out bool WasDraw, out int PlayerUnitsRemaining, out int EnemyUnitsRemaining, Army EnemyArmy, out float RamainingPlayerARmyAsPercent, out float RemainingEnemyArmyAsPercent, PlayerArmyHolder playerarmyholder)
	{
		KillThisManyEnemiesNow = new List<int>();
		playerArmy.PVP_PrimaryUnit.Combine(BuffToGivePlayer);
		BuffToGivePlayer = new GenericAttackUnit();
		PlayerArmyPVP_PrimaryUnit = new GenericAttackUnit();
		PlayerArmyPVP_PrimaryUnit.Combine(playerArmy.PVP_PrimaryUnit);
		PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs = new GenericAttackUnit();
		PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs.Combine(playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit);
		playerArmyLANDBATTLE_TotalUnits_IncludingHeroes = playerArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
		PlayerUnitsAtStartOfBattle = playerArmyLANDBATTLE_TotalUnits_IncludingHeroes;
		EnemiesThatWillBeKilled = 0;
		PlayersThatWillBeKilled = 0;
		Enemy_attackunit = new GenericAttackUnit();
		Enemy_attackunit.Combine(EnemyArmy.PVP_PrimaryUnit);
		CureentAliveEnemies = EnemyArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
		HasDoneSpecialAttack = false;
		bool result = battlesimulator.DoBattle(LandBattleLocationManager.LandBattleLocation, playerArmy, out WasDraw, out PlayerUnitsRemaining, out EnemyUnitsRemaining, EnemyArmy, out RamainingPlayerARmyAsPercent, out RemainingEnemyArmyAsPercent, IsLandBattle: true);
		PlayerUnitsAtEndOfBattle_UnmodifiedFromBattleStart = PlayerUnitsRemaining;
		return result;
	}

	public void DoSpecialAttack(HeroSkillAndLevelPair skillpair)
	{
		HasDoneSpecialAttack = true;
		LandBattlePowerPack landBattleAttackPower = HeroSpecialsLandBattle.GetLandBattleAttackPower(skillpair.heroskill, skillpair.HeroLevel);
		float num = landBattleAttackPower.GetPrimaryStrength();
		if (EnemyArmyManager.PrimaryStrengthForTheCurrentEnemySquad_UsedInBattleCalculator == landBattleAttackPower.heroSkillPrimaryType)
		{
			num *= 2f;
		}
		float total = Enemy_attackunit.GetTotal();
		float num2 = 1f;
		if (total > num + PowerDebuff_HackForMultipleAttacks)
		{
			num2 = num / total;
		}
		float num3 = CureentAliveEnemies;
		num3 *= num2;
		int num4 = (int)Math.Round(num3);
		if (num4 == 0)
		{
			PowerDebuff_HackForMultipleAttacks += num;
		}
		else
		{
			PowerDebuff_HackForMultipleAttacks = 0f;
		}
		KillThisManyEnemiesNow.Add(num4);
		if (landBattleAttackPower.heroSkillSecondaryType == HeroSkillSecondaryType.Debuff)
		{
			DoDamageToEnemyArmy(landBattleAttackPower, num);
		}
		else if (landBattleAttackPower.heroSkillSecondaryType == HeroSkillSecondaryType.PowerUp)
		{
			PowerUpPlayer(landBattleAttackPower, num);
		}
	}

	public void PowerUpPlayer(LandBattlePowerPack powerpack, float Power)
	{
		if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Attack_Damage)
		{
			BuffToGivePlayer.AttackDmg += Power;
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Critical)
		{
			BuffToGivePlayer.Critical += Power;
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Evade)
		{
			BuffToGivePlayer.Evade += Power;
		}
	}

	public void BattleComplete_ResetUnitHealthFromSpecialAttack(PlayerArmyHolder playerarmyholder, int ActuallyNumerOfUnitsAtEndOfBattle, LB_HealthBars lbhealthbarmanager)
	{
		if (!HasDoneSpecialAttack)
		{
			return;
		}
		HasDoneSpecialAttack = false;
		if (ActuallyNumerOfUnitsAtEndOfBattle == PlayerUnitsAtEndOfBattle_UnmodifiedFromBattleStart)
		{
			AddDifference(playerarmyholder, 0.2f);
		}
		else
		{
			int num = PlayerUnitsAtStartOfBattle - ActuallyNumerOfUnitsAtEndOfBattle;
			int num2 = PlayerUnitsAtStartOfBattle - PlayerUnitsAtEndOfBattle_UnmodifiedFromBattleStart;
			float num3 = 0f;
			if (num2 - num > 0)
			{
				num3 = (float)(num2 - num) / (float)num2;
			}
			if (num3 < 0f)
			{
				num3 = 0f;
			}
			else if (num3 > 1f)
			{
				num3 = 1f;
			}
			AddDifference(playerarmyholder, num3);
			int num4 = num2 - num;
			playerarmyholder.CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes += num4;
		}
		lbhealthbarmanager.BattleIsCompleteRevallidateAfterSpecials(ActuallyNumerOfUnitsAtEndOfBattle);
	}

	private void AddDifference(PlayerArmyHolder playerarmyholder, float Percentage_ZeroToOne)
	{
		float num = PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs.AttackDmg - playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.AttackDmg;
		if (num > 0f)
		{
			playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.AttackDmg += num * Percentage_ZeroToOne;
		}
		float num2 = PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs.Critical - playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Critical;
		if (num2 > 0f)
		{
			playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Critical += num2 * Percentage_ZeroToOne;
		}
		float num3 = PlayerArmyPVP_PrimaryUnit_AtGameStart_NoBuffs.Evade - playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Evade;
		if (num3 > 0f)
		{
			playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Evade += num3 * Percentage_ZeroToOne;
		}
	}

	public void DoDamageToEnemyArmy(LandBattlePowerPack powerpack, float Power)
	{
		float num = Power;
		if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Attack_Damage)
		{
			Power -= Enemy_attackunit.AttackDmg;
			Enemy_attackunit.AttackDmg -= num;
			if (Enemy_attackunit.AttackDmg < 0f)
			{
				Enemy_attackunit.AttackDmg = 0f;
			}
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Critical)
		{
			Power -= Enemy_attackunit.Critical;
			Enemy_attackunit.Critical -= num;
			if (Enemy_attackunit.Critical < 0f)
			{
				Enemy_attackunit.Critical = 0f;
			}
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Evade)
		{
			Power -= Enemy_attackunit.Evade;
			Enemy_attackunit.Evade -= num;
			if (Enemy_attackunit.Evade < 0f)
			{
				Enemy_attackunit.Evade = 0f;
			}
		}
		if (!(Power > 0f))
		{
			return;
		}
		Power *= 0.25f;
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Attack_Damage)
		{
			flag = false;
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Critical)
		{
			flag2 = false;
		}
		else if (powerpack.heroSkillPrimaryType == HeroSkillPrimaryType.Evade)
		{
			flag3 = false;
		}
		if (flag)
		{
			Enemy_attackunit.AttackDmg -= Power;
			if (Enemy_attackunit.AttackDmg < 0f)
			{
				Enemy_attackunit.AttackDmg = 0f;
			}
		}
		if (flag2)
		{
			Enemy_attackunit.Critical -= Power;
			if (Enemy_attackunit.Critical < 0f)
			{
				Enemy_attackunit.Critical = 0f;
			}
		}
		if (flag3)
		{
			Enemy_attackunit.Evade -= Power;
			if (Enemy_attackunit.Evade < 0f)
			{
				Enemy_attackunit.Evade = 0f;
			}
		}
	}

	public void CheckExisitingBattlesAtStartOfNewBattle()
	{
	}
}

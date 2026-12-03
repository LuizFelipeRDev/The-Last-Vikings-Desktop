using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.BeachBattle.BattleSimulator;

internal class Army
{
	public List<Vector3Int> weaponsForArmy_WithLevels_AndEvolution;

	public int NumberOfStandardTroopsInArmy;

	public int PVP_NumberOfUnitsInArmyIncludingHeroes_AfterSeatCull;

	public GenericAttackUnit PrimaryUnit;

	public GenericAttackUnit BasicUnit;

	public GenericAttackUnit PVP_PrimaryUnit;

	public int TotalPVP_ArmySizeIncludingHeroes;

	public List<Vector3Int> HeroesInThisArmy_AndLevels;

	public int LANDBATTLE_TotalUnits_IncludingHeroes;

	public Army()
	{
		NumberOfStandardTroopsInArmy = 1;
		weaponsForArmy_WithLevels_AndEvolution = new List<Vector3Int>();
		PrimaryUnit = new GenericAttackUnit();
		BasicUnit = new GenericAttackUnit();
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			BasicUnit.AttackDmg = UnitData.StandardUnitDamage_Multiplied;
			BasicUnit.Evade = UnitData.StandardUnitEvade_Multiplied;
			BasicUnit.Critical = UnitData.StandardUnitCritical_Multiplied;
		}
		else
		{
			BasicUnit.AttackDmg = UnitData.StandardUnitDamage;
			BasicUnit.Evade = UnitData.StandardUnitEvade;
			BasicUnit.Critical = UnitData.StandardUnitCritical;
		}
	}

	public void SetArmyForPlayer()
	{
		PrimaryUnit.AttackDmg = BasicUnit.AttackDmg;
		PrimaryUnit.Evade = BasicUnit.Evade;
		PrimaryUnit.Critical = BasicUnit.Critical;
	}

	public void CheckLandBattleUnitCount(Player player)
	{
		LANDBATTLE_TotalUnits_IncludingHeroes = player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
		if (player.playerarmy.getCurrentTotalUnitsInBaseCamp() < LANDBATTLE_TotalUnits_IncludingHeroes)
		{
			LANDBATTLE_TotalUnits_IncludingHeroes = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		}
		LANDBATTLE_TotalUnits_IncludingHeroes += player.herostatusinfo.HeroesForLandBattles.Count;
	}

	internal static Army VallidateLandBattleArmy(Player player)
	{
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			player.herostatusinfo.HeroesForLandBattles = new List<int>();
			player.herostatusinfo.HeroesForLandBattles.Add(0);
		}
		if (player.herostatusinfo.HeroesForLandBattles.Count == 0)
		{
			if (player.herostatusinfo.PrimarySelectedHeroID != -1)
			{
				player.herostatusinfo.HeroesForLandBattles.Add(player.herostatusinfo.PrimarySelectedHeroID);
			}
			else
			{
				player.herostatusinfo.HeroesForLandBattles.Add(0);
			}
		}
		Army army = new Army();
		army.CheckLandBattleUnitCount(player);
		army.PVP_PrimaryUnit = new GenericAttackUnit();
		army.PVP_PrimaryUnit.Combine(GetHeroListAsAttackUnit(player.herostatusinfo.HeroesForLandBattles, player));
		army.PVP_PrimaryUnit.Combine(GetPlayersCurrentWeaponsAsGnericAttackUnit(player));
		int num = player.siegetowerstatus.GetNumberOfTroopsThatCanBeDeployed();
		if (num > player.playerarmy.getCurrentTotalUnitsInBaseCamp())
		{
			num = player.playerarmy.getCurrentTotalUnitsInBaseCamp();
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			num += 15;
		}
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			genericAttackUnit.AttackDmg = player.playerarmy.BasicUnitStrength.AttackDmg * (float)num;
			genericAttackUnit.Critical = player.playerarmy.BasicUnitStrength.Critical * (float)num;
			genericAttackUnit.Evade = player.playerarmy.BasicUnitStrength.Evade * (float)num;
		}
		else
		{
			genericAttackUnit.Critical = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X * (float)num;
			genericAttackUnit.AttackDmg = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y * (float)num;
			genericAttackUnit.Evade = player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z * (float)num;
		}
		army.PVP_PrimaryUnit.Combine(genericAttackUnit);
		return army;
	}

	public HeroSkillPrimaryType GettPrimaryStrength_FromPrimaryPVPUnit()
	{
		return GetPrimaryStrength(PVP_PrimaryUnit);
	}

	public HeroSkillPrimaryType GettPrimaryStrength_FromPrimaryUnit()
	{
		return GetPrimaryStrength(PrimaryUnit);
	}

	private HeroSkillPrimaryType GetPrimaryStrength(GenericAttackUnit UnitToCheck)
	{
		HeroSkillPrimaryType result = HeroSkillPrimaryType.Attack_Damage;
		if (UnitToCheck.AttackDmg >= UnitToCheck.Critical)
		{
			if (!(UnitToCheck.AttackDmg >= UnitToCheck.Evade))
			{
				result = HeroSkillPrimaryType.Evade;
			}
		}
		else
		{
			result = HeroSkillPrimaryType.Critical;
			if (!(UnitToCheck.Critical >= UnitToCheck.Evade))
			{
				result = HeroSkillPrimaryType.Evade;
			}
		}
		return result;
	}

	public void AddPVP_Ally_ToPower(PlayerPVPInfo pvpinfo)
	{
		Army army = new Army();
		army.weaponsForArmy_WithLevels_AndEvolution = pvpinfo.AllyWeaponsAndLevels;
		army.VallidatePVP_Army(pvpinfo.AllyHeroesAndLevels, pvpinfo.AllyBoatSeats, pvpinfo.AllyStandardVikings, pvpinfo.GetAlly_BasicUnitStats_Float(), pvpinfo.GetAlly_BasicUnitStats_GenericAttackUnit());
		PVP_PrimaryUnit.Combine(army.PVP_PrimaryUnit);
	}

	internal static GenericAttackUnit GetHeroListAsAttackUnit(List<int> Heroes, Player player)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		for (int i = 0; i < Heroes.Count; i++)
		{
			GenericAttackUnit thisHero = HeroData.GetThisHero((HEROTYPE)Heroes[i], player.herostatusinfo.herostatuses[Heroes[i]].GetAsscensionLevel(), player.herostatusinfo.herostatuses[Heroes[i]].GetEvolutionLevel());
			genericAttackUnit.Combine(thisHero);
		}
		return genericAttackUnit;
	}

	internal static GenericAttackUnit GetPlayersCurrentWeaponsAsGnericAttackUnit(Player player)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		for (int i = 0; i < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; i++)
		{
			if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X > -1)
			{
				genericAttackUnit.Combine(WeaponData.getWeaponPower((Weapon)player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X, player.inventory.weaponsInventory.WeaponInventoryStatus[player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X].CurrentUpgradeLevel));
			}
		}
		return genericAttackUnit;
	}

	public void VallidatePVP_Army(List<Vector3Int> HerosAndLevels, int MaximumAvailableSeats, int TotalNormalVikings, Vector3 BasisScatsForUnit_Depricated, GenericAttackUnit BasicUnitStrength)
	{
		PVP_NumberOfUnitsInArmyIncludingHeroes_AfterSeatCull = 0;
		PVP_PrimaryUnit = new GenericAttackUnit();
		int num = MaximumAvailableSeats - HerosAndLevels.Count;
		if (num < 0)
		{
			num = 0;
		}
		if (TotalNormalVikings < num)
		{
			num = TotalNormalVikings;
		}
		PVP_NumberOfUnitsInArmyIncludingHeroes_AfterSeatCull = MathStuff.MinInt(MaximumAvailableSeats, HerosAndLevels.Count + TotalNormalVikings);
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			PVP_PrimaryUnit.AttackDmg += BasicUnitStrength.AttackDmg * (float)num;
			PVP_PrimaryUnit.Critical += BasicUnitStrength.Critical * (float)num;
			PVP_PrimaryUnit.Evade += BasicUnitStrength.Evade * (float)num;
		}
		else
		{
			PVP_PrimaryUnit.AttackDmg += BasisScatsForUnit_Depricated.X * (float)num;
			PVP_PrimaryUnit.Critical += BasisScatsForUnit_Depricated.Y * (float)num;
			PVP_PrimaryUnit.Evade += BasisScatsForUnit_Depricated.Z * (float)num;
		}
		TotalPVP_ArmySizeIncludingHeroes = TotalNormalVikings;
		for (int i = 0; i < HerosAndLevels.Count; i++)
		{
			if (i < MaximumAvailableSeats)
			{
				GenericAttackUnit thisHero = HeroData.GetThisHero((HEROTYPE)HerosAndLevels[i].X, HerosAndLevels[i].Y, HerosAndLevels[i].Z);
				PVP_PrimaryUnit.Combine(thisHero);
			}
		}
		for (int j = 0; j < weaponsForArmy_WithLevels_AndEvolution.Count; j++)
		{
			GenericAttackUnit weaponPower = WeaponData.getWeaponPower((Weapon)weaponsForArmy_WithLevels_AndEvolution[j].X, weaponsForArmy_WithLevels_AndEvolution[j].Y);
			PVP_PrimaryUnit.Combine(weaponPower);
		}
	}
}

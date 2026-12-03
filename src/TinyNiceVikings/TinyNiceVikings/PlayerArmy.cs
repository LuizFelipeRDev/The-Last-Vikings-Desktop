using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class PlayerArmy
{
	internal static bool ResynchTownArmySize;

	private long CurrentTotalUnitsInBaseCamp;

	public Army armyinBoat;

	public Army PVParmy;

	public Army PVParmyMaximumIfAllSeatsBuilt;

	public GenericAttackUnit BasicUnitStrength;

	public Vector3 BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone;

	public PlayerArmy()
	{
		CurrentTotalUnitsInBaseCamp = 0L;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			BasicUnitStrength = new GenericAttackUnit();
			BasicUnitStrength.Critical = UnitData.StandardUnitCritical_Multiplied;
			BasicUnitStrength.AttackDmg = UnitData.StandardUnitDamage_Multiplied;
			BasicUnitStrength.Evade = UnitData.StandardUnitEvade_Multiplied;
		}
		else
		{
			BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone = new Vector3(UnitData.StandardUnitCritical, UnitData.StandardUnitDamage, UnitData.StandardUnitEvade);
		}
	}

	public void AddUnitToArmy(int NumberToGive = 1)
	{
		if (NumberToGive != 0)
		{
			CurrentTotalUnitsInBaseCamp += NumberToGive;
			ResynchTownArmySize = true;
		}
	}

	public int getCurrentTotalUnitsInBaseCamp()
	{
		return (int)CurrentTotalUnitsInBaseCamp;
	}

	public void FullyVallidatePVPArmyForPlayer(Player player, int SeatsBuilt, int MaxSeats)
	{
		PVParmy = new Army();
		PVParmyMaximumIfAllSeatsBuilt = new Army();
		PVParmy.SetArmyForPlayer();
		PVParmyMaximumIfAllSeatsBuilt.SetArmyForPlayer();
		SetGenericAttackUnitForArmy(player, IsPVPArmy: true, SeatsBuilt, MaxSeats);
		List<Vector3Int> list = new List<Vector3Int>();
		for (int i = 0; i < player.herostatusinfo.HeroesForPVP.Count; i++)
		{
			if (player.herostatusinfo.HeroesForPVP[i] > -1)
			{
				list.Add(new Vector3Int(player.herostatusinfo.HeroesForPVP[i], player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetAsscensionLevel(), player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetEvolutionLevel()));
			}
		}
		PVParmy.weaponsForArmy_WithLevels_AndEvolution = new List<Vector3Int>();
		for (int j = 0; j < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; j++)
		{
			if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X > -1)
			{
				PVParmy.weaponsForArmy_WithLevels_AndEvolution.Add(new Vector3Int(player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X, player.inventory.weaponsInventory.WeaponInventoryStatus[player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].X].CurrentUpgradeLevel, player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[j].Y));
			}
		}
		PVParmy.VallidatePVP_Army(list, SeatsBuilt, (int)CurrentTotalUnitsInBaseCamp, BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone, BasicUnitStrength);
	}

	public void VallidateArmy(Player player)
	{
		if (armyinBoat == null)
		{
			armyinBoat = new Army();
		}
		armyinBoat.SetArmyForPlayer();
		SetGenericAttackUnitForArmy(player);
	}

	private void SetGenericAttackUnitForArmy(Player player, bool IsPVPArmy = false, int SeatsBuilt = 0, int MaxSeats = 0)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		if (IsPVPArmy)
		{
			if (FlagSettings.UseNewRoundingForAttackUnits)
			{
				PVParmy.PrimaryUnit.SetUp(player.playerarmy.BasicUnitStrength.Evade, player.playerarmy.BasicUnitStrength.AttackDmg, player.playerarmy.BasicUnitStrength.Critical);
				PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.SetUp(player.playerarmy.BasicUnitStrength.Evade, player.playerarmy.BasicUnitStrength.AttackDmg, player.playerarmy.BasicUnitStrength.Critical);
			}
			else
			{
				PVParmy.PrimaryUnit.SetUp(player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z, player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y, player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X);
				PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.SetUp(player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z, player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y, player.playerarmy.BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X);
			}
		}
		else if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			armyinBoat.PrimaryUnit.SetUp(player.playerarmy.BasicUnitStrength.Evade, player.playerarmy.BasicUnitStrength.AttackDmg, player.playerarmy.BasicUnitStrength.Critical);
		}
		else
		{
			armyinBoat.PrimaryUnit.SetUp(UnitData.StandardUnitEvade, UnitData.StandardUnitDamage, UnitData.StandardUnitCritical);
		}
		genericAttackUnit.Combine(GetWeaponStength(player));
		if (IsPVPArmy)
		{
			bool flag = false;
			for (int i = 0; i < player.herostatusinfo.HeroesForPVP.Count; i++)
			{
				genericAttackUnit.Combine(HeroData.GetThisHero((HEROTYPE)player.herostatusinfo.HeroesForPVP[i], player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetAsscensionLevel(), player.herostatusinfo.herostatuses[player.herostatusinfo.HeroesForPVP[i]].GetEvolutionLevel()));
				if (!flag && i >= SeatsBuilt - 1)
				{
					flag = true;
					PVParmy.PrimaryUnit.Combine(genericAttackUnit);
				}
			}
			if (!flag)
			{
				PVParmy.PrimaryUnit.Combine(genericAttackUnit);
			}
			PVParmyMaximumIfAllSeatsBuilt.PrimaryUnit.Combine(genericAttackUnit);
		}
		else
		{
			HeroActiveSpecialsData.SetUpHeroSpecial(HEROTYPE.None, 0, player);
			if (player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
			{
				genericAttackUnit.Combine(HeroData.GetThisHero((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel(), player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetEvolutionLevel()));
				HeroActiveSpecialsData.SetUpHeroSpecial((HEROTYPE)player.herostatusinfo.PrimarySelectedHeroID, player.herostatusinfo.herostatuses[player.herostatusinfo.PrimarySelectedHeroID].GetAsscensionLevel(), player);
			}
			armyinBoat.PrimaryUnit.Combine(genericAttackUnit);
		}
	}

	public GenericAttackUnit GetWeaponStength(Player player)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		ActiveWeapon[] weaponInventoryStatus = player.inventory.weaponsInventory.WeaponInventoryStatus;
		foreach (ActiveWeapon activeWeapon in weaponInventoryStatus)
		{
			if (activeWeapon.IsCurrentlyInUse)
			{
				genericAttackUnit.Combine(WeaponData.getWeaponPower(activeWeapon.weapon, player.inventory.weaponsInventory.WeaponInventoryStatus[(int)activeWeapon.weapon].CurrentUpgradeLevel));
			}
		}
		return genericAttackUnit;
	}

	public void GoToWar(int NumberOfUnitsInBoat, Player player, List<Vector2> seatpositions)
	{
		armyinBoat = new Army();
		armyinBoat.NumberOfStandardTroopsInArmy = NumberOfUnitsInBoat;
		if (armyinBoat.NumberOfStandardTroopsInArmy == 0)
		{
			armyinBoat.NumberOfStandardTroopsInArmy = 1;
		}
		SetGenericAttackUnitForArmy(player);
	}

	public void SaveThisPlayerArmyData(Writer writer)
	{
		writer.WriteLong("g", CurrentTotalUnitsInBaseCamp);
	}

	public void LoadThisPlayerArmyData(Reader reader, int VersionNumber_ForLoad)
	{
		reader.ReadLong("g", ref CurrentTotalUnitsInBaseCamp);
	}

	public void SaveV14(Writer writer)
	{
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			writer.WriteFloat("g", BasicUnitStrength.Evade);
			writer.WriteFloat("g", BasicUnitStrength.Critical);
			writer.WriteFloat("g", BasicUnitStrength.AttackDmg);
		}
		else
		{
			writer.WriteFloat("g", BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X);
			writer.WriteFloat("g", BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y);
			writer.WriteFloat("g", BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z);
		}
	}

	public void LoadV14(Reader reader)
	{
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			BasicUnitStrength = new GenericAttackUnit();
			reader.ReadFloat("g", ref BasicUnitStrength.Evade);
			reader.ReadFloat("g", ref BasicUnitStrength.Critical);
			reader.ReadFloat("g", ref BasicUnitStrength.AttackDmg);
			if (BasicUnitStrength.Critical < UnitData.StandardUnitCritical_Multiplied)
			{
				BasicUnitStrength.Critical = UnitData.StandardUnitCritical_Multiplied;
			}
			if (BasicUnitStrength.AttackDmg < UnitData.StandardUnitDamage_Multiplied)
			{
				BasicUnitStrength.AttackDmg = UnitData.StandardUnitDamage_Multiplied;
			}
			if (BasicUnitStrength.Evade < UnitData.StandardUnitEvade_Multiplied)
			{
				BasicUnitStrength.Evade = UnitData.StandardUnitEvade_Multiplied;
			}
		}
		else
		{
			reader.ReadFloat("g", ref BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.X);
			reader.ReadFloat("g", ref BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Y);
			reader.ReadFloat("g", ref BaseUnitStrength_crit_dam_eva_DEPRICATED_Gone.Z);
		}
	}
}

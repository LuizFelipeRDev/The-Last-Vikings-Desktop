using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Boats;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network.PVP.PlayerStatus;

namespace TinyNiceVikings.PVPRaid.Oponent;

internal class CurrentOponent
{
	public string DisplayName;

	public string Viking_UID;

	public List<Vector3Int> HerosAndLevels;

	public BoatType boattype;

	public int NumberOfSeatsInThisBoat;

	public List<Vector3Int> WaeponsAndLevels;

	public Vector3Int BasicUnitStats;

	public int TotalNormalVikingsLeft;

	public List<string> NemesisUID;

	public int NemesisAvatarIndex;

	public PlayerInventory OpponentInventory;

	public int[] ExtraValuesForServerScrewUpsWhereValueIsUnderZeroForBattleCount;

	public Army OpponentBoatArmy;

	private List<int> SelectedHeroes;

	public CurrentOponent()
	{
		NemesisUID = new List<string>();
		SelectedHeroes = new List<int>();
		OpponentInventory = new PlayerInventory(IsOpponent: true);
		OpponentBoatArmy = new Army();
		if (!FlagSettings.FakeRaidOponent)
		{
		}
	}

	public GenericAttackUnit GetBasicUnitAsGenericAttackUnits()
	{
		if (BasicUnitStats == null)
		{
		}
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		genericAttackUnit.AttackDmg = (float)BasicUnitStats.X * 0.1f;
		genericAttackUnit.Critical = (float)BasicUnitStats.Y * 0.1f;
		genericAttackUnit.Evade = (float)BasicUnitStats.Z * 0.1f;
		return genericAttackUnit;
	}

	public Vector3 GetBasicUnitAsFloats()
	{
		if (BasicUnitStats == null)
		{
			return Vector3.One;
		}
		return new Vector3((float)BasicUnitStats.X * 0.1f, (float)BasicUnitStats.Y * 0.1f, (float)BasicUnitStats.Z * 0.1f);
	}

	public bool CheckForIsThisANemesisBattle(string PlayerVikingUID)
	{
		bool result = false;
		for (int i = 0; i < NemesisUID.Count; i++)
		{
			if (NemesisUID[i] == PlayerVikingUID)
			{
				result = true;
			}
		}
		return result;
	}

	public int GetCount(int ReourceBaseCount, int NumberPlayerStole, bool IsFromMessage, bool IsGold)
	{
		int num = 0;
		num = (int)Math.Ceiling((float)ReourceBaseCount * ((float)Game1.PVPPercentX4 / 4f * 0.01f));
		if (num < 0)
		{
			num = 0;
		}
		else if (num > 150)
		{
			if (IsGold && num > 1000)
			{
				num = 1000;
			}
			else if (!IsGold)
			{
				num = 50;
			}
		}
		return num;
	}

	public Army GetPVPArmy()
	{
		OpponentBoatArmy = new Army();
		OpponentBoatArmy.HeroesInThisArmy_AndLevels = new List<Vector3Int>();
		for (int i = 0; i < HerosAndLevels.Count; i++)
		{
			Vector3Int item = new Vector3Int(HerosAndLevels[i].X, HerosAndLevels[i].Y, HerosAndLevels[i].Z);
			OpponentBoatArmy.HeroesInThisArmy_AndLevels.Add(item);
		}
		OpponentBoatArmy.weaponsForArmy_WithLevels_AndEvolution = new List<Vector3Int>();
		for (int j = 0; j < WaeponsAndLevels.Count; j++)
		{
			if (WaeponsAndLevels[j].X >= 0)
			{
				OpponentBoatArmy.weaponsForArmy_WithLevels_AndEvolution.Add(new Vector3Int(WaeponsAndLevels[j].X, WaeponsAndLevels[j].Y, WaeponsAndLevels[j].Z));
			}
		}
		OpponentBoatArmy.VallidatePVP_Army(HerosAndLevels, NumberOfSeatsInThisBoat, TotalNormalVikingsLeft, GetBasicUnitAsFloats(), GetBasicUnitAsGenericAttackUnits());
		return OpponentBoatArmy;
	}

	private void SetUpRandomPerson()
	{
		Random random = new Random();
		int num = random.Next(0, 10);
		DisplayName = "Bob";
		switch (num)
		{
		case 0:
			DisplayName = "Player876";
			break;
		case 1:
			DisplayName = "Sludgebeast";
			break;
		case 2:
			DisplayName = "Gorkie";
			break;
		case 3:
			DisplayName = "Viking Thomas";
			break;
		case 4:
			DisplayName = "Sarah The Great!";
			break;
		case 5:
			DisplayName = "PlubinsGubbs";
			break;
		case 6:
			DisplayName = "BobaFatt";
			break;
		case 7:
			DisplayName = "Buzzo";
			break;
		case 8:
			DisplayName = "Springs";
			break;
		case 9:
			DisplayName = "JohnnyDepth";
			break;
		}
		int num2 = random.Next(0, 100);
		int maxValue = random.Next(num2, num2 + num2 * 2);
		OpponentInventory.AddInventoryForOpponentDebugOpponentCreation(LootType.Gold, random.Next(num2, maxValue));
		OpponentInventory.AddInventoryForOpponentDebugOpponentCreation(LootType.Cloth, random.Next(num2, maxValue));
		OpponentInventory.AddInventoryForOpponentDebugOpponentCreation(LootType.Wood, random.Next(num2, maxValue));
		OpponentInventory.AddInventoryForOpponentDebugOpponentCreation(LootType.Rope, random.Next(num2, maxValue));
		OpponentInventory.AddInventoryForOpponentDebugOpponentCreation(LootType.Nails, random.Next(num2, maxValue));
		OpponentBoatArmy.NumberOfStandardTroopsInArmy = Game1.Rnd.Next(3, 25);
		SelectedHeroes.Add(Game1.Rnd.Next(0, 90));
		SelectedHeroes.Add(Game1.Rnd.Next(0, 90));
		SelectedHeroes.Add(Game1.Rnd.Next(0, 90));
		OpponentBoatArmy.SetArmyForPlayer();
	}

	public void CreateOpponentFromServerResponse(GetOponentStatus_Response inresponse)
	{
	}
}

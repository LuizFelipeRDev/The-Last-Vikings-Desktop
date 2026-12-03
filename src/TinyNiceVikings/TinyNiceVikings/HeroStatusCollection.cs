using System.Collections.Generic;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings;

internal class HeroStatusCollection
{
	public HeroStatus[] herostatuses;

	public List<int> CurrelyEquippedWeaponIndexes;

	public int PrimarySelectedHeroID;

	public List<int> HeroesForPVP;

	public List<int> HeroesForLandBattles;

	private int HeroesToLoad_Hack;

	internal static int SelectedHero = -1;

	private NumberObfiscatorV1 HEV;

	public bool HasBeenCompromised;

	public HeroStatusCollection(Player player)
	{
		PrimarySelectedHeroID = 0;
		HEV = new NumberObfiscatorV1(Game1.Rnd);
		HEV.SetNewValue(1);
		CreateArray(player);
		HeroesForPVP = new List<int>();
		HeroesForLandBattles = new List<int>();
		HeroesForLandBattles.Add(0);
		HasBeenCompromised = false;
	}

	public bool UnnasignPVPHeroByHeroID(int heroID)
	{
		for (int i = 0; i < HeroesForPVP.Count; i++)
		{
			if (HeroesForPVP[i] == heroID)
			{
				HeroesForPVP.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public bool UnnasignPVPHero(int SlotID, bool IsForPVPBoatArmy)
	{
		bool result = false;
		if (IsForPVPBoatArmy)
		{
			if (SlotID < HeroesForPVP.Count)
			{
				result = true;
				HeroesForPVP.RemoveAt(SlotID);
			}
		}
		else if (SlotID < HeroesForLandBattles.Count)
		{
			result = true;
			HeroesForLandBattles.RemoveAt(SlotID);
		}
		return result;
	}

	public bool TryToAssignThisPVPHero(HEROTYPE hero, int MaxSlots, out bool AlreadyInList, bool IsForPVPBoatArmy)
	{
		bool result = false;
		AlreadyInList = false;
		if ((int)hero < herostatuses.Length && herostatuses[(int)hero].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
		{
			if (IsForPVPBoatArmy)
			{
				for (int i = 0; i < HeroesForPVP.Count; i++)
				{
					if (HeroesForPVP[i] == (int)hero)
					{
						AlreadyInList = true;
					}
				}
				if (!AlreadyInList && HeroesForPVP.Count < MaxSlots)
				{
					HeroesForPVP.Add((int)hero);
					result = true;
				}
			}
			else
			{
				for (int j = 0; j < HeroesForLandBattles.Count; j++)
				{
					if (HeroesForLandBattles[j] == (int)hero)
					{
						AlreadyInList = true;
					}
				}
				if (!AlreadyInList && HeroesForLandBattles.Count < MaxSlots)
				{
					HeroesForLandBattles.Add((int)hero);
					result = true;
				}
			}
		}
		return result;
	}

	public void SelectThisHeroForSinglePlayerBattle(int HeroIndex)
	{
		PrimarySelectedHeroID = HeroIndex;
		Gpgs_Heroes.AssignedPrimaryHero();
	}

	private void CreateArray(Player player)
	{
		herostatuses = new HeroStatus[90];
		for (int i = 0; i < herostatuses.Length; i++)
		{
			herostatuses[i] = new HeroStatus();
		}
		if (FlagSettings.GivePlayerStuffAtStartOfGame)
		{
			herostatuses[3].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, player, IsIniakize: true);
		}
		herostatuses[0].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, player, IsIniakize: true);
		DoVD(ForceOK: true);
	}

	public void LevelUpFromGP(int heroIndex, Player player, int TargetLev)
	{
		int num = 0;
		while (herostatuses[heroIndex].GetAsscensionLevel() < TargetLev)
		{
			herostatuses[heroIndex].LevelUpThisHero(heroIndex, player, Force: true);
			num++;
			if (num > 99)
			{
				TargetLev = 0;
			}
		}
		DoVD(ForceOK: true);
	}

	public void LevelUp(int heroIndex, Player player)
	{
		if (DoVD(ForceOK: false) && herostatuses[heroIndex].LevelUpThisHero(heroIndex, player))
		{
			DoVD(ForceOK: true);
		}
	}

	public bool DoVD(bool ForceOK)
	{
		ForceOK = true;
		bool VallidationSucceeded = false;
		int num = HEV.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded && !ForceOK)
		{
			VallidationSucceeded = false;
		}
		else
		{
			int num2 = 0;
			for (int i = 0; i < herostatuses.Length; i++)
			{
				if (herostatuses[i].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
				{
					num2++;
					num2 += herostatuses[i].GetEvolutionLevel();
					num2 += herostatuses[i].GetAsscensionLevel();
				}
			}
			if (!ForceOK)
			{
				VallidationSucceeded = ((num2 == num) ? true : false);
			}
			else
			{
				VallidationSucceeded = true;
				HEV.ForceSetNewValue(Game1.Rnd, num2);
			}
			if (!VallidationSucceeded)
			{
				for (int j = 0; j < herostatuses.Length; j++)
				{
					if (herostatuses[j].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
					{
						herostatuses[j].StarsCollected = 1;
					}
				}
				HasBeenCompromised = true;
			}
		}
		return VallidationSucceeded;
	}

	public bool TryToEvolve(int HeroIndex, Player player)
	{
		bool result = false;
		if (DoVD(ForceOK: false) && herostatuses[HeroIndex].GetEvolutionLevel() == 0)
		{
			herostatuses[HeroIndex].SetEvolutionLevel(herostatuses[HeroIndex].GetEvolutionLevel() + 1, player);
			result = true;
			DoVD(ForceOK: true);
		}
		return result;
	}

	public bool TryToCancelNewStatus(int HeroIndex)
	{
		bool result = false;
		if (herostatuses[HeroIndex].IsNew)
		{
			herostatuses[HeroIndex].IsNew = false;
			result = true;
		}
		return result;
	}

	public bool HasNewHeroToTransfer()
	{
		bool result = false;
		for (int i = 1; i < herostatuses.Length; i++)
		{
			if (herostatuses[i].Getherocollectedstatus() == HeroCollectedState.WaitingForReincarnationAfterRefinding || herostatuses[i].Getherocollectedstatus() == HeroCollectedState.FoundWaitingForTransfer)
			{
				result = true;
			}
		}
		return result;
	}

	public int HasNewHero()
	{
		int result = -1;
		for (int i = 1; i < herostatuses.Length; i++)
		{
			if (herostatuses[i].IsNew)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public int hasHeroThatCanLevelUp()
	{
		int result = -1;
		for (int i = 1; i < herostatuses.Length; i++)
		{
			if (herostatuses[i].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive && herostatuses[i].CheckIsreadyToLevelUp(i))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public int GetIndexOfHeroToBeTaken()
	{
		int result = -1;
		int num = 0;
		for (int i = 1; i < herostatuses.Length; i++)
		{
			if (herostatuses[i].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive)
			{
				num++;
			}
		}
		int num2 = Game1.Rnd.Next(0, num);
		for (int j = 1; j < herostatuses.Length; j++)
		{
			if (herostatuses[j].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive && num2 > 0)
			{
				num2--;
				if (num2 < 0)
				{
					result = j;
				}
			}
		}
		return result;
	}

	public void LoseThisHeroToOdin(int HeroIndex)
	{
		if (!FlagSettings.DiableLosingHerosToOdin)
		{
			herostatuses[HeroIndex].LoseHeroToOdin(HeroIndex);
		}
	}

	public bool IsThisHeroReadyToLevelUp(int HeroIndex)
	{
		return herostatuses[HeroIndex].CheckIsreadyToLevelUp(HeroIndex);
	}

	public void AddXP_AfterSinglePlayerMission(Player player)
	{
		int num = player.livestats.CurrentDistainceForRun;
		if (player.stats.IsUsingAutoFire)
		{
			num = (int)((float)num * 0.5f);
		}
		while (num > 0)
		{
			bool CurrentlyAtTopeLevel;
			int xPTarget_ForNextLevel = HeroXPData.GetXPTarget_ForNextLevel(herostatuses[PrimarySelectedHeroID].SubAssencion_XPLevel, herostatuses[PrimarySelectedHeroID].GetAsscensionLevel(), out CurrentlyAtTopeLevel);
			if (xPTarget_ForNextLevel > herostatuses[PrimarySelectedHeroID].XP + num)
			{
				herostatuses[PrimarySelectedHeroID].XP += num;
				num = 0;
			}
			else if (!CurrentlyAtTopeLevel)
			{
				int num2 = xPTarget_ForNextLevel - herostatuses[PrimarySelectedHeroID].XP;
				num -= num2;
				herostatuses[PrimarySelectedHeroID].XP = 0;
				herostatuses[PrimarySelectedHeroID].SubAssencion_XPLevel++;
			}
			else
			{
				num = 0;
			}
		}
		player.livestats.CurrentDistainceForRun = 0;
	}

	public void NewHeroFound(HEROTYPE herotype, Player player)
	{
		herostatuses[(int)herotype].Setherocollectedstatus(HeroCollectedState.FoundWaitingForTransfer, player);
		herostatuses[(int)herotype].IsNew = true;
	}

	public void AddHeroSTone(int NumberToAdd = 1)
	{
	}

	public void TransferHeroesAfterRevealScreen(Player player)
	{
		for (int i = 1; i < herostatuses.Length; i++)
		{
			if (herostatuses[i].Getherocollectedstatus() == HeroCollectedState.FoundWaitingForTransfer && DoVD(ForceOK: false))
			{
				herostatuses[i].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, player);
				Gpgs_Heroes.TotalUniqueHeroesUnlocked();
				Gpgs_Heroes.eventHeroesFoundFromLandBattleGacha();
				Gpgs_Heroes.HeroesFoundTotal_IncludingDuplicates();
				player.stats.TotalHeroesUnlocked++;
				player.achievements.UnlockedHero(player.stats.TotalHeroesUnlocked);
				if (herostatuses[i].IsNew)
				{
					ShortCutmanager.NewHero = true;
				}
				DoVD(ForceOK: true);
			}
		}
	}

	public void GiveHeroFromPreliumGacha(int HeroIndex, Player player, int _AscensionLevel)
	{
		if (HeroIndex < herostatuses.Length && herostatuses[HeroIndex].Getherocollectedstatus() != HeroCollectedState.Found_And_Alive && DoVD(ForceOK: true))
		{
			herostatuses[HeroIndex].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, player);
			herostatuses[HeroIndex].SetAssencionLevel(_AscensionLevel, player);
			DoVD(ForceOK: true);
			Gpgs_Heroes.TotalUniqueHeroesUnlocked();
			Gpgs_Heroes.HeroesFoundTotal_IncludingDuplicates();
			Gpgs_Heroes.eventHeroPruchasedFromGhostShip();
			herostatuses[HeroIndex].IsNew = true;
			player.stats.TotalHeroesUnlocked++;
			player.achievements.UnlockedHero(player.stats.TotalHeroesUnlocked);
			ShortCutmanager.NewHero = true;
		}
	}

	public void SaveHeroStatusCollection(Writer writer)
	{
		writer.WriteInt("h", HeroesForPVP.Count);
		for (int i = 0; i < HeroesForPVP.Count; i++)
		{
			writer.WriteInt("h", HeroesForPVP[i]);
		}
		writer.WriteInt("e", PrimarySelectedHeroID);
		writer.WriteInt("e", SelectedHero);
		writer.WriteInt("e", herostatuses.Length);
		for (int j = 0; j < herostatuses.Length; j++)
		{
			herostatuses[j].SaveHeroStatus(writer);
		}
	}

	public void LoadHeroStatusCollection(Reader reader, int VersionNumber_ForLoad, Player player)
	{
		int _out = 0;
		HeroesForPVP = new List<int>();
		reader.ReadInt("h", ref _out);
		for (int i = 0; i < _out; i++)
		{
			int _out2 = 0;
			reader.ReadInt("h", ref _out2);
			HeroesForPVP.Add(_out2);
		}
		reader.ReadInt("e", ref PrimarySelectedHeroID);
		reader.ReadInt("e", ref SelectedHero);
		CreateArray(player);
		_out = 0;
		reader.ReadInt("e", ref _out);
		HeroesToLoad_Hack = _out;
		for (int j = 0; j < _out; j++)
		{
			herostatuses[j].LoadHeroStatus(reader);
		}
	}

	public void LoadV16(Reader reader)
	{
		HeroesForLandBattles = new List<int>();
		int _out = 0;
		reader.ReadInt("e", ref _out);
		int _out2 = 0;
		for (int i = 0; i < _out; i++)
		{
			reader.ReadInt("e", ref _out2);
			HeroesForLandBattles.Add(_out2);
		}
	}

	public void SaveV16(Writer writer)
	{
		writer.WriteInt("e", HeroesForLandBattles.Count);
		for (int i = 0; i < HeroesForLandBattles.Count; i++)
		{
			writer.WriteInt("e", HeroesForLandBattles[i]);
		}
	}

	public void LoadV32(Reader reader, int VersionForLoad)
	{
		if (VersionForLoad < 32)
		{
			DoVD(ForceOK: true);
			return;
		}
		HEV.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		reader.ReadBool("f", ref HasBeenCompromised);
		for (int i = 0; i < HeroesToLoad_Hack; i++)
		{
			herostatuses[i].LoadV32(reader);
		}
	}

	public void SaveV32(Writer writer)
	{
		HEV.SaveObfiscator(writer);
		writer.WriteBool("f", HasBeenCompromised);
		for (int i = 0; i < herostatuses.Length; i++)
		{
			herostatuses[i].SaveV32(writer);
		}
	}
}

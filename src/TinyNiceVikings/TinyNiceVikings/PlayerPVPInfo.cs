using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings;

internal class PlayerPVPInfo
{
	public string SelectedNemesisUID;

	public string SelectedNemesisDisplayName;

	public bool HasSelectedANemesis;

	public List<DateTime> SecondaryNemesisIDsExpiryTimes;

	public List<string> SecondaryNemesisIDs;

	private int TotalMaximumNemesisID;

	public int NemesisAvatarIndex;

	public bool HasAlly;

	public string AllyName;

	public string AllyUID;

	public List<Vector3Int> AllyHeroesAndLevels;

	public List<Vector3Int> AllyWeaponsAndLevels;

	public int AllyStandardVikings;

	public int AllyBoatSeats;

	public BoatType AllyBoatType;

	private Vector3Int Ally_BasicUnitStats;

	public List<BattleRecord> battlerecords;

	public int BeachSkulls;

	public NumberObfiscatorV1 PvpStam;

	public NumberObfiscatorV1 PvpStamVsFriendsRemain;

	public PlayerPVPInfo()
	{
		SecondaryNemesisIDsExpiryTimes = new List<DateTime>();
		SecondaryNemesisIDs = new List<string>();
		AllyName = "";
		HasAlly = false;
		AllyHeroesAndLevels = new List<Vector3Int>();
		AllyWeaponsAndLevels = new List<Vector3Int>();
		battlerecords = new List<BattleRecord>();
		PvpStam = new NumberObfiscatorV1(Game1.Rnd);
		PvpStamVsFriendsRemain = new NumberObfiscatorV1(Game1.Rnd);
	}

	public GenericAttackUnit GetAlly_BasicUnitStats_GenericAttackUnit()
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		genericAttackUnit.AttackDmg = (float)Ally_BasicUnitStats.X * 0.1f;
		genericAttackUnit.Critical = (float)Ally_BasicUnitStats.Y * 0.1f;
		genericAttackUnit.Evade = (float)Ally_BasicUnitStats.Z * 0.1f;
		return genericAttackUnit;
	}

	public Vector3 GetAlly_BasicUnitStats_Float()
	{
		return new Vector3((float)Ally_BasicUnitStats.X * 0.1f, (float)Ally_BasicUnitStats.Y * 0.1f, (float)Ally_BasicUnitStats.Z * 0.1f);
	}

	public void SetUpAllyFromCurrentOpponent()
	{
		HasAlly = true;
		AllyName = OponentManager.currentoponent.DisplayName;
		AllyUID = OponentManager.currentoponent.Viking_UID;
		AllyHeroesAndLevels = new List<Vector3Int>();
		for (int i = 0; i < OponentManager.currentoponent.HerosAndLevels.Count; i++)
		{
			AllyHeroesAndLevels.Add(new Vector3Int(OponentManager.currentoponent.HerosAndLevels[i].X, OponentManager.currentoponent.HerosAndLevels[i].Y, OponentManager.currentoponent.HerosAndLevels[i].Z));
		}
		AllyWeaponsAndLevels = new List<Vector3Int>();
		for (int j = 0; j < OponentManager.currentoponent.WaeponsAndLevels.Count; j++)
		{
			AllyWeaponsAndLevels.Add(new Vector3Int(OponentManager.currentoponent.WaeponsAndLevels[j].X, OponentManager.currentoponent.WaeponsAndLevels[j].Y, OponentManager.currentoponent.WaeponsAndLevels[j].Z));
		}
		AllyStandardVikings = OponentManager.currentoponent.TotalNormalVikingsLeft;
		AllyBoatSeats = OponentManager.currentoponent.NumberOfSeatsInThisBoat;
		AllyBoatType = OponentManager.currentoponent.boattype;
		Ally_BasicUnitStats = new Vector3Int(OponentManager.currentoponent.BasicUnitStats.X, OponentManager.currentoponent.BasicUnitStats.Y, OponentManager.currentoponent.BasicUnitStats.Z);
	}

	public void CancelAlly()
	{
		HasAlly = false;
	}

	public void DeselectNemesis(bool IsPrimaryNemesis, int ListNemesisIndex, Player player)
	{
		if (IsPrimaryNemesis)
		{
			HasSelectedANemesis = false;
			SelectedNemesisUID = "";
			SelectedNemesisDisplayName = "";
			player.pvp_ticketsystem.SetUploadArmy();
		}
	}

	private int GetIndex(string UIDOfOpponent, out bool Corruption)
	{
		bool flag = false;
		int result = -1;
		Corruption = false;
		if (string.IsNullOrEmpty(UIDOfOpponent))
		{
			Corruption = true;
			return -1;
		}
		for (int i = 0; i < battlerecords.Count; i++)
		{
			if (battlerecords[i].V_UIDOfOpponent == UIDOfOpponent)
			{
				flag = true;
				result = i;
			}
		}
		return result;
	}

	public void AddLocalBattleResult(string UIDOfOpponent, bool Win, bool Draw, bool Nemesis, string DisplayName)
	{
		bool Corruption;
		int index = GetIndex(UIDOfOpponent, out Corruption);
		if (!Corruption)
		{
			BattleRecord battleRecord = ((index != -1) ? battlerecords[index] : new BattleRecord(UIDOfOpponent));
			battleRecord.DisplayName = DisplayName;
			if (Win && !Draw && !Nemesis)
			{
				battleRecord.Local_ViewedVictories++;
			}
			else if (!Win && !Draw && !Nemesis)
			{
				battleRecord.Local_ViewedLosses++;
			}
			else if (Draw && !Nemesis)
			{
				battleRecord.Local_ViewedDraws++;
			}
			if (index == -1)
			{
				battlerecords.Add(battleRecord);
			}
		}
	}

	public void AddLocalNemesisResult(string UIDOfOpponent, string DisplayName)
	{
		bool Corruption;
		int index = GetIndex(UIDOfOpponent, out Corruption);
		if (!Corruption)
		{
			BattleRecord battleRecord = ((index != -1) ? battlerecords[index] : new BattleRecord(UIDOfOpponent));
			battleRecord.TimesRemotePlayerNemesesisBlockedThisLocalPlayer++;
			battleRecord.DisplayName = DisplayName;
			if (index == -1)
			{
				battlerecords.Add(battleRecord);
			}
		}
	}

	public void AddLocalRelicEvent(string UIDOfOpponent, string DisplayName, bool DidShowMercy)
	{
		bool Corruption;
		int index = GetIndex(UIDOfOpponent, out Corruption);
		if (!Corruption)
		{
			BattleRecord battleRecord = ((index != -1) ? battlerecords[index] : new BattleRecord(UIDOfOpponent));
			if (DidShowMercy)
			{
				battleRecord.Local_RelicMercyAgainstRemote++;
			}
			else
			{
				battleRecord.Local_RelicSmashAgainstRemote++;
			}
			battleRecord.DisplayName = DisplayName;
			if (index == -1)
			{
				battlerecords.Add(battleRecord);
			}
		}
	}

	public void SetRemoteRaidResult(Message_PVPGameResult messageresult)
	{
		bool Corruption;
		int index = GetIndex(messageresult.UIDOfAttacker, out Corruption);
		if (!Corruption)
		{
			BattleRecord battleRecord = ((index != -1) ? battlerecords[index] : new BattleRecord(messageresult.UIDOfAttacker));
			if (messageresult.WasNemesisLoss)
			{
				battleRecord.TimesLocalPlayerBlockedThisNemesis++;
			}
			else if (messageresult.WasVictory)
			{
				battleRecord.RemoteBattlesThisPersonWonAgainstLocalPlayer++;
			}
			else
			{
				battleRecord.RemoteBattlesThisPersonLostgainstLocalPlayer++;
			}
			battleRecord.DisplayName = messageresult.DisplayNameOfAttacker;
			if (index == -1)
			{
				battlerecords.Add(battleRecord);
			}
		}
	}

	public void SetRemoteRelicSmashResult(Message_SimpleRelicSmash messagesmash)
	{
		bool Corruption;
		int index = GetIndex(messagesmash.UIDOfAttacker, out Corruption);
		if (!Corruption)
		{
			BattleRecord battleRecord = ((index != -1) ? battlerecords[index] : new BattleRecord(messagesmash.UIDOfAttacker));
			if (messagesmash.DidShowMercy)
			{
				battleRecord.Remote_RelicMercyAgainstLocal++;
			}
			else
			{
				battleRecord.Remote_RelicSmashAgainstLocal++;
			}
			battleRecord.DisplayName = messagesmash.DisplayNameOfAttacker;
			if (index == -1)
			{
				battlerecords.Add(battleRecord);
			}
		}
	}

	public void SavePlayerPVPInfo(Writer writer)
	{
		writer.WriteString("p", SelectedNemesisUID);
		writer.WriteString("p", SelectedNemesisDisplayName);
		writer.WriteBool("p", HasSelectedANemesis);
	}

	public void LoadPlayerPVPInfo(Reader reader, int VersionNumber_ForLoad)
	{
		reader.ReadString("p", ref SelectedNemesisUID);
		reader.ReadString("p", ref SelectedNemesisDisplayName);
		reader.ReadBool("p", ref HasSelectedANemesis);
	}

	public void LoadV9(Reader reader)
	{
		reader.ReadInt("p", ref TotalMaximumNemesisID);
		int _out = 0;
		reader.ReadInt("p", ref _out);
		SecondaryNemesisIDsExpiryTimes = new List<DateTime>();
		SecondaryNemesisIDs = new List<string>();
		for (int i = 0; i < _out; i++)
		{
			string _out2 = "";
			reader.ReadString("p", ref _out2);
			SecondaryNemesisIDs.Add(_out2);
			long _out3 = 0L;
			reader.ReadLong("p", ref _out3);
			DateTime item = new DateTime(_out3);
			SecondaryNemesisIDsExpiryTimes.Add(item);
		}
		reader.ReadInt("p", ref NemesisAvatarIndex);
	}

	public void SaveV9(Writer writer)
	{
		writer.WriteInt("p", TotalMaximumNemesisID);
		writer.WriteInt("p", SecondaryNemesisIDsExpiryTimes.Count);
		for (int i = 0; i < SecondaryNemesisIDsExpiryTimes.Count; i++)
		{
			writer.WriteString("p", SecondaryNemesisIDs[i]);
			writer.WriteLong("p", SecondaryNemesisIDsExpiryTimes[i].Ticks);
		}
		writer.WriteInt("p", NemesisAvatarIndex);
	}

	public void LoadV10(Reader reader)
	{
		reader.ReadBool("p", ref HasAlly);
		if (HasAlly)
		{
			reader.ReadString("p", ref AllyName);
			reader.ReadString("p", ref AllyUID);
			int _out = 0;
			reader.ReadInt("p", ref _out);
			AllyHeroesAndLevels = new List<Vector3Int>();
			for (int i = 0; i < _out; i++)
			{
				Vector3Int vector3Int = new Vector3Int();
				int _out2 = 0;
				reader.ReadInt("p", ref _out2);
				vector3Int.X = _out2;
				reader.ReadInt("p", ref _out2);
				vector3Int.Y = _out2;
				AllyHeroesAndLevels.Add(vector3Int);
			}
			reader.ReadInt("p", ref _out);
			AllyWeaponsAndLevels = new List<Vector3Int>();
			for (int j = 0; j < _out; j++)
			{
				Vector3Int vector3Int2 = new Vector3Int();
				int _out3 = 0;
				reader.ReadInt("p", ref _out3);
				vector3Int2.X = _out3;
				reader.ReadInt("p", ref _out3);
				vector3Int2.Y = _out3;
				AllyWeaponsAndLevels.Add(vector3Int2);
			}
			reader.ReadInt("p", ref AllyStandardVikings);
			reader.ReadInt("p", ref AllyBoatSeats);
			reader.ReadInt("p", ref _out);
			AllyBoatType = (BoatType)_out;
		}
	}

	public void LoadV12(Reader reader)
	{
		Ally_BasicUnitStats = new Vector3Int();
		if (HasAlly)
		{
			int _out = 0;
			reader.ReadInt("p", ref _out);
			Ally_BasicUnitStats.X = _out;
			reader.ReadInt("p", ref _out);
			Ally_BasicUnitStats.Y = _out;
			reader.ReadInt("p", ref _out);
			Ally_BasicUnitStats.Z = _out;
		}
	}

	public void SaveV10(Writer writer)
	{
		writer.WriteBool("p", HasAlly);
		if (HasAlly)
		{
			writer.WriteString("p", AllyName);
			writer.WriteString("p", AllyUID);
			writer.WriteInt("p", AllyHeroesAndLevels.Count);
			for (int i = 0; i < AllyHeroesAndLevels.Count; i++)
			{
				writer.WriteInt("p", AllyHeroesAndLevels[i].X);
				writer.WriteInt("p", AllyHeroesAndLevels[i].Y);
			}
			writer.WriteInt("p", AllyWeaponsAndLevels.Count);
			for (int j = 0; j < AllyWeaponsAndLevels.Count; j++)
			{
				writer.WriteInt("p", AllyWeaponsAndLevels[j].X);
				writer.WriteInt("p", AllyWeaponsAndLevels[j].Y);
			}
			writer.WriteInt("p", AllyStandardVikings);
			writer.WriteInt("p", AllyBoatSeats);
			writer.WriteInt("p", (int)AllyBoatType);
		}
	}

	public void SaveV12(Writer writer)
	{
		if (HasAlly)
		{
			writer.WriteInt("p", Ally_BasicUnitStats.X);
			writer.WriteInt("p", Ally_BasicUnitStats.Y);
			writer.WriteInt("p", Ally_BasicUnitStats.Z);
		}
	}

	public void SaveV14(Writer writer)
	{
		writer.WriteInt("q", BeachSkulls);
		writer.WriteInt("q", battlerecords.Count);
		for (int i = 0; i < battlerecords.Count; i++)
		{
			battlerecords[i].SaveBattleRecord(writer);
		}
	}

	public void LoadV14(Reader reader)
	{
		reader.ReadInt("q", ref BeachSkulls);
		int _out = 0;
		reader.ReadInt("q", ref _out);
		battlerecords = new List<BattleRecord>();
		for (int i = 0; i < _out; i++)
		{
			BattleRecord battleRecord = new BattleRecord();
			battleRecord.LoadBattleRecord(reader);
			battlerecords.Add(battleRecord);
		}
	}

	public void LoadV39(Reader reader)
	{
		PvpStam.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		PvpStamVsFriendsRemain.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public void SaveV39(Writer writer)
	{
		PvpStam.SaveObfiscator(writer);
		PvpStamVsFriendsRemain.SaveObfiscator(writer);
	}
}

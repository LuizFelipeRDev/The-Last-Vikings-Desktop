using SEngine;

namespace TinyNiceVikings;

internal class BattleRecord
{
	public string V_UIDOfOpponent;

	public string DisplayName;

	public int Local_ViewedVictories;

	public int Local_ViewedLosses;

	public int Local_ViewedDraws;

	public int TimesRemotePlayerNemesesisBlockedThisLocalPlayer;

	public int TimesLocalPlayerBlockedThisNemesis;

	public int RemoteBattlesThisPersonWonAgainstLocalPlayer;

	public int RemoteBattlesThisPersonLostgainstLocalPlayer;

	public int Remote_RelicMercyAgainstLocal;

	public int Remote_RelicSmashAgainstLocal;

	public int Local_RelicMercyAgainstRemote;

	public int Local_RelicSmashAgainstRemote;

	public BattleRecord()
	{
	}

	public BattleRecord(string _UID)
	{
		V_UIDOfOpponent = _UID;
	}

	public void SaveBattleRecord(Writer writer)
	{
		writer.WriteString("q", V_UIDOfOpponent);
		writer.WriteString("q", DisplayName);
		writer.WriteInt("q", Local_ViewedVictories);
		writer.WriteInt("q", Local_ViewedLosses);
		writer.WriteInt("q", Local_ViewedDraws);
		writer.WriteInt("q", TimesRemotePlayerNemesesisBlockedThisLocalPlayer);
		writer.WriteInt("q", TimesLocalPlayerBlockedThisNemesis);
		writer.WriteInt("q", RemoteBattlesThisPersonWonAgainstLocalPlayer);
		writer.WriteInt("q", RemoteBattlesThisPersonLostgainstLocalPlayer);
		writer.WriteInt("q", Remote_RelicMercyAgainstLocal);
		writer.WriteInt("q", Remote_RelicSmashAgainstLocal);
		writer.WriteInt("q", Local_RelicMercyAgainstRemote);
		writer.WriteInt("q", Local_RelicSmashAgainstRemote);
	}

	public void LoadBattleRecord(Reader reader)
	{
		reader.ReadString("q", ref V_UIDOfOpponent);
		reader.ReadString("q", ref DisplayName);
		reader.ReadInt("q", ref Local_ViewedVictories);
		reader.ReadInt("q", ref Local_ViewedLosses);
		reader.ReadInt("q", ref Local_ViewedDraws);
		reader.ReadInt("q", ref TimesRemotePlayerNemesesisBlockedThisLocalPlayer);
		reader.ReadInt("q", ref TimesLocalPlayerBlockedThisNemesis);
		reader.ReadInt("q", ref RemoteBattlesThisPersonWonAgainstLocalPlayer);
		reader.ReadInt("q", ref RemoteBattlesThisPersonLostgainstLocalPlayer);
		reader.ReadInt("q", ref Remote_RelicMercyAgainstLocal);
		reader.ReadInt("q", ref Remote_RelicSmashAgainstLocal);
		reader.ReadInt("q", ref Local_RelicMercyAgainstRemote);
		reader.ReadInt("q", ref Local_RelicSmashAgainstRemote);
	}
}

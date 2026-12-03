using System;
using System.Collections.Generic;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings;

internal class WorldBossEventPack
{
	public int EventID;

	public int LastRank;

	public bool RankIsLocked;

	private int LocalPlayersBestScoreForSingleRun;

	private int LocalPlayersCollectiveScore;

	public List<WorldBossFriendInfo> UIDsOfTeamMates;

	private bool HasClaimedReward;

	public int HighestWaveBeaten;

	private int Tokens;

	private int LocalPlayersUncommitedScore;

	private NumberObfiscatorV1 coop;

	public WorldBossEventPack(int _EventID, Party_Current party)
	{
		coop = new NumberObfiscatorV1(Game1.Rnd);
		HasClaimedReward = false;
		EventID = _EventID;
		UIDsOfTeamMates = new List<WorldBossFriendInfo>();
		for (int i = 0; i < party.partymembers.Count; i++)
		{
			WorldBossFriendInfo item = new WorldBossFriendInfo
			{
				Vikings_UID = party.partymembers[i].VikingUID
			};
			UIDsOfTeamMates.Add(item);
		}
		LastRank = -1;
	}

	public int GetTokens()
	{
		return -1 * (Tokens / 2);
	}

	public void AddTokens(int TKn)
	{
		if (TKn > 0)
		{
		}
		Tokens += TKn;
	}

	public int GetPlayerAtomicScore()
	{
		if (LocalPlayersUncommitedScore % 3 != 0)
		{
			LocalPlayersUncommitedScore = 0;
		}
		return LocalPlayersUncommitedScore * -1 / 3;
	}

	public int GetPlayerCollectiveScore()
	{
		if (LocalPlayersCollectiveScore % 2 == 1)
		{
			LocalPlayersCollectiveScore = 0;
		}
		return LocalPlayersCollectiveScore / 2;
	}

	public WorldBossEventPack()
	{
		coop = new NumberObfiscatorV1(Game1.Rnd);
	}

	public int GetPartySize_ExcludingSelf()
	{
		return UIDsOfTeamMates.Count;
	}

	public void SetCo_OpScore(int Score)
	{
		coop.SetNewValue(Score);
	}

	public int GetCoopScore(bool QuickGet)
	{
		int num = 0;
		if (QuickGet)
		{
			return coop.GetUnvallidatedValue();
		}
		bool VallidationSucceeded = false;
		return coop.GetvallidateValue(ref VallidationSucceeded);
	}

	public void SetScore(int ScoreJustEarned)
	{
		LocalPlayersUncommitedScore += ScoreJustEarned * -3;
		if (ScoreJustEarned > LocalPlayersBestScoreForSingleRun)
		{
			LocalPlayersBestScoreForSingleRun = ScoreJustEarned;
		}
		LocalPlayersCollectiveScore += ScoreJustEarned * 2;
	}

	public bool GetCliam(bool SetClaim = false)
	{
		if (SetClaim && !HasClaimedReward)
		{
			HasClaimedReward = true;
		}
		return HasClaimedReward;
	}

	public void SaveWorldBossEventPack(Writer writer)
	{
		writer.WriteString("w", EventID.ToString() ?? "");
		writer.WriteInt("w", LocalPlayersBestScoreForSingleRun);
		writer.WriteInt("w", LocalPlayersCollectiveScore);
		writer.WriteInt("w", UIDsOfTeamMates.Count);
		UIDsOfTeamMates = new List<WorldBossFriendInfo>();
		for (int i = 0; i < UIDsOfTeamMates.Count; i++)
		{
			UIDsOfTeamMates[i].SaveWorldBossFriendInfo(writer);
		}
	}

	public void LoadWorldBossEventPack(Reader reader)
	{
		string _out = "";
		reader.ReadString("w", ref _out);
		EventID = Convert.ToInt32(_out);
		reader.ReadInt("w", ref LocalPlayersBestScoreForSingleRun);
		reader.ReadInt("w", ref LocalPlayersCollectiveScore);
		int _out2 = 0;
		reader.ReadInt("w", ref _out2);
		UIDsOfTeamMates = new List<WorldBossFriendInfo>();
		for (int i = 0; i < _out2; i++)
		{
			WorldBossFriendInfo worldBossFriendInfo = new WorldBossFriendInfo();
			worldBossFriendInfo.LoadWorldBossFriendInfo(reader);
			UIDsOfTeamMates.Add(worldBossFriendInfo);
		}
	}

	public void SaveV36(Writer writer)
	{
		writer.WriteBool("w", HasClaimedReward);
		writer.WriteInt("w", HighestWaveBeaten);
	}

	public void LoadV36(Reader reader)
	{
		reader.ReadBool("w", ref HasClaimedReward);
		reader.ReadInt("w", ref HighestWaveBeaten);
	}

	public void SaveV38(Writer writer)
	{
		writer.WriteInt("w", LastRank);
		writer.WriteBool("w", RankIsLocked);
		writer.WriteInt("w", Tokens);
	}

	public void LoadV38(Reader reader, int VersionNumberForLoad)
	{
		reader.ReadInt("w", ref LastRank);
		reader.ReadBool("w", ref RankIsLocked);
		reader.ReadInt("w", ref Tokens);
	}

	public void SaveV41(Writer writer)
	{
		writer.WriteInt("w", LocalPlayersUncommitedScore);
	}

	public void LoadV41(Reader reader)
	{
		reader.ReadInt("w", ref LocalPlayersUncommitedScore);
	}

	public void SaveV42(Writer writer)
	{
		coop.SaveObfiscator(writer);
	}

	public void LoadV42(Reader reader)
	{
		coop = new NumberObfiscatorV1(Game1.Rnd);
		coop.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public void SaveV44(Writer writer)
	{
	}

	public void LoadV44(Reader reader)
	{
	}
}

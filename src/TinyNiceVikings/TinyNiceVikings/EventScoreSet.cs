using System;
using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings;

internal class EventScoreSet
{
	public int EventID;

	private int AtmicScoreStillToCommit;

	public string cs;

	public bool IC;

	public bool HasCommited = false;

	private List<EventScorePair> scorepairs_JustOneForTotalScore;

	private DateTime TimeEventCreated;

	public EventScoreSet(int _EventID)
	{
		EventID = _EventID;
		scorepairs_JustOneForTotalScore = new List<EventScorePair>();
		bool WasServerTime = false;
		TimeEventCreated = Game1.timemanager.GetDateTimeNow(out WasServerTime);
	}

	public EventScoreSet()
	{
		scorepairs_JustOneForTotalScore = new List<EventScorePair>();
	}

	public void RetireScore(Player player)
	{
		if (AtmicScoreStillToCommit != 0 && scorepairs_JustOneForTotalScore.Count > 0)
		{
			int score = scorepairs_JustOneForTotalScore[0].GetScore(player, out var _);
			score -= GetEvScoreToSendScore(player);
			string cS = player.leaderboardevents.GetCS(score);
			scorepairs_JustOneForTotalScore[0].SetNewScore(score, cS);
		}
		HardSetAtomicScoreForSubmission(0, player);
	}

	public void CommitScoreAfterServerCallBack(int RemoteScore, Player player)
	{
		int evScoreToSendScore = GetEvScoreToSendScore(player);
		evScoreToSendScore = ((evScoreToSendScore >= RemoteScore) ? (evScoreToSendScore - RemoteScore) : 0);
		if (evScoreToSendScore == 0)
		{
			HasCommited = true;
		}
		if (evScoreToSendScore < 0)
		{
			evScoreToSendScore = 0;
		}
		HardSetAtomicScoreForSubmission(evScoreToSendScore, player);
	}

	private void HardSetAtomicScoreForSubmission(int EntireRemainingAtomicScore, Player player)
	{
		cs = player.leaderboardevents.GetCS(AtmicScoreStillToCommit);
		AtmicScoreStillToCommit = EntireRemainingAtomicScore * 3 * -1;
	}

	private void SetAtomicScoreForSubmission(int LastAtomicScoreToBeAdded, Player player)
	{
		int evScoreToSendScore = GetEvScoreToSendScore(player);
		LastAtomicScoreToBeAdded += evScoreToSendScore;
		AtmicScoreStillToCommit = LastAtomicScoreToBeAdded;
		HardSetAtomicScoreForSubmission(AtmicScoreStillToCommit, player);
	}

	public int GetFullScore(Player player)
	{
		int result = 0;
		if (scorepairs_JustOneForTotalScore.Count > 0)
		{
			result = scorepairs_JustOneForTotalScore[0].GetScore(player, out var _);
		}
		return result;
	}

	public int GetEvScoreToSendScore(Player player)
	{
		int num = AtmicScoreStillToCommit * -1 / 3;
		if (num != 0 && cs != player.leaderboardevents.GetCS(num))
		{
			AtmicScoreStillToCommit = 0;
			cs = player.leaderboardevents.GetCS(AtmicScoreStillToCommit);
			IC = true;
		}
		if (AtmicScoreStillToCommit % 3 == 0)
		{
			return AtmicScoreStillToCommit * -1 / 3;
		}
		IC = true;
		AtmicScoreStillToCommit = 0;
		return 0;
	}

	public int GetTotalScoreForEventSecretFunction(Player player)
	{
		int result = 0;
		if (scorepairs_JustOneForTotalScore.Count > 0)
		{
			result = scorepairs_JustOneForTotalScore[0].GetScore(player, out var _);
		}
		return result;
	}

	public void AddNewScore_CanBeFromZero(int _Score, string cx, bool _ch, Player player)
	{
		if (_ch)
		{
			IC = true;
		}
		SetAtomicScoreForSubmission(_Score, player);
		int evScoreToSendScore = GetEvScoreToSendScore(player);
		evScoreToSendScore += _Score;
		HasCommited = false;
		if (scorepairs_JustOneForTotalScore.Count == 0)
		{
			EventScorePair item = new EventScorePair(_Score, cx);
			scorepairs_JustOneForTotalScore.Add(item);
			return;
		}
		string text = " ";
		_Score += scorepairs_JustOneForTotalScore[0].GetScore(player, out var _);
		cx = player.leaderboardevents.GetCS(_Score);
		scorepairs_JustOneForTotalScore[0].SetNewScore(_Score, cx);
	}

	public void SaveEventScoreSet(Writer writer)
	{
		writer.WriteInt("c", AtmicScoreStillToCommit);
		writer.WriteString("c", cs);
		writer.WriteBool("c", IC);
		writer.WriteInt("c", EventID);
		writer.WriteLong("c", TimeEventCreated.Ticks);
		writer.WriteInt("c", scorepairs_JustOneForTotalScore.Count);
		for (int i = 0; i < scorepairs_JustOneForTotalScore.Count; i++)
		{
			scorepairs_JustOneForTotalScore[i].SaveEventScorePair(writer);
		}
	}

	public void LoadThisEventScoreSet(Reader reader)
	{
		reader.ReadInt("c", ref AtmicScoreStillToCommit);
		reader.ReadString("c", ref cs);
		reader.ReadBool("c", ref IC);
		reader.ReadInt("c", ref EventID);
		long _out = 0L;
		reader.ReadLong("c", ref _out);
		TimeEventCreated = new DateTime(_out);
		int _out2 = 0;
		reader.ReadInt("c", ref _out2);
		scorepairs_JustOneForTotalScore = new List<EventScorePair>();
		for (int i = 0; i < _out2; i++)
		{
			EventScorePair eventScorePair = new EventScorePair();
			eventScorePair.LoadEventScorePair(reader);
			scorepairs_JustOneForTotalScore.Add(eventScorePair);
		}
	}
}

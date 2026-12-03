using SEngine;

namespace TinyNiceVikings;

internal class EventScorePair
{
	private int Score;

	private string CS;

	public EventScorePair(int _Score, string _CS)
	{
		Score = _Score;
		CS = _CS;
	}

	public EventScorePair()
	{
	}

	public int GetScore(Player player, out bool Vallidated)
	{
		if (player.leaderboardevents.GetCS(Score) == CS)
		{
			Vallidated = true;
			return Score;
		}
		Vallidated = false;
		return 0;
	}

	public void SetNewScore(int _Score, string _CS)
	{
		Score = _Score;
		CS = _CS;
	}

	public void LoadEventScorePair(Reader reader)
	{
		reader.ReadInt("c", ref Score);
		reader.ReadString("c", ref CS);
	}

	public void SaveEventScorePair(Writer writer)
	{
		writer.WriteInt("c", Score);
		writer.WriteString("c", CS);
	}
}

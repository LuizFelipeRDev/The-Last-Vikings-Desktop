using SEngine;

namespace TinyNiceVikings;

internal class WorldBossFriendInfo
{
	public string Vikings_UID;

	public int BestScore;

	public int TotalScore;

	public void SaveWorldBossFriendInfo(Writer writer)
	{
		writer.WriteString("w", Vikings_UID);
		writer.WriteInt("w", BestScore);
		writer.WriteInt("w", TotalScore);
	}

	public void LoadWorldBossFriendInfo(Reader reader)
	{
		reader.ReadString("w", ref Vikings_UID);
		reader.ReadInt("w", ref BestScore);
		reader.ReadInt("w", ref TotalScore);
	}
}

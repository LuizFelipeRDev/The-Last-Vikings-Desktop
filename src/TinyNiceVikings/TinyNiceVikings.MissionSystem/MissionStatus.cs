using SEngine;

namespace TinyNiceVikings.MissionSystem;

internal class MissionStatus
{
	public MISSIONTYPE missiontype;

	public int TargetValue;

	public int LocationOrEnemyIndex;

	public void SetUpNewMission(MISSIONTYPE _missiontype, int _TargetValue, int _LocationOrEnemyIndex)
	{
		missiontype = _missiontype;
		TargetValue = _TargetValue;
		LocationOrEnemyIndex = _LocationOrEnemyIndex;
	}

	public void SaveMissionStatus(Writer writer)
	{
		writer.WriteInt("", (int)missiontype);
		writer.WriteInt("", TargetValue);
		writer.WriteInt("", LocationOrEnemyIndex);
	}

	public void LoadMissionStatus(Reader reader)
	{
		reader.ReadInt("", ref TargetValue);
		missiontype = (MISSIONTYPE)TargetValue;
		reader.ReadInt("", ref TargetValue);
		reader.ReadInt("", ref LocationOrEnemyIndex);
	}
}

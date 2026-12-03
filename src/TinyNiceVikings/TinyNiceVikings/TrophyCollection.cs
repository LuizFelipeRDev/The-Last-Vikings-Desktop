using SEngine;

namespace TinyNiceVikings;

internal class TrophyCollection
{
	public uint[] NumberOfTimeseEachStageRaided;

	public int FurthestPortReached;

	public RelicStatus[] relicstatuses;

	internal static bool NewRelicWasTakenThisRound;

	public TrophyCollection(int Wave)
	{
		NewRelicWasTakenThisRound = false;
		NumberOfTimeseEachStageRaided = new uint[25];
		FurthestPortReached = 0;
		relicstatuses = new RelicStatus[25];
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i] = new RelicStatus(i, Wave);
		}
	}

	public void PlayerTookRelicFromCompletingTown(int Index, ref int ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy)
	{
		if (relicstatuses[Index].Thisrelicstatus != RELICSTATUS.HELDBYPLAYER)
		{
			if (relicstatuses[Index].Thisrelicstatus == RELICSTATUS.NOTHELD)
			{
				ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy = 0;
			}
			relicstatuses[Index].Thisrelicstatus = RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN;
			NewRelicWasTakenThisRound = true;
			if (Index > FurthestPortReached)
			{
				FurthestPortReached = Index;
			}
		}
	}

	public int GetNumberOfMedalsForThisCollection(int StartingPoint, int EndingPoint)
	{
		int num = 0;
		for (int i = StartingPoint; i < EndingPoint; i++)
		{
			if (i < relicstatuses.Length && relicstatuses[i].Thisrelicstatus == RELICSTATUS.HELDBYPLAYER)
			{
				num++;
			}
		}
		return num;
	}

	public void SaveTrophyCollection(Writer writer)
	{
		writer.WriteInt("d", relicstatuses.Length);
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i].SaveThisRelic(writer);
		}
		writer.WriteInt("d", FurthestPortReached);
	}

	public void LoadTrophyCollection(Reader reader, int VersionNumberFromSave, int Wave)
	{
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i] = new RelicStatus(i, Wave);
		}
		FurthestPortReached = 0;
		int _out = 0;
		reader.ReadInt("d", ref _out);
		for (int j = 0; j < _out; j++)
		{
			relicstatuses[j].LoadThisRelic(reader, VersionNumberFromSave, Wave, j);
			if (relicstatuses[j].Thisrelicstatus == RELICSTATUS.RELIC_JUST_TAKEN_IN_LAST_RAID_HOLDINGTOSHOWINREWARDSSCREEN)
			{
				relicstatuses[j].Thisrelicstatus = RELICSTATUS.HELDBYPLAYER;
			}
			if (relicstatuses[j].Thisrelicstatus == RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP_WAITINGTOSHOW)
			{
				relicstatuses[j].Thisrelicstatus = RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP;
			}
			if (relicstatuses[j].Thisrelicstatus != RELICSTATUS.NOTHELD)
			{
				FurthestPortReached = j;
			}
		}
		int _out2 = 0;
		reader.ReadInt("d", ref _out2);
	}

	public void LoadV18(Reader reader, int Wave)
	{
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i].LoadRelicV18(reader, i, Wave);
		}
	}

	public void SaveV18(Writer writer, int Wave)
	{
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i].SaveRelicV18(writer, Wave, i);
		}
	}

	public void LoadV21(Reader reader)
	{
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i].LoadRelicV21(reader);
		}
	}

	public void SaveV21(Writer writer)
	{
		for (int i = 0; i < relicstatuses.Length; i++)
		{
			relicstatuses[i].SaveRelicV21(writer);
		}
	}
}

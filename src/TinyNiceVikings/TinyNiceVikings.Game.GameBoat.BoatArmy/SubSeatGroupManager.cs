using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal class SubSeatGroupManager
{
	private int CurrentIndx;

	private List<int> TakenSubSetIndexes;

	private int TotalGuysInBoat_AtStart;

	private bool IsOnLastHero;

	private LerpHandler_Float lerper;

	private int SquadIndex;

	internal static void ResetOnBattleSTart()
	{
		SubSeatGroupManager_StaticContainer.XOffsetForSuads = 0f;
	}

	public SubSeatGroupManager(int TotalGuysOnBoatAtStart)
	{
		TotalGuysInBoat_AtStart = TotalGuysOnBoatAtStart;
		CurrentIndx = 1;
		IsOnLastHero = true;
		lerper = new LerpHandler_Float();
		SquadIndex = 0;
	}

	private void SetUpNewArray(List<int> liveVikingsIndices)
	{
		TakenSubSetIndexes = new List<int>();
		if (liveVikingsIndices.Count > 1)
		{
			for (int i = 1; i < SubSeatGroupManager_StaticContainer.SquadSize + 1; i++)
			{
				if (i < liveVikingsIndices.Count)
				{
					TakenSubSetIndexes.Add(liveVikingsIndices[i]);
				}
			}
		}
		if (TakenSubSetIndexes.Count == 0)
		{
			IsOnLastHero = true;
			TakenSubSetIndexes.Add(0);
			SquadIndex = 0;
		}
		lerper.SetLerp(SetStartingSize: false, 0f, -100 * SquadIndex * SubSeatGroupManager_StaticContainer.SquadSize, 2f);
	}

	public void KillViking(int VikingIDKilled)
	{
		bool flag = false;
		for (int num = TakenSubSetIndexes.Count - 1; num > -1; num--)
		{
			if (TakenSubSetIndexes[num] == VikingIDKilled)
			{
				flag = true;
				TakenSubSetIndexes.RemoveAt(num);
			}
		}
		if (flag && TakenSubSetIndexes.Count == 0)
		{
			SquadIndex++;
		}
	}

	public int GetRandomGuyIndex(List<int> liveVikingsIndices)
	{
		if (TakenSubSetIndexes == null)
		{
			SetUpNewArray(liveVikingsIndices);
		}
		if (TakenSubSetIndexes.Count == 0)
		{
			SetUpNewArray(liveVikingsIndices);
		}
		return TakenSubSetIndexes[Game1.Rnd.Next(0, TakenSubSetIndexes.Count)];
	}

	public void UpdateSubSeatGroupManager_StaticContainer(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		SubSeatGroupManager_StaticContainer.XOffsetForSuads = lerper.Value;
	}
}

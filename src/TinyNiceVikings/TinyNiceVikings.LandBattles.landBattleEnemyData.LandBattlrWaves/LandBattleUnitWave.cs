using System.Collections.Generic;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

internal class LandBattleUnitWave
{
	public List<LandBattleEnemySquadSet> Squads;

	public LandBattleUnitWave()
	{
		Squads = new List<LandBattleEnemySquadSet>();
	}

	public void AddSquad(LandBattleEnemySquadSet squad)
	{
		Squads.Add(squad);
	}
}

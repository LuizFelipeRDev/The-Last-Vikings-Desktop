using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.LandBattlrWaves;

internal class LandBattleWaveData
{
	internal static LandBattleUnitWave GetWave(TownName town, int Level, int WaveOfTwentyFive)
	{
		LandBattleUnitWave landBattleUnitWave = new LandBattleUnitWave();
		LandBattleLocationManager.TotalSubLevelsInThisStage = 3;
		switch (town)
		{
		case TownName.England1:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 2, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 3, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 4, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FirstTownVillageBoss, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
				break;
			}
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 8, 8);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 10, 10);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FirstTownVillageBoss, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England2:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 2, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1BOSS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SecondTownForestBoss, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
				break;
			}
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 7, 7);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 9, 9);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers, 8, 8);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS1BOSS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SecondTownForestBoss, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England3:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WheatTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.COWWHISPERER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CowWhisperer, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MADBULL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 4, 4);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 9, 9);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WheatTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WheatTreeMonster, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.COWWHISPERER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 6, 6);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CowWhisperer, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England4:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MADBULL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ODYSSEUS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Odysseus, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MADBULL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MADBULL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBull, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TROJANHORSE);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers3, 6, 6);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ODYSSEUS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 3, 4);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Odysseus, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England5:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.REDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.RedCastleKnights, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.REDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.RedCastleKnights, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.REDSIEGETOWERCOMMANDER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GiantRedCastleSiegeTower, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.RedSiegeTowerCommander, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England6:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.VALKYRIETRIBE);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ValkyrieTribe, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ValkyrieTribe, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.VALKYRIETRIBE);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ValkyrieTribe, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.VALKYRIETRIBE);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ValkyrieTribe, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.VALKYRIETRIBELEADER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StoneMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ValkyrieLeader, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England7:
			if (WaveWrapManager.CurrentWave == 4)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 4, 4);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 5, 5);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 6, 6);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 7, 7);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 6, 6);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FireTrojanHorse, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 8, 8);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLAMINGMONKEYS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FireTrojanHorse, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlamingMonkeys, 9, 9);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PoopMonkeys, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.PLANTATIONOWNER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.PlantationOwner, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBullWithArmor, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TROJANHORSE);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MadBullWithArmor, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 2, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicTrojanHorse, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CAPTAINTOAD);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FireTrojanHorse, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CaptainToad, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England8:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.DESERTIMP);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertImp, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SANDWORM);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SANDWORM);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AngryDesertImp, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ANGRYDESERTIMP);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertImp, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AngryDesertImp, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ANGRYDESERTIMP);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AngryDesertImp, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BEN);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AngryDesertImp, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Ben, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.DESERTDWELLERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SANDWORM);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SANDWORM);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertCastleGuards, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.EGYPTIANSOLDIERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertCastleGuards, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.EGYPTIANSOLDIERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertCastleGuards, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.HORUS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertCastleGuards, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.HorusWithHorses, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England9:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.DESERTDWELLERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.DESERTDWELLERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ANTHILLVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AntHillVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ANTHILLVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AntHillVillagers, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SANDWORM);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SandWorm, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ANTHILLBOSS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DesertDwellers, 1, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AntHillVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AntHillBoss, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England10:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 6, 6);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STONEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StoneMonster, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 8, 8);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SASQUASH);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Sasquash, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England11:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGBOSS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostBoss, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers2, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers2, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TREEMONSTER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers2, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers2, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TRIBALDWELLERS2BOSS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestDwellers2, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ForestTribalLeader, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England12:
			if (WaveWrapManager.CurrentWave == 1)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TINYDICEADVENTURER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TinyDiceAdventurer, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
				break;
			}
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BasicCanon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights03, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England13:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryCannon, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLUECASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GiantBlueCastleSiegeTower, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueCastleKnights, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England14:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLOWERVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLOWERVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StoneMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLOWERVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLOWERVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StoneMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.FLOWERVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.QUEENBEE);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GiantQueenBee, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England15:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WheatTreeMonster, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 6, 6);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TOWNVILLIAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Troll, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 4, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WheatTreeMonster, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Troll, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights01, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SimpleTownVillagers2, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights01, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights01, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GIANTCANNONMONSMEG);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GiantCannonMonsmeg, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights01, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England16:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SKYVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SkyVillagers, 5, 6);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STONEMONSTER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StoneMonster, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SKYVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SkyVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabySkyDragon, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BABYSKYDRAGON);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabySkyDragon, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SkyVillagers, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BABYSKYDRAGON);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SkyVillagers, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabySkyDragon, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SKYDRAGON);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlueSkyDragon, 1, 1, _IsBoss_cantalk: true);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabySkyDragon, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England17:
			if (WaveWrapManager.CurrentWave == 2)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GHOSTVIKINGS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GhostVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NATANDHRIMFAXI);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NatAndHrimFaxi, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SHRINEVILLAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ShrineVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SHRINEVILLAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ShrineVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SHRINEVILLAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ShrineVillagers, 4, 4);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SHRINEVILLAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ShrineVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SHRINEVILLAGERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DarkTreeMonster, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.ShrineVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WHITEDRAGON);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WhiteDragon, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England18:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 8, 8);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TreeMonster, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GrassSiegeMachine, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GrassSiegeMachine, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.GOLDENCASTLECOMMANDER);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleKnights, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GoldenCastleCommander, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England19:
			if (WaveWrapManager.CurrentWave == 3)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MOOSECULT);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SnowVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WINTERTROLL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MOOSECULT);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SnowVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WINTERTROLL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SnowVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MOOSECULT);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SnowVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MOOSEBOSS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MooseBoss, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			else
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ESKIMOTRIBE);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.EskimoVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WINTERTROLL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ESKIMOTRIBE);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.EskimoVillagers, 5, 5);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WINTERTROLL);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.EskimoVillagers, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.ESKIMOTRIBE);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WinterTroll, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.EskimoVillagers, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.YETI);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Yeti, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
			}
			break;
		case TownName.England20:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryDragonCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryDragonCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.CASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryDragonCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.DWARFKNIGHTBOSS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.CastleKnights02, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.DwarfKnightBoss, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England21:
			if (WaveWrapManager.CurrentWave == 0)
			{
				switch (Level)
				{
				case 0:
				{
					landBattleUnitWave = new LandBattleUnitWave();
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STRANGETINYMONSTERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Triclops, 2, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Buzzo, 3, 3);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STRANGETINYMONSTERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Triclops, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Buzzo, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Cacodemon, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				case 1:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STRANGETINYMONSTERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Triclops, 3, 3);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Cacodemon, 2, 2);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STRANGETINYMONSTERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.OtakuHunter, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Triclops, 2, 2);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Cacodemon, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				default:
				{
					LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.STRANGETINYMONSTERS);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Triclops, 4, 4);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Destruktor, 1, 1);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.MONSTERBREEDER);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BocBoc, 1, 1);
					landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.MonsterBreeder, 1, 1, _IsBoss_cantalk: true);
					landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
					break;
				}
				}
				break;
			}
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 2, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlowerVillagers, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.StationaryDragonCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.AdvancedCannon, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 4, 4);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SILVERGOLDCASTLEKNIGHTS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SilverGoldCastleKnights, 1, 1, _IsBoss_cantalk: true);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDogWithArmor, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England22:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TEEPEEBARBARIANS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TeepeeVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WARDOGS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TeepeeVillagers, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TEEPEEBARBARIANS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TeepeeVillagers, 4, 4);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TEEPEEBARBARIANS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Troll, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TeepeeVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TROLLS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Troll, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.TROLLS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Troll, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDog, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.TeepeeVillagers, 1, 1, _IsBoss_cantalk: true);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WarDogWithArmor, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England23:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers, 3, 3);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Sasquash, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.SASQUASH);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Sasquash, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.GrassSiegeMachine, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICSHAMANBOSS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SummonedSpiritHugin, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.SummonedSpiritMunin, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicTownHero, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England24:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLACKHORNVIKINGS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLACKHORNVIKINGS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabyHoggly, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLACKHORNVIKINGS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BABYHOGGLY);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 2, 2);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabyHoggly, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLACKHORNVIKINGS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabyHoggly, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.BLACKHORNVIKINGSBOSS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornVillagers, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BlackHornLeaderWithHoggly, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		case TownName.England25:
			switch (Level)
			{
			case 0:
			{
				landBattleUnitWave = new LandBattleUnitWave();
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers2, 5, 5);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.WHITEDRAGON);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.WhiteDragon, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			case 1:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers2, 3, 3);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabyHoggly, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.YETI);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.Yeti, 1, 1);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			default:
			{
				LandBattleEnemySquadSet landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.NEOLITHICVILLAGERS);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicVillagers2, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.BabyHoggly, 2, 2);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				landBattleEnemySquadSet = new LandBattleEnemySquadSet(SQUADHEADINGTYPE.HYROKKIN);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.FlyingWolf, 1, 1);
				landBattleEnemySquadSet.AddUnitPair(LandBattleEnemyUnit.NeolithicTownHero2, 1, 1, _IsBoss_cantalk: true);
				landBattleUnitWave.AddSquad(landBattleEnemySquadSet);
				break;
			}
			}
			break;
		}
		if (landBattleUnitWave.Squads.Count == 0)
		{
		}
		return landBattleUnitWave;
	}
}

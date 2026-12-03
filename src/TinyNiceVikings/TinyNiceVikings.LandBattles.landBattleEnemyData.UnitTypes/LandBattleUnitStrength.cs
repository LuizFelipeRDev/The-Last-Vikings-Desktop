using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

internal class LandBattleUnitStrength
{
	internal static GenericAttackUnit GetLandBattleUnitSTrength(LandBattleEnemyUnit unittoget, int NumberOfUnits)
	{
		GenericAttackUnit gn = new GenericAttackUnit();
		switch (unittoget)
		{
		case LandBattleEnemyUnit.SimpleTownVillagers:
			SetUnit(0.1f, 0.1f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.TestVillagers_ZeroHealth:
			SetUnit(0f, 0f, 0f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.FirstTownVillageBoss:
			SetUnit(0.1f, 0.1f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SimpleTownVillagers3:
			SetUnit(0.2f, 0.1f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ForestDwellers:
			SetUnit(0.1f, 0.2f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SimpleTownVillagers2:
			SetUnit(0.1f, 0.2f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SecondTownForestBoss:
			SetUnit(0.1f, 0.6f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.CaptainToad:
			SetUnit(0.2f, 0.4f, 1.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BlueCastleKnights:
			SetUnit(0.2f, 0.2f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.CowWhisperer:
			SetUnit(0.2f, 0.3f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.DesertDwellers:
			SetUnit(0.2f, 0.3f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.RedCastleKnights:
			SetUnit(0.3f, 0.2f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.AntHillVillagers:
			SetUnit(0.3f, 0.3f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GoldenCastleKnights:
			SetUnit(0.1f, 0.1f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ValkyrieTribe:
			SetUnit(0.1f, 0.4f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.FlowerVillagers:
			SetUnit(0.2f, 0.5f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.NeolithicVillagers:
			SetUnit(0.3f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.NeolithicVillagers2:
			SetUnit(0.4f, 0.4f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.CastleKnights01:
			SetUnit(0.3f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.DesertCastleGuards:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.MadBull:
			SetUnit(0.2f, 0.2f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.CastleKnights03:
			SetUnit(0.4f, 0.4f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ForestDwellers2:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.EskimoVillagers:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SkyVillagers:
			SetUnit(0.7f, 0.1f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.TeepeeVillagers:
			SetUnit(0.5f, 0.1f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ShrineVillagers:
			SetUnit(0.3f, 0.5f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.CastleKnights02:
			SetUnit(0.5f, 0.4f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SilverGoldCastleKnights:
			SetUnit(0.1f, 0.6f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BlackHornVillagers:
			SetUnit(0.5f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ValkyrieLeader:
			SetUnit(0.2f, 0.8f, 0.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Odysseus:
			SetUnit(0.5f, 0.3f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.RedSiegeTowerCommander:
			SetUnit(0.6f, 0.4f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.TreeMonster:
			SetUnit(0.6f, 0.3f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.WheatTreeMonster:
			SetUnit(0.5f, 0.4f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BasicTrojanHorse:
			SetUnit(0.5f, 0.7f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BabySkyDragon:
			SetUnit(1f, 0.2f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.MadBullWithArmor:
			SetUnit(0.9f, 0.6f, 0.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BasicCanon:
			SetUnit(1f, 0f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.DarkTreeMonster:
			SetUnit(1.2f, 0.4f, 1.6f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Troll:
			SetUnit(0.9f, 1.1f, 1.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.HorusWithHorses:
			SetUnit(1.5f, 0.7f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.WarDog:
			SetUnit(1.4f, 0.4f, 1.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.WinterTroll:
			SetUnit(2.5f, 0.5f, 1.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GiantRedCastleSiegeTower:
			SetUnit(1f, 2.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SandWorm:
			SetUnit(1.3f, 0.8f, 1.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BabyHoggly:
			SetUnit(2f, 1f, 2.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.AdvancedCannon:
			SetUnit(0.8f, 2f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.StationaryCannon:
			SetUnit(1.6f, 1f, 1.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.StationaryDragonCannon:
			SetUnit(3f, 1f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GrassSiegeMachine:
			SetUnit(4f, 0.2f, 2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.StoneMonster:
			SetUnit(2.5f, 0.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.WarDogWithArmor:
			SetUnit(1.8f, 1.8f, 1.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GiantBlueCastleSiegeTower:
			SetUnit(1f, 3f, 1.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.ForestTribalLeader:
			SetUnit(2.2f, 1f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.NeolithicTownHero:
			SetUnit(0.8f, 1f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BlueSkyDragon:
			SetUnit(5f, 0.1f, 0.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BlackHornLeaderWithHoggly:
			SetUnit(2.5f, 3.5f, 2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Sasquash:
			SetUnit(3f, 2.5f, 3.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.FireTrojanHorse:
			SetUnit(4.5f, 1f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GiantCannonMonsmeg:
			SetUnit(6f, 0.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GiantQueenBee:
			SetUnit(5f, 1f, 5.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.WhiteDragon:
			SetUnit(3.5f, 4f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Yeti:
			SetUnit(5.5f, 2f, 5.7f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.FlyingWolf:
			SetUnit(5f, 2f, 2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.NeolithicTownHero2:
			SetUnit(1f, 0.2f, 0.2f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SummonedSpiritHugin:
			SetUnit(1.3f, 1.8f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SummonedSpiritMunin:
			SetUnit(1.8f, 1.3f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GoldenCastleCommander:
			SetUnit(1f, 0.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.DwarfKnightBoss:
			SetUnit(5f, 0.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.AntHillBoss:
			SetUnit(1f, 1.5f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GhostVillagers:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.DesertImp:
			SetUnit(0.2f, 0.3f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.AngryDesertImp:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Ben:
			SetUnit(0.5f, 0.7f, 2.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.GhostBoss:
			SetUnit(2f, 2f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			SetUnit(6.5f, 1.2f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.SnowVillagers:
			SetUnit(0.4f, 0.5f, 0.3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.MooseBoss:
			SetUnit(5.5f, 2f, 5.7f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Buzzo:
			SetUnit(0.2f, 0.5f, 0.1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Triclops:
			SetUnit(0.1f, 0.6f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.OtakuHunter:
			SetUnit(2f, 1f, 2.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Destruktor:
			SetUnit(2f, 0.8f, 1f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.Cacodemon:
			SetUnit(1.5f, 1f, 0.8f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.BocBoc:
			SetUnit(4.5f, 1f, 5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.MonsterBreeder:
			SetUnit(3f, 0.5f, 3f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.TinyDiceAdventurer:
			SetUnit(4f, 1.6f, 2.5f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.FlamingMonkeys:
			SetUnit(0.1f, 0.2f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.PoopMonkeys:
			SetUnit(0.2f, 0.2f, 0.4f, ref gn, NumberOfUnits);
			break;
		case LandBattleEnemyUnit.PlantationOwner:
			SetUnit(0.4f, 3f, 0.1f, ref gn, NumberOfUnits);
			break;
		}
		if (WaveWrapManager.CurrentWave != 0 || RouteSelectionManager.currentlyselectedRoute >= Route.WorldBoss)
		{
			float num = 1.3f;
			gn.AttackDmg *= num;
			gn.Evade *= num;
			gn.Critical *= num;
		}
		return gn;
	}

	private static void SetUnit(float Damage, float Crit, float Evade, ref GenericAttackUnit gn, int CountOfThisUnitType)
	{
		gn.AttackDmg = Damage * (float)CountOfThisUnitType * WaveWrapManager.HealthMultiplierForLandBattles * 10f;
		gn.Critical = Crit * (float)CountOfThisUnitType * WaveWrapManager.HealthMultiplierForLandBattles * 10f;
		gn.Evade = Evade * (float)CountOfThisUnitType * WaveWrapManager.HealthMultiplierForLandBattles * 10f;
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.LandBattles.landBattleEnemyData.UnitTypes;

internal class LandBattleEnemyUnitGFX
{
	internal static float enemyscale = SceneData.PixelScale;

	internal static Character GetLandBattleEnemy(LandBattleEnemyUnit landbattleenemytype)
	{
		Rectangle rectangle = new Rectangle(0, 0, 0, 0);
		Character character = null;
		rectangle = new Rectangle(0, 0, 0, 0);
		int Frames = 0;
		float FrameRate = 0f;
		float WalkSpeed = 0f;
		enemyscale = SceneData.PixelScale;
		Rectangle[] rectarray = new Rectangle[0];
		Texture2D DrawTexture;
		bool WasFound;
		Rectangle enemyGFXData = GetEnemyGFXData(landbattleenemytype, ref rectangle, ref Frames, ref FrameRate, out DrawTexture, out WasFound, ref WalkSpeed, ref rectarray);
		if (WasFound)
		{
			character = new Character(enemyGFXData, Game1.Rnd, enemyscale, WalkSpeed, 1f, _WorldOffsetDraw: true, Frames, FrameRate);
			if (rectarray.Length != 0)
			{
				character.SetToUseCustomRectangles(rectarray);
			}
		}
		else
		{
			DrawTexture = AssetContainer.CreepSheet;
			switch (landbattleenemytype)
			{
			case LandBattleEnemyUnit.ForestDwellers:
				character = GetViking.GetRandomCreepForestDweller(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.CastleKnights01:
				character = GetViking.GetRandomCreepCastleKnight01(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.DesertCastleGuards:
				character = GetViking.GetRandomCreepDesertCastleGuard(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.DesertDwellers:
				character = GetViking.GetRandomCreepDesertDweller(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.StoneMonster:
				character = GetViking.GetRandomCreepRockMonster(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.ValkyrieTribe:
				character = GetViking.GetRandomCreepValkyrieTribe(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.WheatTreeMonster:
				character = GetViking.GetRandomCreepHayTreeMonster(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.SimpleTownVillagers:
				character = GetViking.GetRandomCreepSimpleVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.TestVillagers_ZeroHealth:
				character = GetViking.GetRandomCreepSimpleVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.SimpleTownVillagers2:
				character = GetViking.GetRandomCreepSimpleVillager2(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.TreeMonster:
				character = GetViking.GetRandomCreepTreeMonster(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.DarkTreeMonster:
				character = GetViking.GetRandomCreepDarkTreeMonster(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.FlowerVillagers:
				character = GetViking.GetRandomCreepFlowerVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.BasicTrojanHorse:
				character = GetViking.GetRandomCreepBasicTrojan(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.FireTrojanHorse:
				character = GetViking.GetRandomCreepFireTrojan(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.NeolithicVillagers:
				character = GetViking.GetRandomCreepNeolithicVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.GoldenCastleKnights:
				character = GetViking.GetRandomCreepGoldenCastleKnight(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.CastleKnights02:
				character = GetViking.GetRandomCreepCastleKnight02(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.BlueCastleKnights:
				character = GetViking.GetRandomCreepBlueCastleKnight(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.RedCastleKnights:
				character = GetViking.GetRandomCreepRedCastleKnight(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.SkyVillagers:
				character = GetViking.GetRandomCreepSkyVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.AntHillVillagers:
				character = GetViking.GetRandomCreepAnthillVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.ShrineVillagers:
				character = GetViking.GetRandomCreepShrineVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.CastleKnights03:
				character = GetViking.GetRandomCreepCastleKnight03(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.SimpleTownVillagers3:
				character = GetViking.GetRandomCreepSimpleVillager3(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.ForestDwellers2:
				character = GetViking.GetRandomCreepForestDweller2(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.EskimoVillagers:
				character = GetViking.GetRandomCreepEskimoVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.BlackHornVillagers:
				character = GetViking.GetRandomCreepBlackHornVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.NeolithicVillagers2:
				character = GetViking.GetRandomCreepNeolithicVillager2(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.TeepeeVillagers:
				character = GetViking.GetRandomCreepTeepeeVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.SilverGoldCastleKnights:
				character = GetViking.GetRandomCreepSilverGoldCastleKnight(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			case LandBattleEnemyUnit.GhostVillagers:
				character = GetViking.GetFullyRandomisedGhost(SceneData.PixelScale, _UseWorldOffsetDraw: true);
				DrawTexture = AssetContainer.PeopleSheet;
				break;
			case LandBattleEnemyUnit.SnowVillagers:
				character = GetViking.GetRandomCreepSnowVillager(SceneData.PixelScale, useWorldOffsetDraw: true);
				break;
			default:
				character = GetViking.GetFullyRandomisedVillager(SceneData.PixelScale, _UseWorldOffsetDraw: true);
				break;
			}
		}
		character.SetTextureToUse(DrawTexture);
		return character;
	}

	private static Rectangle GetEnemyGFXData(LandBattleEnemyUnit landbattleenemytype, ref Rectangle StandingRectangle, ref int Frames, ref float FrameRate, out Texture2D DrawTexture, out bool WasFound, ref float WalkSpeed, ref Rectangle[] rectarray)
	{
		Rectangle result = new Rectangle(0, 0, 100, 100);
		WasFound = false;
		Frames = 3;
		FrameRate = 0.08f;
		DrawTexture = AssetContainer.CreepSheet;
		WalkSpeed = 500f;
		switch (landbattleenemytype)
		{
		case LandBattleEnemyUnit.BasicCanon:
			Frames = 3;
			StandingRectangle = new Rectangle(839, 356, 61, 53);
			result = new Rectangle(839, 356, 61, 53);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.AdvancedCannon:
			Frames = 3;
			StandingRectangle = new Rectangle(416, 127, 56, 52);
			result = new Rectangle(416, 127, 56, 52);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.SandWorm:
			Frames = 9;
			StandingRectangle = new Rectangle(206, 876, 90, 50);
			result = new Rectangle(206, 876, 90, 50);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.HorusWithHorses:
			Frames = 5;
			StandingRectangle = new Rectangle(152, 0, 86, 34);
			result = new Rectangle(152, 0, 86, 34);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.MadBull:
			Frames = 4;
			StandingRectangle = new Rectangle(423, 52, 43, 28);
			result = new Rectangle(371, 102, 53, 24);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Sasquash:
			Frames = 4;
			StandingRectangle = new Rectangle(813, 440, 52, 42);
			result = new Rectangle(813, 440, 52, 42);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GiantCannonMonsmeg:
			Frames = 2;
			StandingRectangle = new Rectangle(467, 180, 59, 28);
			result = new Rectangle(467, 180, 59, 28);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GrassSiegeMachine:
			Frames = 3;
			StandingRectangle = new Rectangle(809, 288, 71, 67);
			result = new Rectangle(809, 288, 71, 67);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.NeolithicTownHero:
			Frames = 5;
			StandingRectangle = new Rectangle(395, 253, 29, 34);
			result = new Rectangle(395, 253, 29, 34);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GiantBlueCastleSiegeTower:
			Frames = 3;
			StandingRectangle = new Rectangle(0, 301, 122, 137);
			result = new Rectangle(0, 301, 122, 137);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GiantRedCastleSiegeTower:
			Frames = 3;
			StandingRectangle = new Rectangle(0, 439, 76, 100);
			result = new Rectangle(0, 439, 76, 100);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Yeti:
			Frames = 4;
			StandingRectangle = new Rectangle(813, 483, 52, 42);
			result = new Rectangle(813, 483, 52, 42);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.CowWhisperer:
			Frames = 5;
			StandingRectangle = new Rectangle(0, 56, 29, 36);
			result = new Rectangle(0, 56, 29, 36);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.ForestTribalLeader:
			Frames = 5;
			StandingRectangle = new Rectangle(739, 927, 25, 27);
			result = new Rectangle(739, 927, 25, 27);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.StationaryCannon:
			Frames = 1;
			StandingRectangle = new Rectangle(669, 358, 37, 27);
			result = new Rectangle(669, 358, 37, 27);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.StationaryDragonCannon:
			Frames = 1;
			StandingRectangle = new Rectangle(668, 386, 38, 30);
			result = new Rectangle(668, 386, 38, 30);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GiantQueenBee:
			Frames = 2;
			StandingRectangle = new Rectangle(707, 358, 65, 52);
			result = new Rectangle(707, 358, 65, 52);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.WhiteDragon:
			Frames = 1;
			StandingRectangle = new Rectangle(869, 927, 155, 81);
			result = new Rectangle(869, 927, 155, 81);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.BlackHornLeaderWithHoggly:
			Frames = 1;
			StandingRectangle = new Rectangle(515, 209, 29, 39);
			result = new Rectangle(515, 209, 29, 39);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.BabyHoggly:
			Frames = 2;
			StandingRectangle = new Rectangle(268, 92, 17, 11);
			result = new Rectangle(268, 92, 17, 11);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.FlyingWolf:
		{
			Frames = 6;
			StandingRectangle = new Rectangle(154, 540, 153, 102);
			result = new Rectangle(154, 540, 153, 102);
			Rectangle[] array = new Rectangle[8]
			{
				new Rectangle(0, 540, 153, 102),
				new Rectangle(154, 540, 153, 102),
				new Rectangle(308, 540, 153, 102),
				new Rectangle(462, 540, 153, 102),
				new Rectangle(616, 540, 153, 102),
				new Rectangle(771, 540, 153, 102),
				new Rectangle(0, 643, 153, 102),
				new Rectangle(154, 643, 153, 102)
			};
			WasFound = true;
			break;
		}
		case LandBattleEnemyUnit.BlueSkyDragon:
			Frames = 1;
			StandingRectangle = new Rectangle(152, 35, 114, 68);
			result = new Rectangle(152, 35, 114, 68);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.BabySkyDragon:
			Frames = 1;
			StandingRectangle = new Rectangle(267, 36, 31, 19);
			result = new Rectangle(267, 36, 31, 19);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.NeolithicTownHero2:
			Frames = 1;
			StandingRectangle = new Rectangle(231, 467, 37, 32);
			result = new Rectangle(231, 467, 37, 32);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.WinterTroll:
			Frames = 1;
			StandingRectangle = new Rectangle(519, 37, 33, 43);
			result = new Rectangle(519, 37, 33, 43);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Troll:
			Frames = 1;
			StandingRectangle = new Rectangle(553, 37, 33, 43);
			result = new Rectangle(553, 37, 33, 43);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.WarDog:
			Frames = 4;
			StandingRectangle = new Rectangle(371, 209, 35, 17);
			result = new Rectangle(371, 209, 35, 17);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.WarDogWithArmor:
			Frames = 4;
			StandingRectangle = new Rectangle(371, 227, 35, 21);
			result = new Rectangle(371, 227, 35, 21);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.MadBullWithArmor:
			Frames = 1;
			StandingRectangle = new Rectangle(467, 52, 43, 28);
			result = new Rectangle(467, 52, 43, 28);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.SummonedSpiritMunin:
			Frames = 1;
			StandingRectangle = new Rectangle(415, 358, 41, 58);
			result = new Rectangle(415, 358, 41, 58);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.SummonedSpiritHugin:
			Frames = 1;
			StandingRectangle = new Rectangle(415, 358, 41, 58);
			result = new Rectangle(373, 358, 41, 58);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GoldenCastleCommander:
			Frames = 5;
			StandingRectangle = new Rectangle(724, 955, 28, 25);
			result = new Rectangle(724, 955, 28, 25);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.DwarfKnightBoss:
			Frames = 1;
			StandingRectangle = new Rectangle(231, 439, 35, 27);
			result = new Rectangle(231, 439, 35, 27);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.AntHillBoss:
			Frames = 5;
			StandingRectangle = new Rectangle(322, 180, 28, 28);
			result = new Rectangle(322, 180, 28, 28);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.FirstTownVillageBoss:
			Frames = 5;
			StandingRectangle = new Rectangle(356, 521, 21, 18);
			result = new Rectangle(356, 521, 21, 18);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.CaptainToad:
			Frames = 5;
			StandingRectangle = new Rectangle(369, 417, 19, 22);
			result = new Rectangle(369, 417, 19, 22);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Odysseus:
			Frames = 5;
			StandingRectangle = new Rectangle(294, 104, 14, 17);
			result = new Rectangle(294, 104, 14, 17);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.RedSiegeTowerCommander:
			Frames = 5;
			StandingRectangle = new Rectangle(269, 468, 21, 31);
			result = new Rectangle(269, 468, 21, 31);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.ValkyrieLeader:
			Frames = 1;
			StandingRectangle = new Rectangle(267, 439, 38, 23);
			result = new Rectangle(267, 439, 38, 23);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.SecondTownForestBoss:
			Frames = 5;
			StandingRectangle = new Rectangle(543, 407, 24, 25);
			result = new Rectangle(543, 407, 24, 25);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.DesertImp:
			Frames = 4;
			StandingRectangle = new Rectangle(870, 410, 28, 29);
			result = new Rectangle(870, 410, 28, 29);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.AngryDesertImp:
			Frames = 4;
			StandingRectangle = new Rectangle(754, 411, 28, 25);
			result = new Rectangle(754, 411, 28, 25);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Ben:
			Frames = 5;
			StandingRectangle = new Rectangle(326, 161, 17, 18);
			result = new Rectangle(326, 161, 17, 18);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.GhostBoss:
			Frames = 5;
			StandingRectangle = new Rectangle(306, 440, 30, 27);
			result = new Rectangle(306, 440, 30, 27);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.NatAndHrimFaxi:
			Frames = 4;
			StandingRectangle = new Rectangle(379, 468, 61, 36);
			result = new Rectangle(379, 468, 61, 36);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.MooseBoss:
			Frames = 4;
			StandingRectangle = new Rectangle(457, 358, 52, 48);
			result = new Rectangle(457, 358, 52, 48);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Buzzo:
			Frames = 1;
			StandingRectangle = new Rectangle(303, 92, 14, 11);
			result = new Rectangle(303, 92, 14, 11);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Triclops:
			Frames = 1;
			StandingRectangle = new Rectangle(343, 35, 15, 16);
			result = new Rectangle(343, 35, 15, 16);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Cacodemon:
			Frames = 1;
			StandingRectangle = new Rectangle(326, 35, 16, 16);
			result = new Rectangle(326, 35, 16, 16);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.OtakuHunter:
			Frames = 1;
			StandingRectangle = new Rectangle(359, 35, 20, 18);
			result = new Rectangle(359, 35, 20, 18);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.BocBoc:
			Frames = 1;
			enemyscale = 22f;
			StandingRectangle = new Rectangle(732, 411, 21, 23);
			result = new Rectangle(732, 411, 21, 23);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.Destruktor:
			Frames = 1;
			StandingRectangle = new Rectangle(402, 68, 9, 12);
			result = new Rectangle(402, 68, 9, 12);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.MonsterBreeder:
			Frames = 5;
			StandingRectangle = new Rectangle(856, 667, 27, 21);
			result = new Rectangle(856, 667, 27, 21);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.TinyDiceAdventurer:
			Frames = 5;
			StandingRectangle = new Rectangle(856, 643, 28, 23);
			result = new Rectangle(856, 643, 28, 23);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.FlamingMonkeys:
			Frames = 6;
			StandingRectangle = new Rectangle(651, 438, 26, 38);
			result = new Rectangle(651, 438, 26, 38);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.PoopMonkeys:
			Frames = 6;
			StandingRectangle = new Rectangle(687, 477, 20, 16);
			result = new Rectangle(687, 477, 20, 16);
			WasFound = true;
			break;
		case LandBattleEnemyUnit.PlantationOwner:
			Frames = 5;
			StandingRectangle = new Rectangle(466, 521, 19, 18);
			result = new Rectangle(466, 521, 19, 18);
			WasFound = true;
			break;
		}
		return result;
	}
}

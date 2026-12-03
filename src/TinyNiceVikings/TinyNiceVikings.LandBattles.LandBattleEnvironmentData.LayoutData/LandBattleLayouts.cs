using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.BackLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.FrontLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Grass;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Ground;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.MiddleLayer;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.Sky;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData.LayoutData;

internal class LandBattleLayouts
{
	internal static LandBattleEnvironmentList GetThisEnvironment(TownName town, int StageInLevel)
	{
		if (StageInLevel > 2)
		{
		}
		LandBattleZDepths.LandBattleBackLayerMin = 0.8f;
		LandBattleZDepths.LandBattleBackLayerMax = 0.8f;
		LandBattleZDepths.LandBattleMiddleLayerMin = 0.6f;
		LandBattleZDepths.LandBattleMiddleLayerMax = 0.6f;
		LandBattleEnvironmentList result = new LandBattleEnvironmentList(LandBattleSky.None, LandBattleClouds.None, 0, 0, LandBattleBackLayer.None, 0, 0, LandBattleMiddleLayer.None, 0, 0, LandBattleFrontLayer.None, 0, 0, LandBattleGround.None, LandBattleGrass.None, 0, 0);
		switch (town)
		{
		case TownName.England1:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 100, 300, LandBattleBackLayer.LushPlateauBack, -5000, -2000, LandBattleMiddleLayer.LushPlateauWithTrees, -5000, -2000, LandBattleFrontLayer.SpruceTree, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 10, 10, 5, 5), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 100, 300, LandBattleBackLayer.BigBlueMountains, -20000, -15000, LandBattleMiddleLayer.LushPlateauWithTrees, -5000, 0, LandBattleFrontLayer.SpruceTree, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 10, 10, 5, 5), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 100, 300, LandBattleBackLayer.BigBlueMountains, -20000, -15000, LandBattleMiddleLayer.LushPlateau, 0, 0, LandBattleFrontLayer.SpruceTree, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 20, 20, 5, 5), 
			};
			break;
		case TownName.England2:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.YellowGreenForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.TallThinTreesBack, 0, 0, LandBattleMiddleLayer.TallThinTreesWithSunRay, 0, 0, LandBattleFrontLayer.BrightTreeTrunks, 500, 2000, LandBattleGround.MossyForestGround, LandBattleGrass.TallStraightForestGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.YellowGreenForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.TallThinTreesBack, 0, 0, LandBattleMiddleLayer.TallThinTreesWithSunRay, 0, 0, LandBattleFrontLayer.TreeHouse, 100, 1000, LandBattleGround.MossyForestGround, LandBattleGrass.TallStraightForestGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.YellowGreenForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.TallThinTreesBack, 0, 0, LandBattleMiddleLayer.TallThinTreesWithSunRay, 0, 0, LandBattleFrontLayer.GiantTreeHouse, 2000, 5000, LandBattleGround.MossyForestGround, LandBattleGrass.TallStraightForestGrass, 0, 0), 
			};
			break;
		case TownName.England3:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.OrangeBrownMountains, -20000, -15000, LandBattleMiddleLayer.WheatFieldBack, 0, 0, LandBattleFrontLayer.WheatField, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.WheatGrass, 0, 0, 0, 0, 50, 50, 30, 30), 
				1 => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.OrangeBrownMountains, -20000, -15000, LandBattleMiddleLayer.WheatFieldBack, 0, 0, LandBattleFrontLayer.WheatField, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.WheatGrass, 0, 0, 0, 0, 50, 50, 30, 30), 
				_ => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.OrangeBrownMountains, -20000, -15000, LandBattleMiddleLayer.WheatFieldBack, 0, 0, LandBattleFrontLayer.WheatField, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.WheatGrass, 0, 0, 0, 0, 50, 50, 30, 30), 
			};
			break;
		case TownName.England4:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.RockyRocks, 0, 0, LandBattleFrontLayer.SkullsAndRocksAndDeadTree, -150, 2500, LandBattleGround.MudGround, LandBattleGrass.YellowGreenGrass, 0, 0, 0, 0, 8, 8), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.RockyRocks, 0, 0, LandBattleFrontLayer.SkullsAndRocksAndDeadTree, -350, 900, LandBattleGround.MudGround, LandBattleGrass.YellowGreenGrass, 0, 0, 0, 0, 8, 8), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.RockyRocks, 0, 0, LandBattleFrontLayer.SpruceTreeWithWindmillAndHouse, -500, 2000, LandBattleGround.MudGround, LandBattleGrass.YellowGreenGrass, 0, 0, 0, 0, 8, 8), 
			};
			break;
		case TownName.England5:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, 0, 0, LandBattleMiddleLayer.Plateau, 0, 0, LandBattleFrontLayer.HeavyFog, -600, 0, LandBattleGround.SandyGround, LandBattleGrass.YellowGreenGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, 0, 0, LandBattleMiddleLayer.Plateau, 0, 0, LandBattleFrontLayer.RedCastle, 4000, 8000, LandBattleGround.SandyGround, LandBattleGrass.YellowGreenGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, 0, 0, LandBattleMiddleLayer.Plateau, 0, 0, LandBattleFrontLayer.CastleWithWindowFront, 0, 0, LandBattleGround.CastleBrickGround, LandBattleGrass.CastleLedge, 0, 0), 
			};
			break;
		case TownName.England6:
			switch (StageInLevel)
			{
			case 0:
				result = new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.FurtherPlateau, -10000, -3000, LandBattleMiddleLayer.Plateau, -4000, -500, LandBattleFrontLayer.OrangeTintedLake, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 15, 15, 5, 5, 2, 2);
				break;
			case 1:
				result = new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.Plateau, -3000, 0, LandBattleFrontLayer.OrangeTintedLake, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 15, 15, 5, 5, 2, 2);
				break;
			default:
				LandBattleZDepths.LandBattleBackLayerMin = 0.96f;
				LandBattleZDepths.LandBattleBackLayerMax = 0.96f;
				result = new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeSunset, 0, 0, LandBattleBackLayer.Sun, 50000, 50000, LandBattleMiddleLayer.OrangeBrownMountains, -4000, -2000, LandBattleFrontLayer.OrangeTintedLake, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 120, 120, 10, 10);
				break;
			}
			break;
		case TownName.England7:
			result = ((WaveWrapManager.CurrentWave != 4) ? (StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.Plateau, -4000, -500, LandBattleFrontLayer.SpruceTree, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.TilableWoodenFence, 0, 0, LandBattleFrontLayer.SpruceTree, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 0, 5), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.TilableWoodenFence, 0, 0, LandBattleFrontLayer.CatapultAndBarriersAndCratesAndWindMill, -500, 2000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 0, 5), 
			}) : (StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.HazySky, LandBattleClouds.HazyClouds, 100, 300, LandBattleBackLayer.HazyMountains, -5000, 500, LandBattleMiddleLayer.HazyTreesBack, 750, 5000, LandBattleFrontLayer.HazyTrees, 2000, 7000, LandBattleGround.HazyGround, LandBattleGrass.None, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.HazySky, LandBattleClouds.HazyClouds, 100, 300, LandBattleBackLayer.HazyMountains, -5000, 500, LandBattleMiddleLayer.HazyTreesBack, 750, 5000, LandBattleFrontLayer.HazyTrees, 2000, 7000, LandBattleGround.HazyGround, LandBattleGrass.None, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.HazySky, LandBattleClouds.HazyClouds, 100, 300, LandBattleBackLayer.HazyMountains, -5000, 500, LandBattleMiddleLayer.HazyTreesBack, 750, 5000, LandBattleFrontLayer.HazyTrees, 2000, 7000, LandBattleGround.HazyGround, LandBattleGrass.None, 0, 0), 
			}));
			break;
		case TownName.England8:
			switch (StageInLevel)
			{
			case 0:
				result = new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.Pyramids, 0, 3000, LandBattleMiddleLayer.SandHills, -4000, -500, LandBattleFrontLayer.DesertRocksAndDebris, -400, 2000, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0);
				break;
			case 1:
				result = new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.DesertMountains, -8000, -2000, LandBattleMiddleLayer.DesertSands, 0, 0, LandBattleFrontLayer.SandHills, -3000, -500, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0);
				break;
			default:
				LandBattleZDepths.LandBattleBackLayerMin = 0.96f;
				LandBattleZDepths.LandBattleBackLayerMax = 0.96f;
				result = new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.Sun, 55000, 55000, LandBattleMiddleLayer.DesertSands, 0, 0, LandBattleFrontLayer.Statue, 3000, 3000, LandBattleGround.DesertCastleGround, LandBattleGrass.DesertCastleLedge, 0, 0, 0, 0, 120, 120);
				break;
			}
			break;
		case TownName.England9:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.OrangeRuinsBack, 0, 0, LandBattleMiddleLayer.DesertSands, 0, 0, LandBattleFrontLayer.SandHills, -2000, -500, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.OrangeRuinsBack, 0, 0, LandBattleMiddleLayer.SandHills, -2000, -500, LandBattleFrontLayer.CactusAndSkulls, -50, 2000, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.OrangeSunsetSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.OrangeRuinsBack, -8000, -2000, LandBattleMiddleLayer.OrangeRuins, -500, 3500, LandBattleFrontLayer.CactusAndSkulls, -50, 2000, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0), 
			};
			break;
		case TownName.England10:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.DesertMountains, 0, 0, LandBattleMiddleLayer.SandHills, -2000, -500, LandBattleFrontLayer.DesertRocksAndDebris, -400, 2000, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.DesertMountains, 0, 0, LandBattleMiddleLayer.SandHills, -1000, 0, LandBattleFrontLayer.DesertMerchandise, -400, 2500, LandBattleGround.SandyGround, LandBattleGrass.None, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BrightYellowDesertSky, LandBattleClouds.OrangeDesert, 0, 0, LandBattleBackLayer.DesertMountains, 0, 0, LandBattleMiddleLayer.SandHills, -800, 0, LandBattleFrontLayer.RockHouses, -200, 2000, LandBattleGround.DullSandyGround, LandBattleGrass.GreenWheatGrass, 0, 0), 
			};
			break;
		case TownName.England11:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.DarkForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.DarkTreeSilhouette, 0, 0, LandBattleMiddleLayer.DarkScaryForest, -3000, -1000, LandBattleFrontLayer.GiantRottingTree, 2000, 5000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.DarkForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.DarkTreeSilhouette, 0, 0, LandBattleMiddleLayer.DarkScaryForest, -3000, -1000, LandBattleFrontLayer.GiantRottingTree, 3000, 6000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.DarkForestSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.DarkTreeSilhouette, 0, 0, LandBattleMiddleLayer.DarkForestWithTreeHouses, -1000, -500, LandBattleFrontLayer.GiantRottingTree, 3000, 6000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
			};
			break;
		case TownName.England12:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.GreenishLightSky, LandBattleClouds.DarkBlue, 0, 0, LandBattleBackLayer.BlueSilhouetteMountain, -500, 0, LandBattleMiddleLayer.NightSereneLake, 0, 0, LandBattleFrontLayer.SpruceTreeWithWindmillAndHouse, -500, 3000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.GreenishLightSky, LandBattleClouds.DarkBlue, 0, 0, LandBattleBackLayer.BlueSilhouetteMountain, 0, 0, LandBattleMiddleLayer.NightSereneLake, 0, 0, LandBattleFrontLayer.CastleWithLamps, 0, 0, LandBattleGround.CastleBrickGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.Black, LandBattleClouds.None, 0, 0, LandBattleBackLayer.CastleWallBack, 0, 0, LandBattleMiddleLayer.CastleArchesFront, 0, 0, LandBattleFrontLayer.KnightStatue, 1800, 1800, LandBattleGround.RedCastleBrickGround, LandBattleGrass.None, 0, 0), 
			};
			break;
		case TownName.England13:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.BlueWhiteCastleWithWallsAndHouses, 0, 0, LandBattleFrontLayer.SpruceTree, -500, 2000, LandBattleGround.LushGrassGround, LandBattleGrass.None, 0, 0, 0, 0, 5, 10), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.BlueWhiteCastleWithWallsAndHouses, 0, 0, LandBattleFrontLayer.SpruceTree, -500, 2000, LandBattleGround.LushGrassGround, LandBattleGrass.None, 0, 0, 0, 0, 5, 10), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -1000, LandBattleMiddleLayer.Plateau, -8000, -2000, LandBattleFrontLayer.BlueCastle, 8000, 10000, LandBattleGround.LushGrassGround, LandBattleGrass.None, 0, 0), 
			};
			break;
		case TownName.England14:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -2000, LandBattleMiddleLayer.FarawayRedBrickBlueRoofHouses, -50, 500, LandBattleFrontLayer.TreesMid, -500, 4000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -2000, LandBattleMiddleLayer.GroupOfTrees, 0, 2000, LandBattleFrontLayer.RedBrickHousesAndTreesAndLavender, -1500, 2000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.FurtherPlateau, -8000, -2000, LandBattleMiddleLayer.GroupOfTrees, 0, 2000, LandBattleFrontLayer.BeeHivesAndBeeTrees, -500, 2000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0), 
			};
			break;
		case TownName.England15:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.OrangeGhibli, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -8000, -2000, LandBattleMiddleLayer.WheatFieldBack, 0, 0, LandBattleFrontLayer.WheatField, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.WheatGrass, 0, 0, 0, 0, 50, 50, 30, 30), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.OrangeGhibli, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -8000, -2000, LandBattleMiddleLayer.WheatFieldBack, 0, 0, LandBattleFrontLayer.WheatField, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.WheatGrass, 0, 0, 0, 0, 50, 50, 30, 30), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.OrangeGhibli, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -8000, -2000, LandBattleMiddleLayer.BlueWhiteCastleWithWallsAndHouses, 0, 0, LandBattleFrontLayer.CatapultAndBarriersAndCratesAndWindMill, -500, 1500, LandBattleGround.CliffyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0, 0, 0, 15, 20), 
			};
			break;
		case TownName.England16:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.ChinaMountains, 0, 0, LandBattleMiddleLayer.CloseChinaMountains, 1000, 4000, LandBattleFrontLayer.HeavyFog, -800, 0, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.ChinaMountains, 0, 0, LandBattleMiddleLayer.CloseChinaMountains, 1000, 4000, LandBattleFrontLayer.SpruceTree, -400, 2500, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.ChinaMountains, 0, 0, LandBattleMiddleLayer.CloseChinaMountains, 1000, 4000, LandBattleFrontLayer.HousesOnStilts, -400, 2500, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0), 
			};
			break;
		case TownName.England17:
			if (WaveWrapManager.CurrentWave == 2)
			{
				switch (StageInLevel)
				{
				case 0:
					result = new LandBattleEnvironmentList(LandBattleSky.GhostlySky, LandBattleClouds.GhostClouds, 100, 300, LandBattleBackLayer.GhostMountainsBack, -5000, -2000, LandBattleMiddleLayer.GhostTown, 500, 3000, LandBattleFrontLayer.HeavyFog, -2000, 1000, LandBattleGround.GrayBrickGround, LandBattleGrass.DarkTallGrass, 0, 0, 0, 0, 5, 5, 5, 5, 0, 10);
					break;
				case 1:
					result = new LandBattleEnvironmentList(LandBattleSky.GhostlySky, LandBattleClouds.GhostClouds, 100, 300, LandBattleBackLayer.GhostMountainsBack, -5000, -2000, LandBattleMiddleLayer.GhostTown, 500, 3000, LandBattleFrontLayer.HeavyFog, -2000, 1000, LandBattleGround.GrayBrickGround, LandBattleGrass.DarkTallGrass, 0, 0, 0, 0, 5, 5, 5, 5, 0, 10);
					break;
				default:
					LandBattleZDepths.LandBattleBackLayerMin = 0.97f;
					LandBattleZDepths.LandBattleBackLayerMax = 0.97f;
					result = new LandBattleEnvironmentList(LandBattleSky.GhostlySky, LandBattleClouds.Stars, 100, 300, LandBattleBackLayer.GiantMoon, 80000, 80000, LandBattleMiddleLayer.GhostMountainsBack, -3000, 500, LandBattleFrontLayer.HiraganaTreesNight, -200, 1000, LandBattleGround.GhostSandGround, LandBattleGrass.None, 0, 0, 0, 0, 70, 70);
					break;
				}
			}
			else
			{
				result = StageInLevel switch
				{
					0 => new LandBattleEnvironmentList(LandBattleSky.GreenishDarkSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.BambooForestBack, -250, 500, LandBattleMiddleLayer.BambooTreesMiddle, -250, 500, LandBattleFrontLayer.BambooWithMonsterStatueAndLamp, -300, 1500, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
					1 => new LandBattleEnvironmentList(LandBattleSky.GreenishDarkSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.BambooForestBack, -250, 500, LandBattleMiddleLayer.BambooTreesMiddle, -250, 500, LandBattleFrontLayer.BambooWithMonsterStatueAndLamp, -300, 1000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
					_ => new LandBattleEnvironmentList(LandBattleSky.GreenishDarkSky, LandBattleClouds.None, 0, 0, LandBattleBackLayer.BambooForestBack, -250, 500, LandBattleMiddleLayer.BambooTreesMiddle, -250, 500, LandBattleFrontLayer.BambooWithShrine, -500, 2000, LandBattleGround.DarkForestGround, LandBattleGrass.DarkGreenGrass, 0, 0), 
				};
			}
			break;
		case TownName.England18:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.PinkTintMountainLine, 0, 0, LandBattleMiddleLayer.LakeWithGrassAndIsland, 0, 0, LandBattleFrontLayer.BushesAndPinkFlowerTrees, -1500, 1500, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0, 0, 0, -12, -12), 
				1 => new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.PinkTintMountainLine, 0, 0, LandBattleMiddleLayer.LakeWithGrassAndIsland, 0, 0, LandBattleFrontLayer.CastleWaterFrontAndPinkFlowerTrees, -1000, 1000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenShortOverGrowth, 0, 0, 0, 0, -12, -12), 
				_ => new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.OrangeGhibli, 0, 0, LandBattleBackLayer.PinkTintMountainLine, 0, 0, LandBattleMiddleLayer.OrangeTintedForestHillsWithCastle, -3000, -1000, LandBattleFrontLayer.CastleWithWindowFront, 0, 0, LandBattleGround.CastleBrickGround, LandBattleGrass.CastleLedge, 0, 0, 0, 0, 5, 5), 
			};
			break;
		case TownName.England19:
			result = ((WaveWrapManager.CurrentWave != 3) ? (StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, 0, 0, LandBattleMiddleLayer.WitheringHills, -1500, -100, LandBattleFrontLayer.HousesOnWater, 0, 0, LandBattleGround.DullSandyGround, LandBattleGrass.DryBrownGrass, 0, 0, 0, 0, 30, 30, 30, 30), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, 0, 0, LandBattleMiddleLayer.WitheringHills, -1500, -100, LandBattleFrontLayer.HousesOnWater, 0, 0, LandBattleGround.DullSandyGround, LandBattleGrass.DryBrownGrass, 0, 0, 0, 0, 30, 30, 30, 30), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, 0, 0, LandBattleMiddleLayer.WitheringHills, -1500, -100, LandBattleFrontLayer.HousesOnWater, 0, 0, LandBattleGround.DullSandyGround, LandBattleGrass.DryBrownGrass, 0, 0, 0, 0, 30, 30, 30, 30), 
			}) : (StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.DarkGreyOrangeSky, LandBattleClouds.OrangeGhibli, 100, 300, LandBattleBackLayer.SnowyMountains, -5000, -2000, LandBattleMiddleLayer.SnowTrees, -2000, 0, LandBattleFrontLayer.SnowTents, -1000, 3000, LandBattleGround.DullSandyGround, LandBattleGrass.SnowCoveredGrass, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.DarkGreyOrangeSky, LandBattleClouds.OrangeGhibli, 100, 300, LandBattleBackLayer.SnowyMountains, -5000, -2000, LandBattleMiddleLayer.SnowTrees, -2000, 0, LandBattleFrontLayer.SnowTents, -1000, 3000, LandBattleGround.DullSandyGround, LandBattleGrass.SnowCoveredGrass, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.DarkGreyOrangeSky, LandBattleClouds.OrangeGhibli, 100, 300, LandBattleBackLayer.SnowyMountains, -5000, -2000, LandBattleMiddleLayer.SnowTrees, -2000, 0, LandBattleFrontLayer.SnowTents, -1000, 3000, LandBattleGround.DullSandyGround, LandBattleGrass.SnowCoveredGrass, 0, 0), 
			}));
			break;
		case TownName.England20:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.SunkenShipDebrisAndCastleAndTrees, -200, 3000, LandBattleFrontLayer.HeavyFog, -600, -100, LandBattleGround.DullSandyGround, LandBattleGrass.None, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.SunkenShipDebrisAndCastleAndTrees, -200, 3000, LandBattleFrontLayer.HeavyFog, -600, -100, LandBattleGround.DullSandyGround, LandBattleGrass.None, 0, 0), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BrownMountains, 0, 0, LandBattleMiddleLayer.SunkenShipDebrisAndCastleAndTrees, -200, 3000, LandBattleFrontLayer.HeavyFog, -600, -100, LandBattleGround.DullSandyGround, LandBattleGrass.None, 0, 0), 
			};
			break;
		case TownName.England21:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.YellowTreesTreeline, -8000, -2000, LandBattleMiddleLayer.GroupOfTrees, -6000, -2000, LandBattleFrontLayer.SpruceTree, -500, 1000, LandBattleGround.LushGrassGround, LandBattleGrass.None, 0, 0), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.YellowTreesTreeline, -8000, -2000, LandBattleMiddleLayer.LakeWithGrassAndIsland, 0, 0, LandBattleFrontLayer.SpruceTree, -500, 1000, LandBattleGround.LushGrassGround, LandBattleGrass.None, 0, 0, 0, 0, 6, 6), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueOrangeSky, LandBattleClouds.OrangeGhibli, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -8000, -2000, LandBattleMiddleLayer.OrangeBrownMountains, -6000, -2000, LandBattleFrontLayer.OrangeTintedLake, 0, 0, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 18, 18, 18, 18, 2, 2), 
			};
			break;
		case TownName.England22:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.YellowishGreenSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -4000, -2000, LandBattleMiddleLayer.TentsOnPlateau, 0, 0, LandBattleFrontLayer.TentTreeAndFence, -700, 700, LandBattleGround.MudGround, LandBattleGrass.NormalGreenGrass, 0, 0, 0, 0, 20, 20), 
				1 => new LandBattleEnvironmentList(LandBattleSky.YellowishGreenSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -4000, -2000, LandBattleMiddleLayer.TentsOnPlateau, 0, 0, LandBattleFrontLayer.TentTreeAndFence, -800, 1000, LandBattleGround.MudGround, LandBattleGrass.NormalGreenGrass, 0, 0, 0, 0, 20, 20), 
				_ => new LandBattleEnvironmentList(LandBattleSky.YellowishGreenSky, LandBattleClouds.OrangeGiantRoundish, 0, 0, LandBattleBackLayer.SmallOrangeMountains, -4000, -2000, LandBattleMiddleLayer.TentsOnPlateau, 0, 0, LandBattleFrontLayer.TentTreeAndFence, -800, 1000, LandBattleGround.MudGround, LandBattleGrass.NormalGreenGrass, 0, 0, 0, 0, 20, 20), 
			};
			break;
		case TownName.England23:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, -6000, -3000, LandBattleMiddleLayer.GreenShireHills, -6000, -3000, LandBattleFrontLayer.ShireHouses, 0, 8000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenLongOverGrowth, 0, 0, 0, 0, 17, 17, -8), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, -6000, -3000, LandBattleMiddleLayer.GreenShireHills, -6000, -3000, LandBattleFrontLayer.ShireHouses, 0, 8000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenLongOverGrowth, 0, 0, 0, 0, 17, 17, -8), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.SnowyMountains, -6000, -3000, LandBattleMiddleLayer.GreenShireHills, -6000, -3000, LandBattleFrontLayer.ShireHouses, 0, 8000, LandBattleGround.DullSandyGround, LandBattleGrass.LushGreenLongOverGrowth, 0, 0, 0, 0, 17, 17, -8), 
			};
			break;
		case TownName.England24:
			result = StageInLevel switch
			{
				0 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BigBlueMountains, -8000, -2000, LandBattleMiddleLayer.GrassyHills, -6000, -2000, LandBattleFrontLayer.SpruceTree, -400, 2500, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 40, 40, 5, 5), 
				1 => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BigBlueMountains, -8000, -2000, LandBattleMiddleLayer.GrassyHills, -6000, -2000, LandBattleFrontLayer.SpruceTree, -400, 2500, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 40, 40, 5, 5), 
				_ => new LandBattleEnvironmentList(LandBattleSky.BlueSky, LandBattleClouds.Ghibli, 0, 0, LandBattleBackLayer.BigBlueMountains, -8000, -2000, LandBattleMiddleLayer.GrassyHills, -6000, -2000, LandBattleFrontLayer.SpruceTreeWithWindmillAndHouse, -500, 3000, LandBattleGround.LushGrassGround, LandBattleGrass.BushGrass, 0, 0, 0, 0, 40, 40, 5, 5), 
			};
			break;
		case TownName.England25:
			switch (StageInLevel)
			{
			case 0:
				LandBattleZDepths.LandBattleBackLayerMin = 0.9f;
				LandBattleZDepths.LandBattleBackLayerMax = 0.9f;
				LandBattleZDepths.LandBattleMiddleLayerMin = 0.8f;
				LandBattleZDepths.LandBattleMiddleLayerMax = 0.8f;
				result = new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.None, 100, 300, LandBattleBackLayer.SunsetClouds, -5000, -4000, LandBattleMiddleLayer.SunsetCloudsFront, -7000, -4000, LandBattleFrontLayer.BushesAndPinkFlowerTrees, -500, 3000, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 80, 125, 110, 160, 5, 5);
				break;
			case 1:
				LandBattleZDepths.LandBattleBackLayerMin = 0.9f;
				LandBattleZDepths.LandBattleBackLayerMax = 0.9f;
				LandBattleZDepths.LandBattleMiddleLayerMin = 0.8f;
				LandBattleZDepths.LandBattleMiddleLayerMax = 0.8f;
				result = new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.None, 100, 300, LandBattleBackLayer.SunsetClouds, -5000, -4000, LandBattleMiddleLayer.SunsetCloudsFront, -7000, -4000, LandBattleFrontLayer.BushesAndPinkFlowerTrees, -500, 3000, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 80, 125, 110, 160, 5, 5);
				break;
			default:
				LandBattleZDepths.LandBattleBackLayerMin = 0.9f;
				LandBattleZDepths.LandBattleBackLayerMax = 0.9f;
				LandBattleZDepths.LandBattleMiddleLayerMin = 0.8f;
				LandBattleZDepths.LandBattleMiddleLayerMax = 0.8f;
				result = new LandBattleEnvironmentList(LandBattleSky.SunsetPinkTintSky, LandBattleClouds.None, 100, 300, LandBattleBackLayer.SunsetClouds, -5000, -4000, LandBattleMiddleLayer.SunsetCloudsFront, -7000, -4000, LandBattleFrontLayer.BushesAndPinkFlowerTrees, -500, 3000, LandBattleGround.CliffyGround, LandBattleGrass.TallGrass, 0, 0, 0, 0, 80, 125, 110, 160, 5, 5);
				break;
			}
			break;
		}
		return result;
	}
}

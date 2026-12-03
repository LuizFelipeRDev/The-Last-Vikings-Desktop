using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Weather;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.WorldLayout;
using TinyNiceVikings.WorldLayout.BackgroundData;

namespace TinyNiceVikings.Game.World.Data;

internal class WorldLayoutData
{
	internal static int EnglandEnd = 300000;

	internal static RouteContainer[] routecontainers;

	private static Town[] towns;

	internal static DistantMountainType CurrentlyActive_DistantMountainType;

	internal static TreeLineType CurrentlyActive_TreeLinetype;

	internal static ClosestIslandType CurrentlyActive_ClosestIslandType;

	internal static VillageLineType CurrentlyActive_VillageLineType;

	internal static GameSkyType CurrentlyActtive_Skytype;

	internal static GameCloudType CurrentlyActive_Cloudtype;

	internal static OceanType CurrentlyActive_OceanType;

	internal static WEATHERTYPE CurrentlyActiveWeatherType;

	private static BackgroundDataHandler DistantMountainTypeDataHandler;

	private static BackgroundDataHandler DistantFrontMountainTypeDataHandler;

	private static BackgroundDataHandler TreeLineTypeDataHandler;

	private static BackgroundDataHandler ClosestIslandTypeDataHandler;

	private static BackgroundDataHandler VillageLineTypeDataHandler;

	private static BackgroundDataHandler GameCloudTypeDataHandler;

	private static BackgroundDataHandler GameSkyTypeDatHandler;

	private static BackgroundDataHandler GameOceanTypeDatHandler;

	private static BackgroundDataHandler WeatherTypeDataHandler;

	internal static TownName getNextTownName(TownName currentowname, Route CurrentRoute)
	{
		CurrentRoute = Route.SinglePlayerGame;
		switch (CurrentRoute)
		{
		case Route.SinglePlayerGame:
			currentowname = ((currentowname != TownName.None) ? (currentowname + 1) : TownName.England1);
			break;
		}
		return currentowname;
	}

	internal static void InitializeNewWorld(ref EventHolder eventholder)
	{
		if (DistantMountainTypeDataHandler == null)
		{
			DistantMountainTypeDataHandler = new BackgroundDataHandler();
			DistantFrontMountainTypeDataHandler = new BackgroundDataHandler();
			TreeLineTypeDataHandler = new BackgroundDataHandler();
			ClosestIslandTypeDataHandler = new BackgroundDataHandler();
			VillageLineTypeDataHandler = new BackgroundDataHandler();
			GameCloudTypeDataHandler = new BackgroundDataHandler();
			GameOceanTypeDatHandler = new BackgroundDataHandler();
			GameSkyTypeDatHandler = new BackgroundDataHandler();
			WeatherTypeDataHandler = new BackgroundDataHandler();
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			CurrentEventStaticHolder.SetUpEvent(ref eventholder);
			DistantMountainTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetBackgroundRouteData());
			TreeLineTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetTreelineData());
			ClosestIslandTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetClosestIslandTypeData());
			VillageLineTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetVillageLineTypeTypeData());
			GameCloudTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetEvent_CloudtypetypeData());
			GameOceanTypeDatHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetEvent_OceanTypeData());
			GameSkyTypeDatHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetEvent_SkytypeData());
			WeatherTypeDataHandler.InitializeBackgroundDataHandler(eventholder.eventenvironment.GetEvent_WeatherTypeData());
		}
		else
		{
			DistantMountainTypeDataHandler.InitializeBackgroundDataHandler(BackgroundDistantMountainTypeData.GetRouteData(WaveWrapManager.CurrentWave));
			TreeLineTypeDataHandler.InitializeBackgroundDataHandler(BackgroundTypeData.GetRouteData(WaveWrapManager.CurrentWave));
			ClosestIslandTypeDataHandler.InitializeBackgroundDataHandler(BackgroundClosestIslandTypeData.GetRouteData(WaveWrapManager.CurrentWave));
			VillageLineTypeDataHandler.InitializeBackgroundDataHandler(BackgroundVillageLineTypeType.GetRouteData(WaveWrapManager.CurrentWave));
			GameCloudTypeDataHandler.InitializeBackgroundDataHandler(BackgroundGameCloudTypeData.GetRouteData(WaveWrapManager.CurrentWave));
			GameOceanTypeDatHandler.InitializeBackgroundDataHandler(BackGroundOceanData.GetRouteData());
			GameSkyTypeDatHandler.InitializeBackgroundDataHandler(BackgroundGameSkyTypeData.GetRouteData(WaveWrapManager.CurrentWave));
			WeatherTypeDataHandler.InitializeBackgroundDataHandler(BackgroundWeatherData.GetRouteData(WaveWrapManager.CurrentWave));
		}
	}

	internal static void UpdateWorldState()
	{
		float x = Sengine.WorldOriginandScale.X;
		int num = GameOceanTypeDatHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_OceanType = (OceanType)num;
		}
		num = GameSkyTypeDatHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActtive_Skytype = (GameSkyType)num;
		}
		num = GameCloudTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_Cloudtype = (GameCloudType)num;
		}
		num = TreeLineTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_TreeLinetype = (TreeLineType)num;
		}
		num = DistantMountainTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_DistantMountainType = (DistantMountainType)num;
		}
		num = ClosestIslandTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_ClosestIslandType = (ClosestIslandType)num;
		}
		num = VillageLineTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActive_VillageLineType = (VillageLineType)num;
		}
		num = WeatherTypeDataHandler.UpdateBackgroundDataHandler(x);
		if (num != -1)
		{
			CurrentlyActiveWeatherType = (WEATHERTYPE)num;
		}
	}

	internal static int GetNumberOfTownsInThisRoute(Route route)
	{
		return routecontainers[(int)route].townsforthisroute.Length;
	}

	internal static int GetTownLocation(int TownIndex)
	{
		if (TownIndex < towns.Length && TownIndex > -1)
		{
			return (int)((float)towns[TownIndex].Location * WaveWrapManager.DistanceMultiplierBetweenWaves);
		}
		TownIndex = ((TownIndex >= 0) ? (towns.Length - 1) : 0);
		return (int)((float)towns[TownIndex].Location * WaveWrapManager.DistanceMultiplierBetweenWaves);
	}

	internal static string GetTownName(int TownIndex)
	{
		return towns[TownIndex].TownName;
	}

	internal static int GetTownArrayLength()
	{
		return towns.Length;
	}

	internal static string GetRouteName(int Route)
	{
		string text = Localization.GetText(2674);
		return Route switch
		{
			0 => Localization.GetText(2675), 
			1 => Localization.GetText(2676), 
			2 => Localization.GetText(2677), 
			3 => Localization.GetText(2678), 
			_ => "Outlands", 
		};
	}

	internal static void CreateTowns()
	{
		routecontainers = new RouteContainer[3];
		for (int i = 0; i < routecontainers.Length; i++)
		{
			routecontainers[i] = new RouteContainer((Route)i);
		}
		towns = new Town[50]
		{
			new Town(Localization.GetText(2679), 4500),
			new Town(Localization.GetText(2680), 10000),
			new Town(Localization.GetText(2681), 16000),
			new Town(Localization.GetText(2682), 23000),
			new Town(Localization.GetText(2683), 32000),
			new Town(Localization.GetText(2684), 43000),
			new Town(Localization.GetText(2685), 53000),
			new Town(Localization.GetText(2686), 63000),
			new Town(Localization.GetText(2687), 73000),
			new Town(Localization.GetText(2688), 83000),
			new Town(Localization.GetText(2689), 93000),
			new Town(Localization.GetText(2690), 103000),
			new Town(Localization.GetText(2691), 114000),
			new Town(Localization.GetText(2692), 125000),
			new Town(Localization.GetText(2693), 136000),
			new Town(Localization.GetText(2694), 147000),
			new Town(Localization.GetText(2695), 158000),
			new Town(Localization.GetText(2696), 170000),
			new Town(Localization.GetText(2697), 182000),
			new Town(Localization.GetText(2698), 194000),
			new Town(Localization.GetText(2699), 206000),
			new Town(Localization.GetText(2700), 219000),
			new Town(Localization.GetText(2701), 232000),
			new Town(Localization.GetText(2702), 250000),
			new Town(Localization.GetText(2703), 280000),
			new Town(Localization.GetText(2704), 4500),
			new Town(Localization.GetText(2705), 10000),
			new Town(Localization.GetText(2706), 20000),
			new Town(Localization.GetText(2707), 30000),
			new Town(Localization.GetText(2708), 40000),
			new Town(Localization.GetText(2709), 50000),
			new Town(Localization.GetText(2710), 60000),
			new Town(Localization.GetText(2711), 70000),
			new Town(Localization.GetText(2712), 80000),
			new Town(Localization.GetText(2713), 90000),
			new Town(Localization.GetText(2714), 100000),
			new Town(Localization.GetText(2715), 110000),
			new Town(Localization.GetText(2716), 120000),
			new Town(Localization.GetText(2717), 130000),
			new Town(Localization.GetText(2718), 140000),
			new Town(Localization.GetText(2719), 150000),
			new Town(Localization.GetText(2720), 160000),
			new Town(Localization.GetText(2721), 170000),
			new Town(Localization.GetText(2722), 182000),
			new Town(Localization.GetText(2723), 194000),
			new Town(Localization.GetText(2724), 206000),
			new Town(Localization.GetText(2725), 219000),
			new Town(Localization.GetText(2726), 219000),
			new Town(Localization.GetText(2727), 232000),
			new Town(Localization.GetText(2728), 250000)
		};
	}
}

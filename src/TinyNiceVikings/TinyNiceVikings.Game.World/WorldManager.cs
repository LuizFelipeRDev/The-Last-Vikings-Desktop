using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.World.ClosestIsland;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Game.World.DistantMountains;
using TinyNiceVikings.Game.World.Ocean;
using TinyNiceVikings.Game.World.Sky;
using TinyNiceVikings.Game.World.Sky.Clouds;
using TinyNiceVikings.Game.World.Town;
using TinyNiceVikings.Game.World.TreeLine;
using TinyNiceVikings.Game.World.VillageLine;
using TinyNiceVikings.Game.World.Weather;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings.Game.World;

internal class WorldManager
{
	private OceanRenderer oceanrenderer;

	private TreeLineManager treelinemanager;

	private DistantMountainsManager distantmountainsmanager;

	private ClosestIslandManager closestislandmanager;

	private VillageLineManager villagelinemanager;

	private GameSkyManager gameskyManager;

	private CloudManager cloudmanager;

	private TownManager townmanager;

	private WeatherManager weathermanager;

	public WorldManager(ref EventHolder eventholder)
	{
		WorldLayoutData.InitializeNewWorld(ref eventholder);
		WorldLayoutData.UpdateWorldState();
		oceanrenderer = new OceanRenderer();
		treelinemanager = new TreeLineManager();
		distantmountainsmanager = new DistantMountainsManager();
		closestislandmanager = new ClosestIslandManager();
		villagelinemanager = new VillageLineManager();
		gameskyManager = new GameSkyManager();
		cloudmanager = new CloudManager();
		townmanager = new TownManager();
		weathermanager = new WeatherManager();
		EnemyProjectilesWaveData.InitializeEnemyProjectilesWaveData();
	}

	public void UpdateWorldManager(float DeltaTime, Player player)
	{
		WorldLayoutData.UpdateWorldState();
		oceanrenderer.UpdateOceanRenderer(DeltaTime);
		treelinemanager.UpdateTreeLineManager(DeltaTime);
		distantmountainsmanager.UpdateDistantMountainsManager();
		closestislandmanager.UpdateClosestIslandManager();
		villagelinemanager.UpdateVillageLineManager();
		gameskyManager.UpdateGameSkyManager(DeltaTime);
		cloudmanager.UpdateCloudManager();
		townmanager.UpdateTownManager();
		weathermanager.UpdateWeatherManager(DeltaTime);
	}

	public void SetUpForNewWave()
	{
		oceanrenderer.SetUpForNewWave();
	}

	public void DoNewWaveNow()
	{
		oceanrenderer.DoNewWaveNow();
	}

	public void DrawWorldManager(SpriteBatch pointspritebatch)
	{
		gameskyManager.DrawGameSkyManager(pointspritebatch);
		cloudmanager.DrawCloudManager(pointspritebatch);
		treelinemanager.DrawTreeLineManager(pointspritebatch);
		oceanrenderer.DrawOceanRenderer(pointspritebatch);
		distantmountainsmanager.DrawDistantMountainsManager(pointspritebatch);
		closestislandmanager.DrawClosestIslandManager(pointspritebatch);
		villagelinemanager.DrawVillageLineManager(pointspritebatch);
		townmanager.DrawTownManager(pointspritebatch);
	}

	public void PostDrawWorldManager(SpriteBatch pointspritebatch)
	{
		weathermanager.DrawWeatherManager(pointspritebatch);
	}
}

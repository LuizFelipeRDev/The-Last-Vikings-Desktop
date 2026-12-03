using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Army;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.TitleScreen;
using TinyNiceVikings.TownMenu.World.IdleGame;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;

namespace TinyNiceVikings.TownMenu.World;

internal class WorldManager_Menu
{
	private Skymanager skymanager;

	private mainLayerManager mainlayer;

	public TreeLayerManager treelayermanager;

	private MountainLayerManager mountainlayermanager;

	public FrontTreesManager fronttreesmanager;

	private LogoMananger logomananger;

	private BlackSquareMask squaremask;

	public TownArmyManager townarmy;

	private IdleGameManager idelgamemanager;

	public WorldManager_Menu(Player player)
	{
		skymanager = new Skymanager();
		mainlayer = new mainLayerManager();
		treelayermanager = new TreeLayerManager();
		mountainlayermanager = new MountainLayerManager();
		fronttreesmanager = new FrontTreesManager();
		logomananger = new LogoMananger();
		squaremask = new BlackSquareMask();
		townarmy = new TownArmyManager(player);
		idelgamemanager = new IdleGameManager(player);
	}

	public void ResetArmy(Player player)
	{
		idelgamemanager = new IdleGameManager(player);
		townarmy.Reset();
	}

	public void UpdateWorldManager(float DeltaTime, Player player)
	{
		skymanager.UpdateSkymanager(DeltaTime);
		mainlayer.UpdatemainLayerManager(DeltaTime, player);
		treelayermanager.UpdateTrees(DeltaTime);
		mountainlayermanager.UpdateMountainLayerManager(DeltaTime);
		fronttreesmanager.UpdateFrontTreesManager(DeltaTime);
		logomananger.UpdateLogoMananger(DeltaTime);
		squaremask.UpdateBlackSquareMask();
		townarmy.UpdateTownArmyManager(DeltaTime, player);
		idelgamemanager.UpdateIdleGameManager(player, DeltaTime);
	}

	public void UpdateHeroManagerForArmy(HeroManager heroManager)
	{
		townarmy.UpdateHeroManagerForArmy(heroManager);
	}

	public void DrawWorldManager(SpriteBatch pointspritebatch, Vector2 boatPositionInWorldSpace)
	{
		skymanager.DrawSkymanager(pointspritebatch);
		mountainlayermanager.DrawMountainLayerManager(pointspritebatch);
		treelayermanager.DrawTrees(pointspritebatch);
		fronttreesmanager.DrawFrontTreesManager(pointspritebatch);
		if (MainMenuManager.campfirestatue != null)
		{
			MainMenuManager.campfirestatue.DrawCampFireStatueManager(pointspritebatch);
		}
		mainlayer.DrawmainLayerManager(pointspritebatch);
		squaremask.DrawBlackSquareMask(pointspritebatch);
		townarmy.DrawTownArmyManager(pointspritebatch, boatPositionInWorldSpace);
		idelgamemanager.DrawIdleGameManager(pointspritebatch);
		if (Game1.gamestate != GameState.RelicSmash && Game1.gamestate != GameState.RaceMode)
		{
			logomananger.DrawLogoManager(pointspritebatch);
		}
	}

	public void PostDrawWorld(SpriteBatch pointspritebatch)
	{
		idelgamemanager.DrawIdleGameUI(pointspritebatch);
	}

	public void DrawWorldManagerGrass(SpriteBatch pointspritebatch, bool LightningWhiteFlashIsOn)
	{
		if (LightningWhiteFlashIsOn)
		{
			mainlayer.DrawmainLayerManagerInBlack(pointspritebatch);
			return;
		}
		mainlayer.DrawmainLayerManager(pointspritebatch);
		squaremask.DrawBlackSquareMask(pointspritebatch);
	}
}

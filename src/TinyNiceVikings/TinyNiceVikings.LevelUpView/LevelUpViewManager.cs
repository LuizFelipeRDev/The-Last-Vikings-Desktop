using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.Audio;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.TownMenu.Vault;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LevelUpView;

internal class LevelUpViewManager
{
	internal static Vector3 WorldPositionBeforeComingToLevelUp;

	internal static LootList GoldCostForLevelUp;

	internal static int HeroIDForEvolve;

	internal static int CostInHSForEvolve;

	internal static bool HackTacularBoolForPostLevelUp;

	internal static bool CheckEvolution_HackOnReturnToPreviousView = false;

	private bool Exiting;

	private LevelUpFSM levelupmanager;

	private LevelUpTextManager textmanager;

	public LevelUpViewManager(Player player)
	{
		MusicManager.playsong(SongTitle.Ascend, ref Game1.MusicMngr, restart: true);
		textmanager = new LevelUpTextManager(player);
		Exiting = false;
		WorldPositionBeforeComingToLevelUp = Sengine.WorldOriginandScale;
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Vault);
		CameraManager.HardSetCameraPosition(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, Sengine.WorldOriginandScale.Z));
		HeroSelectButtonManager.BlockAllInput = false;
		HackTacularBoolForPostLevelUp = true;
		if (MenuManager.worldmanager == null)
		{
			MenuManager.worldmanager = new WorldManager_Menu(player);
		}
		levelupmanager = new LevelUpFSM(player);
		if (MenuManager.lootvaultmanager == null)
		{
			MenuManager.lootvaultmanager = new LootVaultManager(player.inventory, player.stats, player);
		}
		player.SaveThisPlayer();
	}

	public void UpdateLevelUpViewManager(Player player, float DeltaTime)
	{
		levelupmanager.UpdateLevelUpFSM(DeltaTime);
		MenuManager.worldmanager.UpdateWorldManager(DeltaTime, player);
		MenuManager.lootvaultmanager.UpdateLootVaultManager(DeltaTime, player);
		if (!Game1.screenfade.FadeActive && (player.player.touchinput.MultiTouchTapArray[0].X > 0f || player.inputmap.BackTapped) && !Exiting && levelupmanager.env_pillarmanager.pillarthing.AnimationIsCompleted)
		{
			player.inputmap.ConsumBackButton();
			player.herostatusinfo.LevelUp(HeroSelectButtonManager.SelectedJeroForLevellingUp, player);
			Game1.nextgamestate = GameState.Menu;
			Game1.screenfade.BeginFade(FadeToBlack: true);
		}
		textmanager.UpdateLevelUpTextManager(DeltaTime, levelupmanager.effectsmanager.LightningIsComplete);
	}

	public void DrawLevelUpViewManager(SpriteBatch pointspritebatch)
	{
		MenuManager.worldmanager.DrawWorldManager(pointspritebatch, Vector2.Zero);
		levelupmanager.DrawLevelUpFSM(pointspritebatch);
		MenuManager.worldmanager.DrawWorldManagerGrass(pointspritebatch, levelupmanager.effectsmanager.LightningWhiteFlashIsOn);
		textmanager.DrawLevelUpTextManager(pointspritebatch);
	}
}

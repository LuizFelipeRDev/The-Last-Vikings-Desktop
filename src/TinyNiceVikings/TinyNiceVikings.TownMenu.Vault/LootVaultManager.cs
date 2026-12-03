using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu.LootVault;
using TinyNiceVikings.TownMenu.LootVault.GhostBank;
using TinyNiceVikings.TownMenu.LootVault.LootLayout;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.TownMenu.Vault;

internal class LootVaultManager
{
	internal LootVaultTutorialManager lootVaultTutorialManager;

	private LootLayoutManager lootlayoumanager;

	private List<LootExplodeEffect> lootexplosions;

	private GhostBankUIController ghostBankWindow;

	private bool GhostBankTabsAreOffscreen;

	public LootVaultManager(PlayerInventory playerinventory, PlayerStats playerStats, Player _player)
	{
		lootlayoumanager = new LootLayoutManager(playerinventory);
		lootexplosions = new List<LootExplodeEffect>();
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			for (int i = 0; i < 50; i++)
			{
				LootExplodeEffect item = new LootExplodeEffect();
				lootexplosions.Add(item);
			}
		}
		if (Game1.gamestate != GameState.PVPRaid && Game1.gamestate != GameState.PVPRaidSetUp)
		{
			lootVaultTutorialManager = new LootVaultTutorialManager(_player);
		}
		if (FlagSettings.IsGhostBankEnabled && Game1.gamestate != GameState.PVPRaid && Game1.gamestate != GameState.PVPRaidSetUp)
		{
			ghostBankWindow = new GhostBankUIController(3f, 3f * Sengine.ScreenRationReductionMultiplier.Y, _player);
		}
		if (Game1.gamestate != GameState.PVPRaid)
		{
			ShortCutmanager.ReachedLootVault();
		}
	}

	public void InitLootLayoutManager(PlayerInventory playerinventory)
	{
		lootlayoumanager = new LootLayoutManager(playerinventory);
	}

	public void SetUpResourcesTabInfo(Player _player)
	{
		ghostBankWindow.SetUpResourcesTabInfo(_player);
	}

	public void LerpOnResourcesTab()
	{
		if (ghostBankWindow != null)
		{
			ghostBankWindow.LerpOnResourceTabs();
		}
	}

	public void LerpOffResourcesTab()
	{
		if (ghostBankWindow != null)
		{
			ghostBankWindow.LerpOffResourceTabs();
		}
	}

	public void KillSpeech()
	{
		LerpOffResourcesTab();
		if (ghostBankWindow != null)
		{
			ghostBankWindow.UnselectAllTabs();
			ghostBankWindow.LerpOffPurchaseFrame(null);
		}
	}

	public void StartSelectinveDetonationNow(PVPDrop PVPDroptypeToDetonate, float DeltaTime, LootList loottodestroy, Player player)
	{
		int num = 0;
		for (int i = 0; i < loottodestroy.lootentries.Count; i++)
		{
			if (loottodestroy.lootentries[i].loottype == LootType.Gold)
			{
				num += loottodestroy.lootentries[i].GetPieceCount();
			}
		}
		int itemCount = player.inventory.GetItemCount(LootType.Gold);
		float percentOfTotalToDestroy = (float)num / (float)itemCount;
		lootlayoumanager.StartSelectiveDetonation(LootType.Gold, percentOfTotalToDestroy);
		for (int j = 0; j < lootexplosions.Count; j++)
		{
			lootexplosions[j].UpdateLootExplodeEffect(DeltaTime);
		}
	}

	public void StartDetonationNow(PVPDrop PVPDroptypeToDetonate, float DeltaTime)
	{
		lootlayoumanager.StartDetonation(PVPDroptypeToDetonate);
		for (int i = 0; i < lootexplosions.Count; i++)
		{
			lootexplosions[i].UpdateLootExplodeEffect(DeltaTime);
		}
	}

	public void UpdateLootVaultManager(float DeltaTime, Player player)
	{
		if (lootVaultTutorialManager != null)
		{
			lootVaultTutorialManager.UpdateLootVaultTutorialManager(DeltaTime, player);
		}
		if (player.player.touchinput.MultiTouchTapArray[0].X > 0f)
		{
			Vector2 topLeftCorner = UtilityFunction.GetTopLeftCorner(MenuManager.worldmanager.fronttreesmanager.ghostbank);
			Vector2 bottomRightCorner = UtilityFunction.GetBottomRightCorner(MenuManager.worldmanager.fronttreesmanager.ghostbank);
			topLeftCorner = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(topLeftCorner, MenuManager.worldmanager.fronttreesmanager.ghostbank.ZDepth_Inverted);
			bottomRightCorner = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(bottomRightCorner, MenuManager.worldmanager.fronttreesmanager.ghostbank.ZDepth_Inverted);
			if (UtilityFunction.PointVsAABB(player.player.touchinput.MultiTouchTapArray[0], topLeftCorner, bottomRightCorner))
			{
				Console.WriteLine("tapped ghost bank icon");
			}
		}
		lootlayoumanager.UpdateLootLayoutManager(DeltaTime, lootexplosions);
		for (int i = 0; i < lootexplosions.Count; i++)
		{
			lootexplosions[i].UpdateLootExplodeEffect(DeltaTime);
		}
	}

	public void UpdateGhostBank(float _deltaTime, Player _player)
	{
		if (ghostBankWindow != null)
		{
			ghostBankWindow.UpdateGhostBankWindow(_deltaTime, _player);
		}
	}

	public void DrawLootVaultManager(SpriteBatch pointspritebatch)
	{
		lootlayoumanager.DrawLootLayoutManager(pointspritebatch);
		for (int i = 0; i < lootexplosions.Count; i++)
		{
			lootexplosions[i].DrawLootExplodeEffect(pointspritebatch);
		}
		if (ghostBankWindow != null)
		{
			ghostBankWindow.DrawGhostBankWindow(pointspritebatch, Vector2.Zero);
		}
		if (lootVaultTutorialManager != null)
		{
			lootVaultTutorialManager.DrawLootVaultTutorialManager(pointspritebatch);
		}
	}
}

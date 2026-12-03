using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.UIComponents;

internal class TownUIManager
{
	private bool Active;

	private LerpHandler_Float lerper;

	private HacksilverAndLootBarDisplay lootdisplay;

	private bool IsOffScreen;

	private float Timer;

	internal static ShortCutmanager shortcuts;

	private QuickLinkManager quicklinkmanager;

	public TownUIManager(Player player)
	{
		Active = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 512f, 0f, 1f, ForceResetSpeed: true);
		if (player.stats.TotalRaidsAttempted > 0)
		{
			Active = true;
			lootdisplay = new HacksilverAndLootBarDisplay(player);
			if (!PierManager.ReturningFromRaid)
			{
				lerper.SetLerp(SetStartingSize: true, 512f, 512f, 1f, ForceResetSpeed: true);
				IsOffScreen = true;
			}
		}
		if (shortcuts == null)
		{
			shortcuts = new ShortCutmanager();
		}
		quicklinkmanager = new QuickLinkManager();
	}

	public void UpdateTownUIManager(ref float DeltaTime, Player player)
	{
		quicklinkmanager.UpdateQuickLinkManager(ref DeltaTime, player);
		shortcuts.UpdateShortCutmanager(player, DeltaTime, Vector2.Zero);
		if (!Active)
		{
			return;
		}
		Timer += DeltaTime;
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f)
		{
		}
		if ((menuStateManager.menustate == MenuState.Pier && !PierManager.ShowingPierFrechFromRaid) || menuStateManager.menustate == MenuState.Vault || OptionsManager.IsInSubMenu || menuStateManager.menustate == MenuState.CampFire || menuStateManager.menustate == MenuState.Mercenaries)
		{
			if (lerper.TargetValue != 512f)
			{
				lerper.SetLerp(SetStartingSize: false, 512f, 512f, 1f, ForceResetSpeed: true);
				IsOffScreen = true;
			}
		}
		else if (IsOffScreen && (menuStateManager.menustate == MenuState.BoatYard || menuStateManager.menustate == MenuState.Options || menuStateManager.menustate == MenuState.TownHub || (menuStateManager.menustate == MenuState.Pier && PierManager.ShowingPierFrechFromRaid)))
		{
			lerper.SetLerp(SetStartingSize: false, 512f, 0f, 1f, ForceResetSpeed: true);
			IsOffScreen = false;
		}
		if (menuStateManager.menustate != MenuState.Title)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			lootdisplay.UpdateHacksilverAndLootDisplay(player);
		}
	}

	public void DrawTownUIManager(SpriteBatch pointspritebatch)
	{
		quicklinkmanager.DrawQuickLinkManager(pointspritebatch);
		if (Active)
		{
			lootdisplay.DrawHacksilverAndLootDisplay(pointspritebatch, new Vector2(10f, 727f + lerper.Value));
		}
		shortcuts.DrawShortCutmanager(pointspritebatch, Vector2.Zero);
	}
}

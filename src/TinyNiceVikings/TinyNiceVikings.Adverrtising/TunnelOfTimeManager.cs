using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SpringAdvert;
using TinyNiceVikings.Adverrtising.StaminaRewardScreen;
using TinyNiceVikings.Adverrtising.TunelWorld;
using TinyNiceVikings.Adverrtising.TunnelOfTimeButtonManager;
using TinyNiceVikings.Adverrtising.UI;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.Adverrtising;

internal class TunnelOfTimeManager
{
	private float ScreenTimer;

	private bool Exiting;

	private static VideoPlayBackStateHandler videoplaybackmanager;

	private TunnelWorldManager tunnelworldmanager;

	private TunnelOfTimeButtons tunnelbuttons;

	private MessagePerson messageguy;

	private bool GachaViewIsActive;

	private TunnelOfTimeGachaManager gachaviewcontrolllllller;

	private StaminaRewardScreenManager staminarewardview;

	internal static bool CameFromMapScreen;

	private bool staminarewardviewactive;

	internal static ADVERTLOCATION location;

	private InternalLinksController internallinksManager;

	private bool BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap;

	private bool GoldMode;

	private LootCaveSpinBar spinbar;

	public TunnelOfTimeManager()
	{
		ShortCutmanager.EnteredTunnelOfTime();
		GoldMode = location == ADVERTLOCATION.LootCave;
		if (GoldMode)
		{
			spinbar = new LootCaveSpinBar(new Vector2(512f, 40f));
		}
		videoplaybackmanager = new VideoPlayBackStateHandler(location);
		internallinksManager = new InternalLinksController(CameFromMapScreen);
		BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap = false;
		tunnelbuttons = new TunnelOfTimeButtons(GoldMode);
		Game1.gamestate = GameState.Advertising;
		Game1.nextgamestate = GameState.Advertising;
		tunnelworldmanager = new TunnelWorldManager();
		messageguy = new MessagePerson(GoldMode);
	}

	public void UpdateTunnelOfTimeManager(float DeltaTime, Player player)
	{
		bool VideoComplete = false;
		if (!GoldMode)
		{
			VideoComplete = videoplaybackmanager.UpdateVideoPlayBackStateHandler(DeltaTime, player);
			internallinksManager.UpdateInternalLinksController(DeltaTime, ref VideoComplete, player);
		}
		if (VideoComplete)
		{
			messageguy.VideoComplete();
			if (AdvertManager.GetAdvertResult() == AdvertResult.CompletedSuccessfully)
			{
				if (CameFromMapScreen)
				{
					staminarewardviewactive = true;
					staminarewardview = new StaminaRewardScreenManager(player);
					if (player.stam.GetCurrentStamina(QuickGet: true) < player.stam.GetStamcap(QuickGet: true))
					{
						BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap = false;
					}
					else
					{
						BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap = true;
					}
				}
				else if (!CameFromMapScreen)
				{
					gachaviewcontrolllllller = new TunnelOfTimeGachaManager(player);
					GachaViewIsActive = true;
				}
			}
		}
		bool flag = false;
		if (GachaViewIsActive)
		{
			if (gachaviewcontrolllllller.UpdateTunnelOfTimeGachaManager(DeltaTime, player))
			{
				player.player.touchinput.ReleaseTapArray[0].X = -10000f;
				GachaViewIsActive = false;
				flag = true;
				if (TunnelOfTimeDesktopRules.IsRecharging(player))
				{
					messageguy.SayCaveIsRecharging();
				}
			}
		}
		else if (staminarewardviewactive && staminarewardview.UpdateStaminaRewardScreenManager(DeltaTime, player))
		{
			staminarewardviewactive = false;
			flag = true;
		}
		if (!flag)
		{
			flag = messageguy.UpdateMessagePerson(DeltaTime, player);
		}
		if (flag)
		{
			tunnelbuttons.BringBackOn();
		}
		tunnelworldmanager.UpdateTunnelWorldManager(DeltaTime);
		bool PressedBack = false;
		bool PressedPlay = false;
		if (!videoplaybackmanager.Active && !GachaViewIsActive)
		{
			tunnelbuttons.UpdateTunnelOfTimeButtons(player, ref PressedBack, ref PressedPlay, DeltaTime, internallinksManager.CanPlayInternalAdvert);
			if (BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap && CameFromMapScreen)
			{
				PressedPlay = false;
			}
			if (TunnelOfTimeDesktopRules.IsRecharging(player))
			{
				PressedPlay = false;
			}
		}
		if (PressedPlay)
		{
			if (GoldMode)
			{
				if (player.inventory.GetItemCount(LootType.Gold) >= TunnelOfTimeDesktopRules.SpinCostInGold && player.inventory.SpendGold(TunnelOfTimeDesktopRules.SpinCostInGold, player.pvp_ticketsystem, LocationOfSpend.None))
				{
					TunnelOfTimeDesktopRules.ConsumeSpin(player);
					gachaviewcontrolllllller = new TunnelOfTimeGachaManager(player);
					GachaViewIsActive = true;
					tunnelbuttons.LerpOff();
				}
			}
			else if (AdvertManager.ThereAreVideoAdsToShow())
			{
				videoplaybackmanager.ActivateVideoPlayBackStateHandler();
				tunnelbuttons.LerpOff();
			}
			else
			{
				internallinksManager.PlayAdvert();
				Game1.gamestate = GameState.CustomeAdvertsSetUp;
			}
		}
		if (spinbar != null)
		{
			spinbar.Update(DeltaTime, player);
		}
		ScreenTimer += DeltaTime;
		if (PressedBack && !Exiting)
		{
			Exiting = true;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.Menu;
			menuStateManager.menustate = MenuState.OptionsSetUp;
			if (CameFromMapScreen)
			{
				Game1.nextgamestate = GameState.Menu;
				menuStateManager.menustate = MenuState.MapView;
				CameFromMapScreen = false;
			}
		}
	}

	public void DrawTunnelOfTimeManager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(6), 4f, new Vector2(512f, 100f), Color.White, 1f, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		tunnelworldmanager.DarwTunnelWorldManager(pointspritebatch);
		if (!GachaViewIsActive)
		{
			messageguy.DrawMessagePerson(pointspritebatch);
		}
		if (spinbar != null)
		{
			spinbar.Draw(pointspritebatch);
		}
		bool isForINternalAdvert = internallinksManager.CanPlayInternalAdvert;
		if (CameFromMapScreen && BlockPlayButtonDueToComingFromMapScreenAndStaminaBeingAtCap)
		{
			isForINternalAdvert = false;
		}
		tunnelbuttons.DrawTunnelOfTimeButtons(pointspritebatch, isForINternalAdvert);
		if (GachaViewIsActive)
		{
			gachaviewcontrolllllller.DrawTunnelOfTimeGachaManager(pointspritebatch);
		}
		else if (staminarewardviewactive)
		{
			staminarewardview.DrawStaminaRewardScreenManager(pointspritebatch);
		}
		videoplaybackmanager.DrawVideoPlayBackStateHandler(pointspritebatch);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.TownMenu.MercenaryGacha.GachaDisplay;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.MercenaryGacha;

internal class MercenaryViewManager
{
	private MercenaryBoatManager boatmanager;

	private MercenaryArmy mercarmy;

	private MercenarySea sea;

	private Vector2 BoatOffset;

	private GashaponPanelManager gashaponmanager;

	private BlackHandGachaDisplayManager blackhandgacha;

	private bool ShowingGacha;

	private float Timer;

	private bool Exiting;

	private int ChainCount;

	private NewBlackHandManager revisedblackhand;

	public MercenaryViewManager(Player player)
	{
		ShortCutmanager.EnteredMercenaryView();
		ChainCount = 0;
		Exiting = false;
		ShowingGacha = false;
		sea = new MercenarySea();
		boatmanager = new MercenaryBoatManager();
		MenuCameraManager.SetCameraForMercenariesStart();
		mercarmy = new MercenaryArmy(player);
		BoatOffset = new Vector2(0f, -57f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (FlagSettings.UseNewGacha)
		{
			revisedblackhand = new NewBlackHandManager();
		}
		// Entering the ghost ship spends one appearance. Every path that opens
		// this view is gated on IsAvailable, so the counter cannot underflow.
		GhostMerchantDesktopRules.ConsumeAppearance(player);
		player.SaveThisPlayer();
	}

	public void UpdateMercenaryManager(float DeltaTime, Player player)
	{
		bool flag = false;
		if (FlagSettings.UseNewGacha)
		{
			flag = revisedblackhand.UpdatenewBlackHandManager(DeltaTime, player, boatmanager, mercarmy.TalkingIsDone, mercarmy);
			if (flag)
			{
				ShortCutmanager.CancelledRaid();
			}
		}
		mercarmy.UpdateMercenaryArmy(DeltaTime, boatmanager.boat.BoatPosition + BoatOffset, player);
		sea.UpdateMercenearySea(DeltaTime);
		boatmanager.UpdateMercenaryBoatManager(DeltaTime);
		if (!FlagSettings.UseNewGacha)
		{
			if (!ShowingGacha)
			{
				Timer += DeltaTime;
				if (((player.inputmap.BackTapped || player.player.touchinput.ReleaseTapArray[0].X > 0f) && Timer > 0.4f) || Timer > 5f)
				{
					ShowingGacha = true;
					gashaponmanager = new GashaponPanelManager(player, player.trophy_andworldprogress.GetHighestTownIndexEvereReached(getHighestTownFromAnyWaveForRelicDisplay: true, out var _), player.trophy_andworldprogress.trophiesandprogress_FullWave.Count);
					mercarmy.StopTalking(player);
				}
			}
			else
			{
				flag = gashaponmanager.UpdateGashaponPanelManager(DeltaTime, player);
			}
		}
		if (flag && !Exiting)
		{
			Exiting = true;
			player.annalyicsSaveFlags.ClickedBackButtonFromGachaTutorial();
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
		}
	}

	public void DrawMercenaryViewManager(SpriteBatch pointspritebatch)
	{
		sea.DrawMercenarySea(pointspritebatch);
		if (FlagSettings.UseNewGacha)
		{
			revisedblackhand.PreDrawBlackHandManager(pointspritebatch);
		}
		boatmanager.PreDrawMercenaryBoatManager(pointspritebatch);
		mercarmy.DrawMercenaryArmy(pointspritebatch, boatmanager.boat.BoatPosition + BoatOffset);
		boatmanager.DrawMercenaryBoatManager(pointspritebatch);
		mercarmy.PostDrawMercenaryArmy(pointspritebatch, boatmanager.boat.BoatPosition + BoatOffset);
		if (!FlagSettings.UseNewGacha)
		{
		}
		if (FlagSettings.UseNewGacha)
		{
			revisedblackhand.DrawnewBlackHandManager(pointspritebatch);
		}
	}
}

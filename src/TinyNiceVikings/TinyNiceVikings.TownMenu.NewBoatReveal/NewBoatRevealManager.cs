using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class NewBoatRevealManager
{
	internal static Vector3 LocationOfcameraBeforeShowingBoatReveal;

	internal static bool BoatSeatWasPurchased;

	internal static bool newBoatWasPurchased;

	internal static bool ResetCameraFromViewingNewBoat;

	private BoatHolder boatholder;

	public BoatRevealCharacterManager boatguy;

	private NewBoatHeadingManager headingmanager;

	private float StartBoatTransitionTimer;

	private BoatSeatRevealSequencer boatrevealsequencer;

	private NewBoatPurchasedSeqencer newboatrevealsequencer;

	private BoatCrewManager boatcrewmanager;

	public NewBoatRevealManager(Player player)
	{
		RevisedBYframemanager.HasBeenToRevealManager = true;
		player.SaveThisPlayer();
		ResetCameraFromViewingNewBoat = true;
		Game1.gamestate = GameState.BoatReveal;
		Game1.nextgamestate = GameState.BoatReveal;
		LocationOfcameraBeforeShowingBoatReveal = Sengine.WorldOriginandScale;
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		ExplodingCoinsManager.instance.CancelAll();
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		if (mostRecentlySelectedBoatData.SeatsBuilt == 1)
		{
			BoatSeatWasPurchased = false;
			newBoatWasPurchased = true;
		}
		else
		{
			newBoatWasPurchased = false;
			BoatSeatWasPurchased = true;
		}
		if (newBoatWasPurchased && MenuManager.worldmanager != null)
		{
			MenuManager.worldmanager.townarmy.ResetCrewToTown();
		}
		headingmanager = new NewBoatHeadingManager(BoatSeatWasPurchased, mostRecentlySelectedBoatData);
		boatholder = new BoatHolder(mostRecentlySelectedBoatData, newBoatWasPurchased, player);
		boatguy = new BoatRevealCharacterManager(newBoatWasPurchased, headingmanager.IsAtMaxSeats, player);
		float fullBoatLength = boatholder.Newboat.FullBoatLength;
		float val = 512f / fullBoatLength;
		val = Math.Min(1f, val);
		CameraManager.HardSetCameraPosition(new Vector3(screenOriginForThisScreenType.X + 150f + fullBoatLength * 0.5f, screenOriginForThisScreenType.Y, val));
		StartBoatTransitionTimer = 0f;
		boatrevealsequencer = new BoatSeatRevealSequencer();
		if (newBoatWasPurchased)
		{
			newboatrevealsequencer = new NewBoatPurchasedSeqencer();
			boatcrewmanager = new BoatCrewManager(boatholder.Oldboat, IsFisherMen: true);
		}
	}

	public void UpdateNewBoatRevealManager(float DeltaTime, Player player)
	{
		MenuManager.worldmanager.UpdateWorldManager(DeltaTime, player);
		if (!Game1.screenfade.FadeActive && boatguy.boatguy.SpeechIsComplete && (player.player.touchinput.MultiTouchTapArray[0].X > 0f || player.inputmap.BackTapped))
		{
			player.inputmap.ConsumBackButton();
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.Menu;
		}
		bool StartFadeNow = false;
		bool ThrowNewBoatNow = false;
		bool DoCameraZoomOutNow = false;
		bool StartTalkingNow = false;
		bool StartArmyRunningNow = false;
		bool StartFishermenSailingNow = false;
		if (BoatSeatWasPurchased)
		{
			boatrevealsequencer.UpdateBoatSeatRevealSequencer(DeltaTime, out StartFadeNow, boatholder.FadeAlpha == 1f, out ThrowNewBoatNow, out DoCameraZoomOutNow, out StartTalkingNow);
		}
		else
		{
			newboatrevealsequencer.UpdateNewBoatPurchasedSeqencer(DeltaTime, out StartArmyRunningNow, boatcrewmanager.ArmyIsAllInBoat, out StartFishermenSailingNow, out ThrowNewBoatNow, out DoCameraZoomOutNow, out StartTalkingNow);
			if (StartArmyRunningNow)
			{
				boatcrewmanager.Activate();
			}
			if (StartFishermenSailingNow)
			{
				boatholder.SailAway();
			}
		}
		bool flag = boatguy.UpdateBoatRevealCharacterManager(DeltaTime, player, StartTalkingNow);
		if (DoCameraZoomOutNow)
		{
			CameraManager.SetCameraPositionWithLerp(new Vector3(Sengine.WorldOriginandScale.X, Sengine.WorldOriginandScale.Y, 1f), 0.5f);
		}
		StartBoatTransitionTimer += DeltaTime;
		boatholder.UpdateBoatHolder(DeltaTime, boatguy.boatguy.BoatYardmanz.vLocation == boatguy.boatguy.BoatYardmanz.TargetLocation && StartBoatTransitionTimer > 1.3f, StartFadeNow, ThrowNewBoatNow);
		headingmanager.UpdateNewBoatHeadingManager(DeltaTime);
		if (newBoatWasPurchased)
		{
			boatcrewmanager.UpdateBoatCrewManager(DeltaTime, boatholder.Oldboat.BoatPosition);
		}
	}

	public void DrawNewBoatRevealManager(SpriteBatch pointspritebatch)
	{
		MenuManager.worldmanager.DrawWorldManager(pointspritebatch, Vector2.Zero);
		headingmanager.DrawNewBoatHeadingManager(pointspritebatch);
		boatholder.PreDrawBoatHolder(pointspritebatch);
		if (newBoatWasPurchased)
		{
			boatcrewmanager.DrawBoatCrewManager(pointspritebatch);
		}
		boatholder.DrawBoatHolder(pointspritebatch);
		boatguy.DrawBoatRevealCharacterManager(pointspritebatch);
	}
}

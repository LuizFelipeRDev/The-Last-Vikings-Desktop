using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen;
using TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand;

internal class NewBlackHandManager
{
	private BlackHandButtonManager buttonmanager;

	private PremiumCurrencyDisplayManager premiumdisplay;

	private BarryTheBoatVomitController vomitcontroller;

	private VomitBallManager vomitballs;

	private BlackHandGacha blackhandgacha;

	private bool ShowingGacha;

	private bool FadingToShowGacha;

	private ScreenFade screendfade;

	private GachaRevealManager gachareveal;

	private bool WaitingToReset;

	private bool WillAutoVomit;

	internal static bool ForceActivateBackButtonForTutorial = false;

	private BarrysSTuffManager barrysstuffmanager;

	private bool VomitIsActive;

	private bool SpeedUpIsGo;

	public NewBlackHandManager()
	{
		buttonmanager = new BlackHandButtonManager();
		vomitcontroller = new BarryTheBoatVomitController();
		vomitballs = new VomitBallManager();
		blackhandgacha = new BlackHandGacha();
		screendfade = new ScreenFade(Game1.WHitePixelRect);
		WaitingToReset = false;
		WillAutoVomit = false;
		premiumdisplay = new PremiumCurrencyDisplayManager();
		VomitIsActive = false;
		SpeedUpIsGo = false;
	}

	public bool UpdatenewBlackHandManager(float DeltaTime, Player player, MercenaryBoatManager boatmanager, bool mercarmyTalkingIsDone, MercenaryArmy mercarmy)
	{
		if (barrysstuffmanager != null)
		{
			if (barrysstuffmanager.UpdateBarrysSTuffManager(DeltaTime, player))
			{
				barrysstuffmanager = null;
			}
			return false;
		}
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowBarry)
		{
			if (!SpeedUpIsGo && VomitIsActive && player.player.touchinput.MultiTouchTapArray[0].X > 0f)
			{
				SpeedUpIsGo = true;
			}
			if (SpeedUpIsGo)
			{
				if (VomitIsActive)
				{
					DeltaTime *= 25f;
				}
				else
				{
					SpeedUpIsGo = false;
				}
			}
		}
		screendfade.UpdateScreenFade(DeltaTime);
		if (WaitingToReset && screendfade.FadeToBlackComplete)
		{
			screendfade.BeginFade(FadeToBlack: false);
			DoNewScreen();
		}
		bool flag = buttonmanager.UpdateBlackHandButtonManager(DeltaTime, player);
		if (flag && !screendfade.FadeActive && !vomitballs.GettingReadyToBuy)
		{
			premiumdisplay.Exit();
		}
		else
		{
			flag = false;
		}
		if (vomitcontroller.UpdateBarryTheBoatVomitController(ref DeltaTime, boatmanager, mercarmyTalkingIsDone, player, mercarmy, WillAutoVomit, ref VomitIsActive))
		{
			premiumdisplay.Activate();
			if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowBarry)
			{
				buttonmanager.Activate();
			}
			blackhandgacha.SetUpANewGacha(player);
			vomitballs.StartVomit(boatmanager.boat.BoatPosition + new Vector2(-32f, -124f) * boatmanager.boat.boatpieces[0].scale, blackhandgacha, player, mercarmy.TalkIndexForTutorial);
		}
		if (ForceActivateBackButtonForTutorial)
		{
			ForceActivateBackButtonForTutorial = false;
			buttonmanager.Activate();
		}
		if (vomitballs.updateVomitBallManager(DeltaTime, player, mercarmy.TalkIndexForTutorial, ref VomitIsActive, ref barrysstuffmanager))
		{
			FadingToShowGacha = true;
			screendfade.BeginFade(FadeToBlack: true);
		}
		if (FadingToShowGacha && !ShowingGacha && screendfade.FadeToBlackComplete)
		{
			ShowingGacha = true;
			gachareveal = new GachaRevealManager(blackhandgacha.gachapairs[vomitballs.SelectedGacha], player, _WillUseLerper: false, 0f, GachaLocation.BarryTheGhostShip);
			screendfade.BeginFade(FadeToBlack: false);
		}
		if (ShowingGacha && gachareveal.UpdateGachaRevealManager(DeltaTime, player))
		{
			WaitingToReset = true;
			screendfade.BeginFade(FadeToBlack: true);
		}
		premiumdisplay.UpdatePremiumCurrencyDisplayManager(DeltaTime, player, Vector2.Zero);
		return flag;
	}

	private void DoNewScreen()
	{
		buttonmanager = new BlackHandButtonManager();
		vomitcontroller = new BarryTheBoatVomitController();
		vomitballs = new VomitBallManager();
		blackhandgacha = new BlackHandGacha();
		WaitingToReset = false;
		ShowingGacha = false;
		FadingToShowGacha = false;
		WillAutoVomit = true;
		premiumdisplay = new PremiumCurrencyDisplayManager();
	}

	public void PreDrawBlackHandManager(SpriteBatch pointspritebatch)
	{
		vomitballs.PreDrawVomitBallManager(pointspritebatch);
		vomitcontroller.DrawBarryTheBoatVomitController(pointspritebatch);
	}

	public void DrawnewBlackHandManager(SpriteBatch pointspritebatch)
	{
		vomitballs.DrawVomitBallManager(pointspritebatch);
		buttonmanager.DrawBlackHandButtonManager(pointspritebatch);
		premiumdisplay.DrawPremiumCurrencyDisplayManager(pointspritebatch);
		if (ShowingGacha)
		{
			gachareveal.DrawGachaRevealManager(pointspritebatch);
		}
		screendfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		if (barrysstuffmanager != null)
		{
			barrysstuffmanager.DrawBarrysSTuffManager(pointspritebatch);
		}
	}
}

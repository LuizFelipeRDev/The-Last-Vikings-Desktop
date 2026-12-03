using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls.VomitBallButtons;
using TinyNiceVikings.TownMenu.NewBoatReveal;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls;

internal class VomitBall : GameObject
{
	private DualSinOscillator waterwobler;

	private ChestWaterRings chestwatermanager;

	public VomitBallLerper vomitballlerper;

	private DualSinOscillator oscilator;

	private ChestWaterRings chestwater;

	private float TargetScale;

	private VomitBallButtonManager vomitballbttonmanager;

	private BoatDropSplash mySplash;

	public GachaPair gacha;

	private bool CanSplash;

	private bool DontSplashTwice;

	private int LocalHS;

	private bool BlockTapAndMainDisplay;

	private static TapReminder tapreminder;

	private float TapTimer;

	private bool DrawTap;

	private NumberObfiscatorV1 Cost;

	public VomitBall(int TotalBalls, int ThisBall, Vector2 ShipFaceInWorldSpace, GachaPair _gacha, Player player)
	{
		DrawTap = false;
		LocalHS = player.inventory.Gipc();
		gacha = _gacha;
		chestwater = new ChestWaterRings();
		vLocation = ShipFaceInWorldSpace;
		waterwobler = new DualSinOscillator(0.8f, 0.2f);
		scale = 0.2f;
		TargetScale = 3f;
		DrawRect = ChestData.GetChectRectangle(gacha, IsWhite: false, IsSmallRect: false, IsFloatingChest: true);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height - 2;
		vomitballlerper = new VomitBallLerper(ShipFaceInWorldSpace, new Vector2(ShipFaceInWorldSpace.X + (float)(350 * (ThisBall + 1) - 220), 30f));
		oscilator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 1f, SceneData.PixelScale * 1f);
		vomitballbttonmanager = new VomitBallButtonManager(gacha, player);
		mySplash = new BoatDropSplash();
		CanSplash = false;
		DontSplashTwice = true;
		mySplash.IsAnimating = false;
		BlockTapAndMainDisplay = false;
		Cost = new NumberObfiscatorV1(Game1.Rnd);
		Cost.ForceSetNewValue(Game1.Rnd, EconomyData.GetCostForBlackHand(_gacha.GetGachaType()));
	}

	public void SetForTutorial(bool DeactivateRatherThanAddTapHint = true, bool DeactivateTutorial = false)
	{
		if (DeactivateRatherThanAddTapHint)
		{
			BlockTapAndMainDisplay = true;
		}
		else
		{
			DrawTap = true;
			tapreminder = new TapReminder();
			TapTimer = 1.8f;
		}
		if (DeactivateTutorial)
		{
			DrawTap = false;
			BlockTapAndMainDisplay = false;
		}
	}

	public int GetHackSIlverCost()
	{
		bool VallidationSucceeded = false;
		int num = Cost.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded || num < 30)
		{
			throw new Exception("SOMEONE IS HACKING THE GAME IN THE VOMITBALL");
		}
		return num;
	}

	public void CancelThisEntry(bool Instant = true)
	{
		vomitballbttonmanager.CancelThisEntry(Instant);
	}

	public bool UpdateVomitBall(float DeltaTime, Player player, ref bool SomethingHasBeenPressed, out bool PressedINfo)
	{
		PressedINfo = false;
		if (LocalHS != player.inventory.Gipc())
		{
			LocalHS = player.inventory.Gipc();
			vomitballbttonmanager.CheckCost(gacha, player);
		}
		if (mySplash != null)
		{
			mySplash.UpdateBoatDropSplash(DeltaTime);
		}
		if (mySplash.AnimationFinished)
		{
			mySplash.fAlpha = 0f;
		}
		if (scale < TargetScale)
		{
			scale += DeltaTime * 3f;
			if (scale > TargetScale)
			{
				scale = TargetScale;
			}
		}
		if (vomitballlerper.IsActive)
		{
			vomitballlerper.UpdateVomitBallLerper(DeltaTime);
			vLocation = vomitballlerper.CurrentPosition;
			if (!vomitballlerper.IsActive)
			{
				vomitballbttonmanager.ActivateButton();
				DrawRect.Height -= 2;
				CanSplash = true;
				if (!mySplash.IsAnimating)
				{
					mySplash.IsAnimating = true;
					SoundEffectsManager.PlaySpecificSound(SoundEffectType.BigSplashAtBarry);
				}
			}
		}
		else
		{
			oscilator.UpdateDualSinOscillator(DeltaTime);
			chestwater.UpdateChestWaterRings(DeltaTime);
		}
		bool flag = vomitballbttonmanager.UpdateVomitBallButtonManager(DeltaTime, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation), player, ref SomethingHasBeenPressed, BlockTapAndMainDisplay, out PressedINfo);
		if (BlockTapAndMainDisplay)
		{
			flag = false;
			PressedINfo = false;
		}
		else if (DrawTap)
		{
			TapTimer -= DeltaTime;
			if (flag)
			{
				DrawTap = false;
			}
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, new Vector2(860f, 200f));
		}
		return flag;
	}

	public void PreDrawVomitBall(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + oscilator.CurrentOffset, scale, 0f);
		chestwater.DrawChestWaterRings(pointspritebatch, vLocation);
	}

	public void DrawVomitBall(SpriteBatch pointspritebatch)
	{
		if (!BlockTapAndMainDisplay)
		{
			vomitballbttonmanager.DrawVomitBallButtonManager(pointspritebatch, RenderMath.TranslateWorldSpaceToScreenSpace(vLocation));
			if (DrawTap && TapTimer < 0f)
			{
				tapreminder.DrawTapReminder(pointspritebatch);
			}
		}
		if (mySplash != null && CanSplash)
		{
			mySplash.DrawChestDropSplash(pointspritebatch, vLocation);
		}
	}
}

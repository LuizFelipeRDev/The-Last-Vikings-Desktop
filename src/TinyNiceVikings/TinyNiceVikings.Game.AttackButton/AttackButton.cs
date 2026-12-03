using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Lerp;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Game.Tutorial.TeachShooting;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.AttackButton;

internal class AttackButton : GameObject
{
	private GameObject NumberFrame;

	private Vector2 NumberFrameVScale;

	internal static Vector2 FireButtonPosition = new Vector2(100f, 550f);

	private static int ExtraCollisionBufforForButtonTouch = 80;

	private Rectangle BaseRect;

	private Rectangle BaseRectPressed;

	private Rectangle BaseNoAmmoRect;

	private Rectangle BaseNoAmmoRectPressed;

	public NumberLerp numberlerp;

	private float FlashTimer;

	private GameObject TextColour;

	private static float DefaultButtonFlashTime = 0.1f;

	internal static bool UsingFireButton_AutoFireDisabled = false;

	private float AutoFireRateOfFire;

	private float AutoFireCoolDownTimer;

	private int MaxAmmoForBoat;

	public AttackButton(Player player)
	{
		TargetCalculator.SOmethingCanBeHitWithAProjectile = false;
		AutoFireRateOfFire = Balancing.DelaultRateOfFire;
		BaseRect = new Rectangle(0, 738, 35, 35);
		BaseRectPressed = new Rectangle(36, 738, 35, 35);
		BaseNoAmmoRect = new Rectangle(72, 738, 35, 35);
		BaseNoAmmoRectPressed = new Rectangle(72, 738, 35, 35);
		BaseRect = new Rectangle(0, 288, 35, 35);
		BaseRectPressed = new Rectangle(36, 288, 35, 35);
		BaseNoAmmoRect = new Rectangle(72, 288, 35, 35);
		BaseNoAmmoRectPressed = new Rectangle(72, 288, 35, 35);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation = FireButtonPosition;
		TextColour = new GameObject();
		TextColour.SetAllColours(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		numberlerp = new NumberLerp();
		int StartingAmmo = 0;
		MaxAmmoForBoat = 0;
		BoatData.GetStartingAmmoAndMaxAmmoForBoaty(mostRecentlySelectedBoatData.ThisBoatType, ref StartingAmmo, ref MaxAmmoForBoat);
		if (HeroActiveSpecialsData.MoreStartingAmmo > 0)
		{
			StartingAmmo += HeroActiveSpecialsData.MoreStartingAmmo;
			TextColour.SetAllColours(ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
		}
		numberlerp.SetBasicNumberAndTarget(StartingAmmo, 0.2f);
		if (HeroActiveSpecialsData.AutoFireIsActive)
		{
			BaseRect = new Rectangle(108, 738, 35, 35);
			BaseRectPressed = new Rectangle(101, 866, 35, 35);
			BaseNoAmmoRect = new Rectangle(137, 866, 35, 35);
			BaseNoAmmoRectPressed = new Rectangle(137, 866, 35, 35);
			DrawRect = BaseRect;
		}
		NumberFrame = new GameObject();
		NumberFrame.DrawRect = Game1.WHitePixelRect;
		NumberFrame.SetDrawOriginToCentre();
		NumberFrame.SetAlpha(0.5f);
		NumberFrame.SetAllColours(0f, 0f, 0f);
		NumberFrameVScale = new Vector2(55f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		if (player.stats.IsUsingAutoFire && RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
		{
			UsingFireButton_AutoFireDisabled = false;
			DrawRect = new Rectangle(0, 738, 35, 35);
			BaseRect = DrawRect;
			BaseRectPressed = new Rectangle(101, 866, 35, 35);
		}
		else
		{
			UsingFireButton_AutoFireDisabled = true;
		}
	}

	public bool UpdateAttackButton(TouchInput touchinput, float DeltaTime, int NewAmmoGot, InputMap inputmap, bool ForcePurpleBecauseOfAmmoBonusFromHeroSkillForDeathOfViking, Player player)
	{
		if (NewAmmoGot > 0 && HeroActiveSpecialsData.AmmunitionCollectionIncreasedByX != 0)
		{
			NewAmmoGot += HeroActiveSpecialsData.AmmunitionCollectionIncreasedByX;
		}
		bool result = false;
		if (NewAmmoGot > 0)
		{
			if (numberlerp.CurrentTargetValue_DoNotDraw <= 0)
			{
				DrawRect = BaseRect;
			}
			int num = MaxAmmoForBoat;
			if (HeroActiveSpecialsData.MoreAmmoCapacity > 0)
			{
				num += HeroActiveSpecialsData.MoreAmmoCapacity;
			}
			NewAmmoGot = Math.Min(num - numberlerp.CurrentTargetValue_DoNotDraw, NewAmmoGot);
			numberlerp.AddOrRemoveValue(NewAmmoGot);
			if (numberlerp.CurrentTargetValue_DoNotDraw > MaxAmmoForBoat || ForcePurpleBecauseOfAmmoBonusFromHeroSkillForDeathOfViking)
			{
				TextColour.SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
			}
			else
			{
				TextColour.SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
			}
			if (HeroActiveSpecialsData.AmmunitionCollectionIncreasedByX != 0)
			{
				TextColour.SetColours(TargetColoursOnly: false, 1.5f, ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z, TextColour.fTargetRed, TextColour.fTargetGreen, TextColour.fTargetBlue);
			}
			if (numberlerp.CurrentTargetValue_DoNotDraw >= MaxAmmoForBoat)
			{
				NumberFrame.SetColours(TargetColoursOnly: true, 0.1f, 0f, 0f, 0f, 0f, 0.5f, 0f);
				NumberFrame.SetAlpha(AlphaTargetOnly: true, 0.2f, 0.5f, 1f);
			}
		}
		numberlerp.UpdateNumberLerp(DeltaTime);
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < touchinput.MultiTouchTapArray.Length; i++)
		{
			if (touchinput.MultiTouchTapArray[i].X >= 0f)
			{
				bool flag3 = false;
				if (touchinput.MultiTouchTapArray[i].X < 400f && touchinput.MultiTouchTapArray[i].Y > 300f)
				{
					flag3 = true;
				}
				if (flag3)
				{
					flag = true;
					flag2 = true;
				}
			}
		}
		for (int j = 0; j < touchinput.MultiTouchTouchLocations.Length; j++)
		{
			if (touchinput.MultiTouchTouchLocations[j].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width + ExtraCollisionBufforForButtonTouch, DrawRect.Height + ExtraCollisionBufforForButtonTouch, touchinput.MultiTouchTouchLocations[j]))
			{
				flag2 = true;
			}
		}
		bool flag4 = false;
		if (!UsingFireButton_AutoFireDisabled || HeroActiveSpecialsData.AutoFireIsActive)
		{
			if (AutoFireCoolDownTimer > 0f)
			{
				AutoFireCoolDownTimer -= DeltaTime;
			}
			else if (TargetCalculator.SOmethingCanBeHitWithAProjectile || TargetCalculator.HasEnemiesToTarget)
			{
				flag = true;
				flag4 = true;
				if (HeroActiveSpecialsData.AutoFireIsActive)
				{
					AutoFireCoolDownTimer = HeroActiveSpecialsData.AutoFireRateOfFire;
				}
				else
				{
					AutoFireCoolDownTimer = AutoFireRateOfFire;
				}
			}
		}
		if (inputmap.FireWeapon)
		{
			flag = true;
		}
		if (flag)
		{
			FlashTimer = DefaultButtonFlashTime;
			if (numberlerp.CurrentTargetValue_DoNotDraw > 0 || TeachShootingManager.AllowFiring)
			{
				if (TeachShootingManager.AllowFiring)
				{
					TeachShootingManager.FireNow = true;
					if (numberlerp.CurrentTargetValue_DoNotDraw <= 0)
					{
						numberlerp.AddOrRemoveValue(1);
					}
				}
				result = true;
				bool flag5 = true;
				if (HeroActiveSpecialsData.PercentChanceAmmunitionWontBeSpentWhenFiring > 0 && Game1.Rnd.Next(0, 100) < HeroActiveSpecialsData.PercentChanceAmmunitionWontBeSpentWhenFiring)
				{
					flag5 = false;
					TextColour.SetColours(TargetColoursOnly: false, 1.5f, ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z, TextColour.fTargetRed, TextColour.fTargetGreen, TextColour.fTargetBlue);
					BaseRectPressed = new Rectangle(101, 866, 35, 35);
				}
				if (flag5)
				{
					BaseRectPressed = new Rectangle(36, 288, 35, 35);
					numberlerp.AddOrRemoveValue(-1);
					if ((HeroActiveSpecialsData.MoreAmmoCapacity > 0 || HeroActiveSpecialsData.MoreStartingAmmo > 0) && numberlerp.CurrentTargetValue_DoNotDraw <= MaxAmmoForBoat)
					{
						TextColour.fTargetRed = ColourData.BrightGoldTextColour.X;
						TextColour.fTargetGreen = ColourData.BrightGoldTextColour.Y;
						TextColour.fTargetBlue = ColourData.BrightGoldTextColour.Z;
					}
					NumberFrame.SetColours(TargetColoursOnly: true, 0.1f, 0f, 0f, 0f, 0f, 0f, 0f);
					NumberFrame.SetAlpha(AlphaTargetOnly: true, 0.2f, 0.5f, 0.5f);
				}
				DrawRect = BaseRectPressed;
			}
			if (numberlerp.CurrentTargetValue_DoNotDraw <= 0)
			{
				if (!flag4)
				{
					Gpgs_Weapons.PlayerFiredShot(HadAmmo: false);
				}
				if (!GameTutorialManager.PlayerHasLearnedToFire && RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
				{
					if (player.stats.IsNewTutorialShown(NEWTUTORIALS.SeaBattle_ShownHowToUseAmmoAmmo))
					{
						GameTutorialManager.PlayerHasLearnedToFire = true;
					}
					else if (player.livestats.PlayerHasReloadedThisManyTimes > 3)
					{
						player.stats.SetNewTutorialsShown(NEWTUTORIALS.SeaBattle_ShownHowToUseAmmoAmmo);
					}
					else if (!TownAttackIconManager.SaviourForceTownSelectNow)
					{
						numberlerp.CurrentTransitioningValue = 0f;
						player.stats.SetNewTutorialsShown(NEWTUTORIALS.SeaBattle_ShownHowToUseAmmoAmmo);
						GameTutorialChecker.GameTutorialState = GameTutorialState.TeachReloading;
						GameTutorialManager.ForceNew = true;
						GameTutorialChecker.TutorialIsActive = true;
					}
				}
				TextColour.SetColours(TargetColoursOnly: true, 0.1f, 0f, 0f, 0f, 1f, 0f, 0f);
				DrawRect = BaseNoAmmoRectPressed;
			}
			else if (!flag4)
			{
				Gpgs_Weapons.PlayerFiredShot(HadAmmo: true);
			}
			NumberFrame.UpdateColours(DeltaTime);
		}
		if (FlashTimer > 0f && !flag2)
		{
			if (!flag2)
			{
				FlashTimer -= DeltaTime;
			}
			if (FlashTimer <= 0f)
			{
				if (numberlerp.CurrentTargetValue_DoNotDraw > 0)
				{
					DrawRect = BaseRect;
				}
				else
				{
					DrawRect = BaseNoAmmoRect;
				}
			}
		}
		NumberFrame.UpdateColours(DeltaTime);
		return result;
	}

	public void DrawAttackButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!UsingFireButton_AutoFireDisabled)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			NumberFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation + new Vector2(0f, 0f * Sengine.ScreenRatioUpwardsMultiplier.Y), new Vector2(100f, 40f));
			Color red = Color.Red;
			TextFunctions.DrawJustifiedText("x" + (int)numberlerp.CurrentTransitioningValue, 4f, Offset + vLocation + new Vector2(0f, 2f * Sengine.ScreenRatioUpwardsMultiplier.Y), TextColour.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
		else
		{
			NumberFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation + new Vector2(0f, -65f * Sengine.ScreenRatioUpwardsMultiplier.Y), NumberFrameVScale);
			Draw(pointspritebatch, AssetContainer.UISheet, Offset);
			Color red2 = Color.Red;
			TextFunctions.DrawJustifiedText("x" + (int)numberlerp.CurrentTransitioningValue, 4f, Offset + vLocation + new Vector2(0f, -65f * Sengine.ScreenRatioUpwardsMultiplier.Y), TextColour.GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}

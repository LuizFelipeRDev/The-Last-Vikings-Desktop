using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.Hero;

internal class HeroManager
{
	private GameObject MicroTextFrame;

	public ButtonType LastButtonPressed;

	public Character herocharacter;

	internal static bool HeroIsOnTheLeftOfTheAI;

	internal static HeroButtonManager herobuttonmanager;

	private bool DoTeleport;

	private bool IsInvisibleBecauseIsInBoat;

	private UITextButton Raidbtn;

	private Texture2D texturetodrawherowith;

	private readonly Player playerReference;

	private int heroCharacterIndex = -1;

	private bool heroCharacterIsEvolved;

	public HeroManager(Player player)
	{
		playerReference = player;
		MicroTextFrame = new GameObject();
		MicroTextFrame.vLocation = new Vector2(120f, Sengine.ReferenceScreenRes.Y - 138f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		MicroTextFrame.DrawRect = new Rectangle(39, 111, 19, 12);
		MicroTextFrame.scale = 5f;
		MicroTextFrame.SetAllColours(ColourData.MainGreen);
		MicroTextFrame.SetDrawOriginToCentre();
		MicroTextFrame.SetAlpha(0f);
		string text = Localization.GetText(2612);
		TownMenuTutorialChecker.CheckForBarryReveal(player);
		Raidbtn = new UITextButton(text);
		Raidbtn.vLocation = new Vector2(150f, 675f);
		IsInvisibleBecauseIsInBoat = false;
		LastButtonPressed = ButtonType.None;
		RefreshHeroCharacter();
		DoTeleport = false;
		herobuttonmanager = new HeroButtonManager();
	}

	public void SetNewLocation(MenuState previousLocation, MenuState newlocation, Player player)
	{
		RefreshHeroCharacter();
		herocharacter.StopTalkingAndCloseTextBox(instantClose: true);
		herobuttonmanager.textboxbuttonmanager.WaitingToActivateText = false;
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(newlocation);
		herocharacter.TargetLocation = screenOriginForThisScreenType;
		herocharacter.TargetLocation.Y = 0f;
		herocharacter.WalkSpeed = 500f;
		herocharacter.frameRateMultiplier = 40f;
		DoTeleport = true;
		HeroIsOnTheLeftOfTheAI = true;
		bool flag = false;
		if (MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions)
		{
			if (MenuPositionHandler.LastMenuPosition_WhenShortCutSelected > screenOriginForThisScreenType.X)
			{
				flag = true;
			}
			MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions = false;
		}
		if (newlocation != MenuState.Pier)
		{
			IsInvisibleBecauseIsInBoat = false;
		}
		switch (newlocation)
		{
		case MenuState.CampFire:
			if (previousLocation == MenuState.BoatYard || flag)
			{
				HeroIsOnTheLeftOfTheAI = false;
				herocharacter.TargetLocation.X += 100f;
			}
			else if (previousLocation == MenuState.Title || flag)
			{
				HeroIsOnTheLeftOfTheAI = false;
				herocharacter.vLocation.X -= 90f;
				herocharacter.TargetLocation.X -= 70f;
			}
			else
			{
				herocharacter.TargetLocation.X -= 50f;
			}
			break;
		case MenuState.Pier:
			herocharacter.TargetLocation.X -= 450f;
			HeroIsOnTheLeftOfTheAI = true;
			break;
		case MenuState.PierAfterReturnFromBattle_UsedForSettingHeroLocationOnly:
			herocharacter.TargetLocation.X -= 450f;
			herocharacter.vLocation.X = herocharacter.TargetLocation.X - 100f;
			HeroIsOnTheLeftOfTheAI = false;
			break;
		case MenuState.BoatYard:
			if (previousLocation == MenuState.Pier || flag)
			{
				HeroIsOnTheLeftOfTheAI = false;
				herocharacter.TargetLocation.X += 230f;
			}
			else
			{
				herocharacter.TargetLocation.X -= 240f;
			}
			break;
		case MenuState.TownHub:
			if (previousLocation == MenuState.CampFire || flag)
			{
				HeroIsOnTheLeftOfTheAI = false;
				herocharacter.TargetLocation.X -= 30f;
			}
			break;
		case MenuState.Options:
			if (previousLocation == MenuState.TownHub || flag)
			{
				HeroIsOnTheLeftOfTheAI = false;
				herocharacter.TargetLocation.X += 250f;
			}
			else
			{
				herocharacter.TargetLocation.X += 20f;
			}
			break;
		case MenuState.Vault:
			herocharacter.TargetLocation.X -= 350f;
			break;
		}
		herobuttonmanager.SetNewPlace(newlocation, herocharacter, player, HeroIsOnTheLeftOfTheAI);
	}

	public void StopTalking()
	{
		herobuttonmanager.StopTalking(herocharacter);
	}

	public void EnterShop()
	{
		herobuttonmanager.EnterShop(herocharacter);
		ShortCutmanager.EnterShop();
	}

	public void ExitShop()
	{
		RefreshHeroCharacter();
		herobuttonmanager.ExitShop(herocharacter);
		ShortCutmanager.ExitShop();
	}

	private void RefreshHeroCharacter()
	{
		int heroIndex = playerReference.herostatusinfo.PrimarySelectedHeroID;
		if (heroIndex < 0 || heroIndex >= playerReference.herostatusinfo.herostatuses.Length)
		{
			heroIndex = 0;
		}
		bool isEvolved = playerReference.herostatusinfo.herostatuses[heroIndex].GetEvolutionLevel() == 1;
		if (herocharacter != null && heroIndex == heroCharacterIndex && isEvolved == heroCharacterIsEvolved)
		{
			return;
		}
		Vector2 location = herocharacter?.vLocation ?? Vector2.Zero;
		Vector2 targetLocation = herocharacter?.TargetLocation ?? Vector2.Zero;
		float walkSpeed = herocharacter?.WalkSpeed ?? 150f;
		float frameRateMultiplier = herocharacter?.frameRateMultiplier ?? 0.5f;
		heroCharacterIndex = heroIndex;
		heroCharacterIsEvolved = isEvolved;
		herocharacter = new Character(HeroData.GetHeroPortraitRectangle((HEROTYPE)heroIndex, ref texturetodrawherowith, isEvolved), Game1.Rnd, SceneData.PixelScale, walkSpeed, frameRateMultiplier);
		herocharacter.WillWorldOffsetDraw = true;
		herocharacter.vLocation = location;
		herocharacter.TargetLocation = targetLocation;
		if (herobuttonmanager != null)
		{
			// The old character (and its speech bubble) is gone, so the button manager
			// must not keep waiting on it until a new bubble is set up.
			herobuttonmanager.textboxbuttonmanager.IsWaitingForInput = false;
		}
	}

	public void StopUsingButtonTextAndSayOtherText(string NewText)
	{
		herocharacter.StopTalkingAndCloseTextBox(instantClose: true);
		herobuttonmanager.SetAsNonButton(herocharacter);
		herocharacter.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, NewText, "XXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void HeroBoardedBoat(bool IsOnBoard)
	{
		IsInvisibleBecauseIsInBoat = IsOnBoard;
		MicroTextFrame.SetAlpha(0f);
		herocharacter.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void UpdateHeroManager(float DeltaTime, Player player)
	{
		LastButtonPressed = ButtonType.None;
		herocharacter.UpdateCharacter(DeltaTime);
		ButtonType buttonType = herobuttonmanager.UpdateTextBoxButtonManager(herocharacter, DeltaTime, player);
		if (buttonType != ButtonType.None)
		{
			LastButtonPressed = buttonType;
			if (IsInvisibleBecauseIsInBoat && buttonType == ButtonType.Yes)
			{
				herocharacter.StopTalkingAndCloseTextBox(instantClose: true);
			}
		}
		if (DoTeleport && Sengine.TargetWorldOriginandScale.X == Sengine.WorldOriginandScale.X)
		{
			DoTeleport = false;
			if (herocharacter.TargetLocation.X > herocharacter.vLocation.X)
			{
				Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(Vector2.Zero);
				if (vector.X > herocharacter.vLocation.X && vector.X < herocharacter.TargetLocation.X)
				{
					herocharacter.vLocation.X = vector.X - (float)herocharacter.DrawRect.Width * herocharacter.scale * Sengine.WorldOriginandScale.Z;
				}
			}
			else
			{
				Vector2 vector2 = RenderMath.TranslateScreenSpaceToWorldSpace(Sengine.ReferenceScreenRes);
				if (vector2.X < herocharacter.vLocation.X && vector2.X > herocharacter.TargetLocation.X)
				{
					herocharacter.vLocation.X = vector2.X + (float)herocharacter.DrawRect.Width * herocharacter.scale * Sengine.WorldOriginandScale.Z;
				}
			}
		}
		if (!IsInvisibleBecauseIsInBoat || menuStateManager.menustate != MenuState.Pier || herocharacter.DoNotUpdateTextBox || herocharacter.personalTextBox == null)
		{
			return;
		}
		if (herocharacter.personalTextBox.textbox.VerticalScale > 0f)
		{
			if (MicroTextFrame.fTargetAlpha != 1f)
			{
				MicroTextFrame.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 1f);
			}
			MicroTextFrame.ColourCycle(0.5f, 1f, 1f, 1f, 0.5f, 1f, 0.2f);
			MicroTextFrame.UpdateColours(DeltaTime);
		}
		else if (MicroTextFrame.fTargetAlpha != 0f)
		{
			MicroTextFrame.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		}
		MicroTextFrame.UpdateColours(DeltaTime);
	}

	public void DrawHeroManager(SpriteBatch pointspritebatch)
	{
		if (!IsInvisibleBecauseIsInBoat)
		{
			herocharacter.DrawCharacter(pointspritebatch, texturetodrawherowith, Vector2.Zero);
			herobuttonmanager.DrawTextButtonManagerExtras(pointspritebatch);
		}
		else if (MicroTextFrame.fAlpha > 0f && menuStateManager.menustate == MenuState.Pier)
		{
			MicroTextFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet2, Vector2.Zero);
			TextFunctions.DrawJustifiedText(Localization.GetText(1494), 4f, new Vector2(120f, MicroTextFrame.vLocation.Y), Color.Black, MicroTextFrame.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
		}
	}
}

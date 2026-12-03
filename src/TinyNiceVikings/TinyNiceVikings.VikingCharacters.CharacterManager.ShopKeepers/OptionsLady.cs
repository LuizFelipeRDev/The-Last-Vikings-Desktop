using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Options.owls;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters.VillagePeople;
using TinyNiceVikings.VikingCharacters.VillagePeople.Options;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

internal class OptionsLady
{
	private Character OptionsLadyz;

	private SpeechDirection speechdirection;

	private readonly Vector2 flyUpPosition = new Vector2(-3300f, -1020f);

	internal static Rectangle baseFlyingRect = new Rectangle(370, 830, 52, 40);

	private Vector2 flyOffset;

	private OptionsLadyFlyingManager flyingManager;

	private bool doFlyUp;

	private bool doLand;

	private OwlButtonType subScreenTapped;

	public OptionsLady(Player player)
	{
		OptionsLadyz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.OptionsLady), Game1.Rnd, SceneData.PixelScale, 150f, 2f);
		OptionsLadyz.WillWorldOffsetDraw = true;
		string optionsLadyIntroText = OptionsLadyIntroText.GetOptionsLadyIntroText(player);
		OptionsLadyz.vLocation = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Options);
		speechdirection = SpeechDirection.RIGHT;
		int num = Game1.Rnd.Next(-200, -160);
		OptionsLadyz.vLocation.X += 120f;
		if (WorldCharacterManager.previousLocation == MenuState.TownHub)
		{
			num = -num;
			OptionsLadyz.vLocation.X -= 60f;
		}
		else
		{
			OptionsLadyz.vLocation.X += 60f;
		}
		OptionsLadyz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, optionsLadyIntroText, "XXXXXXXXXXXXXXXXXXX");
		OptionsLadyz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		OptionsLadyz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		OptionsLadyz.vLocation.Y = 0f;
		OptionsLadyz.TargetLocation = OptionsLadyz.vLocation;
		if (Math.Abs(num) > 50)
		{
			OptionsLadyz.vLocation.X -= num;
		}
		flyingManager = new OptionsLadyFlyingManager();
		flyOffset = Vector2.Zero;
	}

	public void KillSpeech()
	{
		OptionsLadyz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void FlyIntoSky(OwlButtonType subScreenType)
	{
		KillSpeech();
		doFlyUp = true;
		subScreenTapped = subScreenType;
	}

	public void FlyBackDown()
	{
		doLand = true;
		flyingManager.Land();
		KillSpeech();
	}

	private void SwitchToFlyingState()
	{
		flyingManager.FlyUp(flyUpPosition, OptionsLadyz.vLocation);
		Vector2 vLocation = OptionsLadyz.vLocation;
		OptionsLadyz = new Character(baseFlyingRect, Game1.Rnd, SceneData.PixelScale, 150f, 1f, _WorldOffsetDraw: true, 4, (float)Game1.Rnd.Next(1, 2) * 0.1f);
		OptionsLadyz.vLocation = (OptionsLadyz.TargetLocation = vLocation);
		OptionsLadyz.FacingRightMultiplier = 1f;
		OptionsLadyz.forceAnimation = true;
	}

	private void SwitchToWalkingState()
	{
		Vector2 vLocation = OptionsLadyz.vLocation;
		OptionsLadyz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.OptionsLady), Game1.Rnd, SceneData.PixelScale, 150f, 2f, _WorldOffsetDraw: true);
		OptionsLadyz.vLocation = (OptionsLadyz.TargetLocation = vLocation);
	}

	public void UpdateOptionsLady(float DeltaTime, Player player)
	{
		flyOffset = flyingManager.UpdateFlyingManager(DeltaTime, out var StartFlightSopeechNow);
		if (doFlyUp && Sengine.WorldOriginandScale.Y < -700f)
		{
			SwitchToFlyingState();
			doFlyUp = false;
		}
		else if (doLand && flyOffset.Y > -250f)
		{
			doLand = false;
			SwitchToWalkingState();
			subScreenTapped = OwlButtonType.None;
		}
		if (StartFlightSopeechNow)
		{
			string optionsLadyStringForSubScreen = OptionsLadySubScreenText.GetOptionsLadyStringForSubScreen(subScreenTapped);
			OptionsLadyz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, optionsLadyStringForSubScreen, "XXXXXXXXXXXXXXXXXXX");
		}
		else if (flyingManager.flyState == VALKYRIE_FLY_STATE.LANDED)
		{
			string optionsLadyIntroText = OptionsLadyIntroText.GetOptionsLadyIntroText(player);
			OptionsLadyz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, optionsLadyIntroText, "XXXXXXXXXXXXXXXXXXX");
		}
		OptionsLadyz.UpdateCharacter(DeltaTime);
	}

	public void DrawOptionsLady(SpriteBatch pointspritebatch)
	{
		OptionsLadyz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, flyOffset);
	}
}

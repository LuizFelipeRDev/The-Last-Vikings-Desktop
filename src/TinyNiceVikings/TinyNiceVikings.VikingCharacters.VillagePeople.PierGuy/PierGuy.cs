using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

internal class PierGuy
{
	public Character PierGuymanz;

	internal static bool StopTalkingNow;

	internal static bool BlockTalking;

	public PierGuy(Player player)
	{
		TownMenuTutorialChecker.CheckTutorialBeforeSpawningPierGuyText(player);
		StopTalkingNow = false;
		PierGuymanz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.PierGuy_Y), Game1.Rnd, SceneData.PixelScale, 150f, 3f);
		PierGuymanz.WillWorldOffsetDraw = true;
		string textToSay = PierGuyIntroText.GetTextForBoatIntro(player);
		if (player.stats.TotalRaidsAttempted == 0)
		{
			textToSay = PierGuyIntroText.FirstText();
		}
		if (player.stats.TotalRaidsAttempted == 1 && player.boatdatamanager.playerboatdata[0].SeatsBuilt == 1)
		{
			textToSay = PierGuyIntroText.BuildSeatText();
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			textToSay = PierGuyIntroText.MerchantText();
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
		{
			textToSay = PierGuyIntroText.LandBattleIntro();
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.IntroduceColoPostRaidForFirstTime)
		{
			textToSay = PierGuyIntroText.IntroduceColoPostRaid();
		}
		SpeechDirection speechDirection = SpeechDirection.LEFT;
		string stringLength = "XXXXXXXXXXXXXXXXXXX";
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			stringLength = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		}
		PierGuymanz.SayThis(AssetContainer.RevisedPixelFont, speechDirection, AssetContainer.TextBoxTextSize, textToSay, stringLength);
		PierGuymanz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		PierGuymanz.vLocation = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.Pier);
		PierGuymanz.vLocation.X += 20f;
		PierGuymanz.vLocation.Y = 0f;
		PierGuymanz.TargetLocation = PierGuymanz.vLocation;
		int value = Game1.Rnd.Next(80, 150);
		if (Math.Abs(value) > 50)
		{
			PierGuymanz.vLocation.X += 50f;
		}
	}

	public void KillSpeech()
	{
		PierGuymanz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void UpdatePierGuy(float DeltaTime, Player player)
	{
		if (!BlockTalking)
		{
			PierGuymanz.UpdateCharacter(DeltaTime);
		}
		if (StopTalkingNow)
		{
			PierGuymanz.StopTalkingAndCloseTextBox(instantClose: true);
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon || TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f && PierGuymanz.IsSpeaking)
		{
			PierGuymanz.personalTextBox.textbox.AutoCompleteParagraph();
		}
	}

	public void DrawPierGuy(SpriteBatch pointspritebatch)
	{
		PierGuymanz.DoNotUpdateTextBox = BlockTalking;
		PierGuymanz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
	}
}

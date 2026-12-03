using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople;
using TinyNiceVikings.VikingCharacters.VillagePeople.RecruitGuy;

namespace TinyNiceVikings.VikingCharacters.VikingCharacters.CharacterManager.ShopKeepers;

internal class RecruitGuy
{
	public Character RecruitGuymanz;

	private SpeechDirection speechdirection;

	private static int TutorialCounter = 0;

	public RecruitGuy(bool StoreIsOpen)
	{
		RecruitGuymanz = new Character(VillagePeopleData.GetVillagePeopleRectum(VillagePeoplePerson.WeaponsAndRecruitmentGuy_C), Game1.Rnd, SceneData.PixelScale, 150f, 3f);
		RecruitGuymanz.WillWorldOffsetDraw = true;
		RecruitGuymanz.vLocation = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.TownHub);
		string textToSay = RecruitGuyIntroText.GetMainIntroText();
		if (!StoreIsOpen)
		{
			textToSay = RecruitGuyIntroText.getRecruitmentStoreClosedText();
		}
		speechdirection = SpeechDirection.LEFT;
		RecruitGuymanz.vLocation.X -= 200f;
		int num = Game1.Rnd.Next(-250, -50);
		if (MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions && MenuPositionHandler.LastMenuPosition_WhenShortCutSelected < RecruitGuymanz.vLocation.X)
		{
			WorldCharacterManager.previousLocation = MenuState.Options;
			MenuPositionHandler.UseSHortCutPositionToSetUpHeroPositions = false;
		}
		RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, speechdirection, AssetContainer.TextBoxTextSize, textToSay, "XXXXXXXXXXXXXXXXX");
		RecruitGuymanz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		RecruitGuymanz.personalTextBox.textbox.paragraph.textframe.SetAlpha(AlphaTargetOnly: false, 0f, VillagePeopleData.TextBoxAlpha, VillagePeopleData.TextBoxAlpha);
		RecruitGuymanz.vLocation.Y = 0f;
		RecruitGuymanz.TargetLocation = RecruitGuymanz.vLocation;
		if (Math.Abs(num) > 50)
		{
			RecruitGuymanz.vLocation.X += num;
		}
	}

	public void KillSpeech()
	{
		RecruitGuymanz.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void ExitShop()
	{
		if (TownMenuTutorialChecker.WeaponEquipTutorialJustDone)
		{
			TownMenuTutorialChecker.WeaponEquipTutorialJustDone = false;
			RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, RecruitGuyIntroText.getRecruitmentStoreJustEquipedFirstWeapon(), "XXXXXXXXXXXXXXXXXXX");
		}
	}

	public void EnterShop()
	{
		RecruitGuymanz.StopTalkingAndCloseTextBox(instantClose: true);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon)
		{
			RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, RecruitGuyIntroText.GetTextForEquipWeaponTutorial(TutorialCounter), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
			TutorialCounter++;
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, RecruitGuyIntroText.GetTextForEquipHeroTortial(TutorialCounter), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
			TutorialCounter++;
		}
	}

	public void DoHeroHintnextLine(ref int Index, ref bool ThisWasLastEntry, Player player, bool IsHeroScreen)
	{
		string text = " ";
		text = (IsHeroScreen ? RecruitGuyHintText.GetHeroHintText(ref Index, player, ref ThisWasLastEntry) : RecruitGuyHintText.GetWeapjnsHintText(ref Index, ref ThisWasLastEntry));
		RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
	}

	public void UpdateRecruitGuy(float DeltaTime, Player player)
	{
		RecruitGuymanz.UpdateCharacter(DeltaTime);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipWeapon)
		{
			bool flag = false;
			for (int i = 0; i < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; i++)
			{
				if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[i].X > -1)
				{
					flag = true;
				}
			}
			if (flag)
			{
				RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, RecruitGuyIntroText.GetTextForEquipWeaponTutorial(TutorialCounter), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
				TutorialCounter++;
				TownTutorialManager.DeactivateTutorial();
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipFirstWeapon);
			}
		}
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle && player.herostatusinfo.PrimarySelectedHeroID != 0)
		{
			RecruitGuymanz.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, RecruitGuyIntroText.GetTextForEquipHeroTortial(TutorialCounter), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
			TutorialCounter++;
			TownTutorialManager.DeactivateTutorial();
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipHeroSewyn);
		}
	}

	public void DrawRecruitGuy(SpriteBatch pointspritebatch)
	{
		RecruitGuymanz.DrawCharacter(pointspritebatch, AssetContainer.PeopleSheet, Vector2.Zero);
	}
}

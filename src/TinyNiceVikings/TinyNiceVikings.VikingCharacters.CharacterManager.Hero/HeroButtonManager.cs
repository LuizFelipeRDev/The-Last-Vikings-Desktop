using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.Hero;

internal class HeroButtonManager
{
	internal static bool ForceRaidButton = false;

	public TextBoxButtonManager textboxbuttonmanager;

	public HeroButtonManager()
	{
		textboxbuttonmanager = new TextBoxButtonManager();
	}

	public ButtonType UpdateTextBoxButtonManager(Character character, float DeltaTime, Player player)
	{
		if (ForceRaidButton)
		{
			SetNewPlace(menuStateManager.menustate, character, player, SpeechBubbleForAiOnLeft: false);
			ForceRaidButton = false;
		}
		return textboxbuttonmanager.UpdateButton(player.player.touchinput, character, DeltaTime);
	}

	public void SetAsNonButton(Character character)
	{
		textboxbuttonmanager.SetAsNonButton(character);
	}

	public void SetNewPlace(MenuState menustate, Character character, Player player, bool SpeechBubbleForAiOnLeft)
	{
		if (menustate == MenuState.PierAfterReturnFromBattle_UsedForSettingHeroLocationOnly)
		{
			menustate = MenuState.Pier;
		}
		CheckButtonBlocks(player);
		textboxbuttonmanager.TapperActive = false;
		bool addTapReminder = false;
		if (player.stats.TotalRaidsAttempted == 0)
		{
			addTapReminder = true;
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop && menuStateManager.menustate == MenuState.BoatYard)
		{
			addTapReminder = true;
		}
		if (GameFlags.GetBlockDialogueButtons())
		{
			character.StopTalkingAndCloseTextBox(instantClose: true);
			return;
		}
		switch (menustate)
		{
		case MenuState.Pier:
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.Yes, SpeechBubbleForAiOnLeft, addTapReminder);
			break;
		case MenuState.BoatYard:
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.Yes, SpeechBubbleForAiOnLeft, addTapReminder);
			break;
		case MenuState.TownHub:
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.Yes, SpeechBubbleForAiOnLeft);
			break;
		default:
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.None);
			break;
		}
	}

	public void ExitShop(Character character)
	{
		if (GameFlags.GetBlockDialogueButtons())
		{
			character.StopTalkingAndCloseTextBox(instantClose: true);
		}
		else
		{
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.Yes, OnLeft: false, AddTapReminder: false, ResetDirection: false);
		}
	}

	public void StopTalking(Character character)
	{
		character.StopTalkingAndCloseTextBox(instantClose: true);
	}

	public void EnterShop(Character character)
	{
		if (GameFlags.GetBlockDialogueButtons())
		{
			character.StopTalkingAndCloseTextBox(instantClose: true);
		}
		else
		{
			textboxbuttonmanager.SetUpNewButton(character, ButtonType.Done);
		}
	}

	internal static void CheckButtonBlocks(Player player)
	{
		if (player.stats.TotalRaidsAttempted == 0L && menuStateManager.menustate != MenuState.Pier)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (player.stats.TotalRaidsAttempted == 1 && (menuStateManager.menustate == MenuState.Pier || menuStateManager.menustate == MenuState.ReturnFromRaid) && player.boatdatamanager.playerboatdata[0].SeatsBuilt == 1)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (player.stats.TotalRaidsAttempted <= 1 && menuStateManager.menustate == MenuState.TownHub)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (player.stats.TotalRaidsAttempted == 2 && !player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipFirstWeapon))
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroduceBarry) && !player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipHeroSewyn) && player.herostatusinfo.herostatuses[1].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.IntroduceColoPostRaidForFirstTime)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.RateGame)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
		else
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: false);
		}
	}

	public void DrawTextButtonManagerExtras(SpriteBatch pointspritebatch)
	{
		textboxbuttonmanager.DrawButtonEtras(pointspritebatch);
	}
}

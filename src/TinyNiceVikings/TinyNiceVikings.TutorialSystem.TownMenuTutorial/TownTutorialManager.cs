using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.VikingCharacters.CharacterManager.Hero;
using TinyNiceVikings.VikingCharacters.VillagePeople;
using TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class TownTutorialManager
{
	internal static ActiveTownTutorial activetowntutorial = ActiveTownTutorial.None;

	private TutorialGuyManager tutorialguy;

	private int ThisSHot;

	private TutorialCue[] CueSheet;

	private ExtraRenderableStuff extrarenderables;

	private bool ContinueToDrawThis;

	private bool ContinueToUpdateThis;

	private bool BlockInput;

	internal static bool MerchantTutorialFlag = false;

	internal static bool ExtraRenderablesFlag = false;

	public TownTutorialManager()
	{
		if (activetowntutorial != ActiveTownTutorial.None)
		{
			if (activetowntutorial == ActiveTownTutorial.CancelTutorial)
			{
				ContinueToUpdateThis = false;
				ContinueToDrawThis = false;
				activetowntutorial = ActiveTownTutorial.None;
				return;
			}
			if (activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
			{
				extrarenderables = new ExtraRenderableStuff();
				return;
			}
			if (activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
			{
				extrarenderables = new ExtraRenderableStuff();
				ExtraRenderableStuff.BlockUpdateOnSwiper = true;
				return;
			}
			tutorialguy = new TutorialGuyManager();
			ContinueToUpdateThis = true;
			ContinueToDrawThis = true;
			CueSheet = TownMenuTutorialData.GetTutorialText(activetowntutorial);
			ThisSHot = 0;
			SetShot();
			BlockInput = true;
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
			extrarenderables = new ExtraRenderableStuff();
		}
	}

	internal static void DeactivateTutorial(Player player = null)
	{
		bool flag = false;
		if (activetowntutorial == ActiveTownTutorial.EquipWeapon)
		{
			PierGuy.StopTalkingNow = false;
			QuickLinkPlusButton.BlockQuickLinks = false;
			ShortCutmanager.EndedTutorial();
		}
		else if (activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
		{
			player.annalyicsSaveFlags.TappedBuyBoatSeat();
			activetowntutorial = ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat;
			ExtraRenderablesFlag = true;
			flag = true;
		}
		if (activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: false);
			PierGuy.StopTalkingNow = false;
			QuickLinkPlusButton.BlockQuickLinks = false;
			ShortCutmanager.EndedTutorial();
		}
		else if (activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
		{
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle);
		}
		else if (activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			QuickLinkPlusButton.BlockQuickLinks = false;
			ShortCutmanager.EndedTutorial();
		}
		else if (activetowntutorial == ActiveTownTutorial.ShowBarry)
		{
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_IntroduceBarry);
			QuickLinkPlusButton.BlockQuickLinks = false;
			ShortCutmanager.EndedTutorial();
		}
		else if (activetowntutorial == ActiveTownTutorial.IntroduceColoPostRaidForFirstTime)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: false);
			ExtraRenderableStuff.BlockUpdateOnSwiper = false;
		}
		else if (activetowntutorial != ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat && activetowntutorial == ActiveTownTutorial.RateGame)
		{
			GameFlags.SetBlockDialogueButtons(SetToThis: false);
			QuickLinkPlusButton.BlockQuickLinks = false;
			MenuPositionHandler.BlockMenuDrag = false;
			HeroButtonManager.ForceRaidButton = true;
		}
		if (!flag)
		{
			activetowntutorial = ActiveTownTutorial.None;
		}
	}

	private void SetShot()
	{
		if (ThisSHot >= CueSheet.Length)
		{
			if (activetowntutorial == ActiveTownTutorial.Introduction)
			{
				ContinueToUpdateThis = true;
				BlockInput = false;
				ContinueToDrawThis = true;
			}
			else
			{
				ContinueToUpdateThis = false;
				ContinueToDrawThis = false;
			}
			activetowntutorial = ActiveTownTutorial.None;
		}
		else if (CueSheet[ThisSHot].vikingvillageperson == VillagePeoplePerson.TutorialGuy)
		{
			tutorialguy.SetSpeech(CueSheet[ThisSHot]);
			ThisSHot++;
			if (extrarenderables != null)
			{
				extrarenderables.NewShot(ThisSHot);
			}
		}
	}

	public void UpdateTownTutorialManager(float DeltaTime, TouchInput touchinput, Player player)
	{
		if (activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
		{
			extrarenderables.UpdateExtraRenderableStuff(DeltaTime, player);
		}
		else if (activetowntutorial == ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat)
		{
			if (BoatYardManager.OverlayIsActive)
			{
				ExtraRenderablesFlag = true;
			}
			else if (ExtraRenderablesFlag)
			{
				extrarenderables = new ExtraRenderableStuff();
				ExtraRenderablesFlag = false;
			}
			extrarenderables.UpdateExtraRenderableStuff(DeltaTime, player);
		}
		else if (activetowntutorial == ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
		{
			UpdateEquipHero();
		}
		else if (activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			extrarenderables.UpdateExtraRenderableStuff(DeltaTime, player);
			if (menuStateManager.menustate == MenuState.Pier)
			{
				ExtraRenderableStuff.BlockUpdateOnSwiper = false;
			}
		}
		else if (activetowntutorial == ActiveTownTutorial.IntroduceColoPostRaidForFirstTime && menuStateManager.menustate == MenuState.Pier && touchinput.ReleaseTapArray[0].X >= 0f)
		{
			DeactivateTutorial();
		}
		if (!ContinueToUpdateThis)
		{
			return;
		}
		extrarenderables.UpdateExtraRenderableStuff(DeltaTime, player);
		if (touchinput.MultiTouchTapArray[0].X >= 0f && CueSheet[ThisSHot - 1].vikingvillageperson == VillagePeoplePerson.TutorialGuy && !tutorialguy.IsWaitingToSpeak)
		{
			if (tutorialguy.character.personalTextBox.textbox.paragraph.ParagraphIsComplete)
			{
				if (activetowntutorial != ActiveTownTutorial.None)
				{
					SetShot();
				}
			}
			else
			{
				tutorialguy.character.personalTextBox.textbox.paragraph.linemaker.UpdateLineMaker(100f);
			}
		}
		tutorialguy.UpdateTutorialGuyManager(DeltaTime);
	}

	private void UpdateEquipHero()
	{
		if (menuStateManager.menustate == MenuState.Pier && !ShortCutmanager.ShortCutsActive)
		{
			ShortCutmanager.NewHero = true;
			ShortCutmanager.TryToActivateShortcuts = true;
		}
	}

	public void DrawTownTutorialManager(SpriteBatch pointspritebatch)
	{
		if (ContinueToDrawThis)
		{
			tutorialguy.DrawTutorialGuyManager(pointspritebatch);
			extrarenderables.DrawExtraRenderableStuff(pointspritebatch);
		}
		if (activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop || activetowntutorial == ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat)
		{
			extrarenderables.DrawExtraRenderableStuff(pointspritebatch);
		}
		else if (activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			extrarenderables.DrawExtraRenderableStuff(pointspritebatch);
		}
	}
}

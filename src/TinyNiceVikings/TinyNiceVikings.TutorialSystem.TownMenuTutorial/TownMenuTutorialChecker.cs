using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TownMenu.QuickLinkMenu;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class TownMenuTutorialChecker
{
	internal static bool WeaponEquipTutorialJustDone = false;

	internal static bool CheckForTutorial(MenuState menustate, Player player)
	{
		bool result = false;
		if (FlagSettings.SkipTutorial)
		{
			PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
			if (mostRecentlySelectedBoatData.SeatsBuilt < 1)
			{
				TryToBuySeat.TryToBuySeatNow(player, BoatType.BasicStartingBoat);
			}
			if (player.stats.TotalRaidsAttempted < 2)
			{
				player.stats.TotalRaidsAttempted = 2L;
			}
		}
		else if (player.stats.TutorialProgress == 0 && menuStateManager.menustate == MenuState.CampFire)
		{
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.Introduction;
			ShortCutmanager.StartedTutorial();
			result = true;
			player.stats.TutorialProgress++;
		}
		else if (player.stats.TutorialProgress == 1 && menuStateManager.menustate != MenuState.CampFire)
		{
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.CancelTutorial;
			player.annalyicsSaveFlags.SwipedToPier();
			result = true;
			player.stats.TutorialProgress++;
			ShortCutmanager.StartedTutorial();
		}
		else if (player.stats.TutorialProgress >= 2 && player.stats.TotalSeatsPurchased == 0 && player.stats.TotalRaidsAttempted > 0)
		{
			ShortCutmanager.StartedTutorial();
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.ShowHintAboveBoatShop;
			result = true;
			player.stats.TutorialProgress++;
			if (player.stats.TutorialProgress > 3)
			{
				player.stats.TutorialProgress = 3;
			}
		}
		return result;
	}

	internal static void CheckTutorialBeforeSpawningPierGuyText(Player player)
	{
		if ((!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle) || !player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipHeroSewyn)) && player.herostatusinfo.herostatuses[70].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipHeroSewyn);
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle);
		}
		if ((!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle) || !player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipHeroSewyn)) && player.herostatusinfo.herostatuses[70].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipHeroSewyn);
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle);
		}
		if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipFirstWeapon))
		{
			bool flag = false;
			if (player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred != null)
			{
				for (int i = 0; i < player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred.Count; i++)
				{
					if (player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[i] > -1)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				for (int j = 0; j < player.inventory.weaponsInventory.WeaponInventoryStatus.Length; j++)
				{
					if (player.inventory.weaponsInventory.WeaponInventoryStatus[j].NumberHeldInReserve > 0)
					{
						flag = true;
					}
				}
			}
			for (int k = 0; k < player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes.Count; k++)
			{
				if (player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes[k].X > -1)
				{
					flag = false;
					player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipFirstWeapon);
				}
			}
			if (flag)
			{
				ShortCutmanager.NewWeapon = true;
				TownTutorialManager.activetowntutorial = ActiveTownTutorial.EquipWeapon;
				QuickLinkPlusButton.BlockQuickLinks = true;
				GameFlags.SetBlockDialogueButtons(SetToThis: true);
				ShortCutmanager.TryToActivateShortcuts = true;
				WeaponEquipTutorialJustDone = true;
			}
		}
		else if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle) && player.trophy_andworldprogress.IsLandBattleAvailableInFirstFiveStates())
		{
			ShortCutmanager.StartedTutorial();
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.GoToFirstLandBattle;
		}
		else if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_ShownMerchentGuy) && player.stats.TotalRaidsAttempted > 3)
		{
			if (player.stats.TotalRaidsAttempted > 20)
			{
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_ShownMerchentGuy);
				return;
			}
			ShortCutmanager.StartedTutorial();
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.ShowMerchantForFirstTime;
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
			ShortCutmanager.StartedTutorial();
			QuickLinkPlusButton.BlockQuickLinks = false;
			Game1.BlockTownMessages = true;
		}
		else if (player.stats.MariaTreasureTaken == 1 && !player.stats.IsNewTutorialShown(NEWTUTORIALS.HasIntroducedColoAfterMeetingForFirstTime))
		{
			ShortCutmanager.StartedTutorial();
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.IntroduceColoPostRaidForFirstTime;
			ExtraRenderableStuff.BlockUpdateOnSwiper = true;
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.HasIntroducedColoAfterMeetingForFirstTime);
		}
	}

	internal static void CheckForBarryReveal(Player player)
	{
		if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_IntroduceBarry))
		{
			if (player.stats.TotalRaidsAttempted > 2)
			{
				TownTutorialManager.activetowntutorial = ActiveTownTutorial.ShowBarry;
				QuickLinkPlusButton.BlockQuickLinks = true;
				// The first visit needs a charge even on saves that have not
				// earned one yet; do not stack charges on repeated checks.
				GhostMerchantDesktopRules.EnsureTutorialAppearance(player);
				if (player.inventory.Gipc() < 350)
				{
					player.inventory.Gipc(350, PCSource.StartOfGame);
				}
			}
		}
		else if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipHeroSewyn))
		{
			if (player.stats.TotalRaidsAttempted > 2)
			{
				TownTutorialManager.activetowntutorial = ActiveTownTutorial.EquipHero_Seqyn_SeaBattle;
				GameFlags.SetBlockDialogueButtons(SetToThis: true);
				QuickLinkPlusButton.BlockQuickLinks = true;
			}
		}
		else if (!player.stats.IsNewTutorialShown(NEWTUTORIALS.HasSuggestedRateOurGame) && player.stats.TotalRaidsAttempted > 7)
		{
			TownTutorialManager.activetowntutorial = ActiveTownTutorial.RateGame;
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
			QuickLinkPlusButton.BlockQuickLinks = true;
			MenuPositionHandler.BlockMenuDrag = true;
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.HasSuggestedRateOurGame);
			GameFlags.SetBlockDialogueButtons(SetToThis: true);
		}
	}

	internal static void CheckForPopUpTutorial(Player player)
	{
		bool flag = false;
		if (!flag && GaneOverHandler.PlayerLostSinglePlayerGame && player.stats.RelicsLostToOdin == 1 && player.livestats.JustLostTrophyToOdin && !player.livestats.HasShownOdinTakeRelic)
		{
			player.livestats.JustLostTrophyToOdin = false;
			flag = true;
			List<string> list = new List<string>();
			list.Add(Localization.GetText(2181));
			list.Add(Localization.GetText(2182));
			list.Add(Localization.GetText(2183));
			MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, Localization.GetText(2184));
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
		if (!flag && player.boatdatamanager.GetMostRecentlySelectedBoatData().ThisBoatType == BoatType.BasicStartingBoat && !player.livestats.HasShownBuyBoat)
		{
			player.livestats.HasShownBuyBoat = true;
			EconomyData.pricecheck.CanPlayerAffordNextBoatSeat_AndIsThereOneToBuy(player, out var NewBoatCanBePurchased, out var _);
			if (NewBoatCanBePurchased)
			{
				flag = true;
				List<string> list2 = new List<string>();
				list2.Add(Localization.GetText(2185));
				list2.Add(Localization.GetText(2186));
				list2.Add(Localization.GetText(2187));
				MessageBase_GeneralAnnouncement messageToAdd2 = new MessageBase_GeneralAnnouncement(list2, Localization.GetText(2188));
				PendingMessages.AddNewmessage(messageToAdd2, player);
			}
		}
		if (!flag && player.stats.TotalWeaponsMergedSuccessfully < 1)
		{
			int LowestLevelToBeUpgraded = -1;
			if (player.inventory.weaponsInventory.GetNumberOfWeaponsThatCanBeUpgraded(out LowestLevelToBeUpgraded) > 0 && !player.livestats.HasShownForgeReminder && WeaponMergePercentages.GetCostForThisPercent(20, LowestLevelToBeUpgraded) <= player.inventory.GetItemCount(LootType.Gold))
			{
				player.livestats.HasShownForgeReminder = true;
				flag = true;
				List<string> list3 = new List<string>();
				list3.Add(Localization.GetText(2189));
				list3.Add(Localization.GetText(2190));
				MessageBase_GeneralAnnouncement messageToAdd3 = new MessageBase_GeneralAnnouncement(list3, Localization.GetText(2191));
				PendingMessages.AddNewmessage(messageToAdd3, player);
			}
		}
		if (!flag && player.inventory.weaponsInventory.GetNumberOfEquippedWeapons() < 3 && player.inventory.weaponsInventory.GetNumberOfUniqueWeaponsInReserve(ExcludeEquipped: true) > 0)
		{
			if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipWeapon && TownTutorialManager.activetowntutorial != ActiveTownTutorial.EquipHero_Seqyn_SeaBattle)
			{
				if (!player.livestats.HasShownUnassignedWeaponsReminder)
				{
					player.livestats.HasShownUnassignedWeaponsReminder = true;
					flag = true;
					List<string> list4 = new List<string>();
					list4.Add(Localization.GetText(2192));
					list4.Add(Localization.GetText(2193));
					MessageBase_GeneralAnnouncement messageToAdd4 = new MessageBase_GeneralAnnouncement(list4, Localization.GetText(2194));
					PendingMessages.AddNewmessage(messageToAdd4, player);
				}
			}
			else
			{
				GameFlags.SetBlockDialogueButtons(SetToThis: true);
			}
		}
		if (!flag && player.stats.TotalTimesHeroLevelledUp == 0 && player.herostatusinfo.hasHeroThatCanLevelUp() > 0 && player.inventory.GetItemCount(LootType.Gold) >= Game1.levelupcosts.GetCostForLevel(1) && !player.livestats.HasShownHeroreadyToAscend)
		{
			player.livestats.HasShownHeroreadyToAscend = true;
			flag = true;
			List<string> list5 = new List<string>();
			list5.Add(Localization.GetText(2195));
			list5.Add(Localization.GetText(2196));
			list5.Add(Localization.GetText(2197));
			MessageBase_GeneralAnnouncement messageToAdd5 = new MessageBase_GeneralAnnouncement(list5, Localization.GetText(2198));
			PendingMessages.AddNewmessage(messageToAdd5, player);
		}
	}
}

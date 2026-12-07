using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.UIComponents;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.ShortCuts;

internal class ShortCutmanager
{
	private static LerpHandler_Float lerper;

	private static LerpHandler_Float ExtraLerperForOptions = new LerpHandler_Float();

	internal static bool TryToActivateShortcuts;

	internal static bool ShortCutsActive;

	private List<ShorCutIcon> shortcuticons;

	private Vector2 BarOffset;

	internal static SHORTCUT lastshortcutpressed = SHORTCUT.None;

	internal static bool BuySeat;

	internal static bool BuyBoat;

	internal static bool NewWeapon;

	internal static bool UpgradeWeapon;

	internal static bool WeaponFix;

	internal static bool NewHero;

	internal static bool UpgradeHero;

	internal static bool IAP_Sale;

	internal static bool TunnelOfTime;

	internal static bool Nomad_HasBuyerPack;

	internal static bool Nomad_HasGift;

	internal static bool Nomad_HasMonsterBox;

	internal static bool DailyCheckIn;

	internal static bool NeedToBuyRecruits;

	internal static bool LastGame_CouldBuySeat;

	internal static bool LastGame_CouldBuyBoat;

	internal static int LastGame_CouldUpgradeThisManyHeroes;

	internal static bool IsInShop;

	internal static bool IsInRaidScreen;

	internal static bool IsInTutorial;

	private static bool ResetIcons;

	internal static bool IsInOptions;

	internal static bool IsInGhostVault;

	internal static bool RegenerateButtons = false;

	internal static bool LastIAPCheckStatus = false;

	private int Added;

	internal static bool TappedPetSHop;

	internal static void ResetFlags()
	{
		Game1.BlockTownMessages = false;
		BuySeat = false;
		BuyBoat = false;
		NewWeapon = false;
		UpgradeWeapon = false;
		NewHero = false;
		UpgradeHero = false;
		WeaponFix = false;
		IAP_Sale = false;
		TunnelOfTime = false;
		NeedToBuyRecruits = false;
		ResetIcons = false;
		lastshortcutpressed = SHORTCUT.None;
		ShortCutsActive = false;
		IsInTutorial = false;
		IsInGhostVault = false;
		Nomad_HasBuyerPack = false;
		Nomad_HasGift = false;
		Nomad_HasMonsterBox = false;
		DailyCheckIn = false;
		SetLerper();
		ExtraLerperForOptions = new LerpHandler_Float();
	}

	private static void SetLerper()
	{
		if (lerper == null)
		{
			lerper = new LerpHandler_Float();
		}
		lerper.SetLerp(SetStartingSize: true, -1024f, -1024f, 3f);
	}

	public ShortCutmanager()
	{
		SetLerper();
		shortcuticons = new List<ShorCutIcon>();
	}

	public void SetUpShortCutManagerOnStartingGameplay(Player player)
	{
		ResetFlags();
		CheckForIAP(player);
		CheckForDaily(player);
		if (EconomyData.pricecheck == null)
		{
			EconomyData.pricecheck = new PriceCheck();
		}
		EconomyData.pricecheck.CanPlayerAffordNextBoatSeat_AndIsThereOneToBuy(player, out LastGame_CouldBuyBoat, out LastGame_CouldBuySeat);
		LastGame_CouldUpgradeThisManyHeroes = 0;
		for (int i = 0; i < player.herostatusinfo.herostatuses.Length; i++)
		{
			if (player.herostatusinfo.herostatuses[i].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive && player.herostatusinfo.herostatuses[i].CheckIsreadyToLevelUp(i))
			{
				LastGame_CouldUpgradeThisManyHeroes++;
			}
		}
	}

	private void CheckForIAP(Player player)
	{
		Nomad_HasMonsterBox = false;
		Nomad_HasBuyerPack = false;
		Nomad_HasGift = false;
		LastIAPCheckStatus = false;
		if (!TravellingMerchantRevealManager.CanRevealSomething)
		{
			return;
		}
		LastIAPCheckStatus = true;
		if (TravellingMerchantGuy.travellingmerchanttextboxhandler != null)
		{
			if (MainMenuManager.merchantreveal.merchantshop != null && MainMenuManager.merchantreveal.merchantshop.freestuff.IsFreeStuffAvailable)
			{
				Nomad_HasGift = true;
			}
			else if (TravellingMerchantGuy.scheduler.mbox != null && TravellingMerchantGuy.scheduler.mbox.MboxIsAvailable)
			{
				Nomad_HasMonsterBox = true;
			}
		}
		Nomad_HasBuyerPack = IsBuyerPackReady(player);
	}

	private static bool IsBuyerPackReady(Player player)
	{
		if (!player.travellingmerchentData.HasPurchasedFTBP0)
		{
			return player.stats.LandBattlesWon >= TravellingSalesmanScheduler.FirstPackLevelRequirement;
		}
		return !player.travellingmerchentData.IAPIndexesPurchased.Contains(1)
			&& player.stats.LandBattlesWon >= TravellingSalesmanScheduler.SecondPackLevelRequirement;
	}

	private static void CheckForDaily(Player player)
	{
		DailyCheckIn = false;
		if (!player.checkInSystem.HasClaimedDailyToday && player.stats.NEWTUTORIALS_Shown[5])
		{
			DailyCheckIn = true;
		}
	}

	public void SetUpShortCutManagerAfterRewards(Player player)
	{
		CheckForIAP(player);
		CheckForDaily(player);
		IsInShop = false;
		int num = 0;
		for (int i = 0; i < player.herostatusinfo.herostatuses.Length; i++)
		{
			if (player.herostatusinfo.herostatuses[i].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive && player.herostatusinfo.herostatuses[i].CheckIsreadyToLevelUp(i) && player.herostatusinfo.herostatuses[i].GetAsscensionLevel() < HeroData.MaximumHeroLevel_StartsAtZero)
			{
				num++;
			}
		}
		if (num > LastGame_CouldUpgradeThisManyHeroes)
		{
			UpgradeHero = true;
		}
		EconomyData.pricecheck.CanPlayerAffordNextBoatSeat_AndIsThereOneToBuy(player, out var NewBoatCanBePurchased, out var NewSeatCanBePurchased);
		if (!LastGame_CouldBuyBoat && NewBoatCanBePurchased)
		{
			BuyBoat = true;
		}
		else if (!LastGame_CouldBuySeat && NewSeatCanBePurchased)
		{
			BuySeat = true;
		}
		TryToActivateShortcuts = true;
	}

	internal static void EnterShop()
	{
		IsInShop = true;
	}

	internal static void ExitShop()
	{
		IsInShop = false;
		ResetIcons = true;
	}

	internal static void InitiatedRaid()
	{
		IsInShop = true;
		IsInRaidScreen = true;
	}

	internal static void CancelledRaid()
	{
		IsInShop = false;
		IsInRaidScreen = false;
	}

	internal static void StartedTutorial()
	{
		IsInTutorial = true;
	}

	internal static void EndedTutorial()
	{
		IsInTutorial = false;
	}

	internal static void EnterOptions()
	{
		IsInOptions = true;
		ExtraLerperForOptions.SetLerp(SetStartingSize: false, 0f, -1024f, 1f);
	}

	internal static void EnterGhostVault()
	{
		IsInGhostVault = true;
	}

	internal static void EnteredTunnelOfTime()
	{
		if (lastshortcutpressed == SHORTCUT.TunnelOfTime)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
	}

	internal static void EnteredMercenaryView()
	{
		if (lastshortcutpressed == SHORTCUT.BarryGhostShipGacha)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
	}

	internal static void EnteredCampFireScreen()
	{
		if (lastshortcutpressed == SHORTCUT.Merchant)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
	}

	internal static void ReachedPier()
	{
		if (lastshortcutpressed == SHORTCUT.Pier)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
	}

	internal static void ReachedLootVault()
	{
		if (lastshortcutpressed == SHORTCUT.LootVault)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
	}

	internal static void WentToWeaponsView()
	{
		if (lastshortcutpressed == SHORTCUT.NewWeapon || lastshortcutpressed == SHORTCUT.UpgradeWeapon)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
		NewWeapon = false;
		WeaponFix = false;
		UpgradeWeapon = false;
	}

	internal static void EnterBoatShop()
	{
		if (lastshortcutpressed == SHORTCUT.BuyBoat || lastshortcutpressed == SHORTCUT.BuySeat)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
		BuySeat = false;
		BuyBoat = false;
	}

	internal static void ExitNomad(Player player)
	{
		if (lastshortcutpressed == SHORTCUT.Nomad_MonsterBox || lastshortcutpressed == SHORTCUT.Nomad_IAP || lastshortcutpressed == SHORTCUT.Nomad_Gift)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
		TownUIManager.shortcuts.CheckForIAP(player);
		RegenerateButtons = true;
	}

	internal static void ExitDailyCheckIn(Player player)
	{
		if (lastshortcutpressed == SHORTCUT.DailyCheckIn)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
		CheckForDaily(player);
		TownUIManager.shortcuts.CheckForIAP(player);
		RegenerateButtons = true;
	}

	internal static void WentToHeroView()
	{
		if (lastshortcutpressed == SHORTCUT.NewHero || lastshortcutpressed == SHORTCUT.UpgradeHero)
		{
			lastshortcutpressed = SHORTCUT.None;
		}
		NewHero = false;
		UpgradeHero = false;
	}

	public void UpdateShortCutmanager(Player player, float DeltaTime, Vector2 Offset)
	{
		if (IsInGhostVault && menuStateManager.menustate != MenuState.Vault)
		{
			IsInGhostVault = false;
		}
		if (IsInOptions && menuStateManager.menustate != MenuState.Options)
		{
			IsInOptions = false;
			if (menuStateManager.menustate != MenuState.Vault)
			{
				ExtraLerperForOptions.SetLerp(SetStartingSize: false, 0f, 0f, 1.55f, ForceResetSpeed: true);
			}
		}
		if (RegenerateButtons)
		{
			RegenerateButtons = false;
			SetUpNewShortcutIcons();
		}
		ExtraLerperForOptions.UpdateLerpHandler(DeltaTime);
		if (TryToActivateShortcuts && menuStateManager.menustate != MenuState.ReturnFromRaid)
		{
			SetUpNewShortcutIcons();
		}
		if (!LastIAPCheckStatus && TravellingMerchantRevealManager.CanRevealSomething)
		{
			CheckForIAP(player);
			if (LastIAPCheckStatus)
			{
				ShortCutsActive = true;
				DoNomadStuff(ref Added);
				if (shortcuticons.Count == 0)
				{
					ShortCutsActive = false;
				}
			}
		}
		if (!ShortCutsActive)
		{
			return;
		}
		if ((IsInShop || IsInTutorial || IsInGhostVault) && lerper.TargetValue != -1024f)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		}
		else if (lerper.TargetValue != 0f)
		{
			lerper.SetLerp(SetStartingSize: false, -1024f, 0f, 3f);
		}
		if (ResetIcons)
		{
			ResetIcons = false;
			SetUpNewShortcutIcons();
		}
		lerper.UpdateLerpHandler(DeltaTime);
		BarOffset = new Vector2(lerper.Value + ExtraLerperForOptions.Value, 0f);
		if (IsInShop || IsInTutorial || IsInOptions || IsInGhostVault || BarOffset.X != 0f)
		{
			return;
		}
		for (int i = 0; i < shortcuticons.Count; i++)
		{
			if (shortcuticons[i].UpdateShorCutIcon(DeltaTime, BarOffset + Offset, player) && lastshortcutpressed == SHORTCUT.None)
			{
				lastshortcutpressed = shortcuticons[i].shortcuttype;
				TownShortcut_OverrideManager.ShortCutWasTapped(shortcuticons[i].shortcuttype, player);
				player.annalyicsSaveFlags.TappedShortCut(player, shortcuticons[i].shortcuttype);
			}
		}
	}

	public void DrawShortCutmanager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (ShortCutsActive)
		{
			for (int i = 0; i < shortcuticons.Count; i++)
			{
				shortcuticons[i].DrawShorCutIcon(pointspritebatch, BarOffset + Offset);
			}
		}
	}

	private void DoNomadStuff(ref int Added)
	{
		if (Nomad_HasBuyerPack && TownTutorialManager.activetowntutorial == ActiveTownTutorial.None)
		{
			ShorCutIcon item = new ShorCutIcon(SHORTCUT.Nomad_IAP, Added);
			shortcuticons.Add(item);
			Added++;
		}
		if (Nomad_HasGift && TownTutorialManager.activetowntutorial == ActiveTownTutorial.None)
		{
			ShorCutIcon item = new ShorCutIcon(SHORTCUT.Nomad_Gift, Added);
			shortcuticons.Add(item);
			Added++;
		}
		if (Nomad_HasMonsterBox && TownTutorialManager.activetowntutorial == ActiveTownTutorial.None)
		{
			ShorCutIcon item2 = new ShorCutIcon(SHORTCUT.Nomad_MonsterBox, Added);
			shortcuticons.Add(item2);
			Added++;
		}
	}

	private void SetUpNewShortcutIcons()
	{
		ShortCutsActive = true;
		lerper.SetLerp(SetStartingSize: false, -1024f, 0f, 3f);
		shortcuticons = new List<ShorCutIcon>();
		Added = 0;
		TryToActivateShortcuts = false;
		if (BuySeat)
		{
			ShorCutIcon item = new ShorCutIcon(SHORTCUT.BuySeat, Added);
			shortcuticons.Add(item);
			Added++;
		}
		if (BuyBoat)
		{
			ShorCutIcon item2 = new ShorCutIcon(SHORTCUT.BuyBoat, Added);
			shortcuticons.Add(item2);
			Added++;
		}
		if (NewWeapon)
		{
			ShorCutIcon item3 = new ShorCutIcon(SHORTCUT.NewWeapon, Added);
			shortcuticons.Add(item3);
			Added++;
		}
		if (UpgradeWeapon)
		{
			ShorCutIcon item4 = new ShorCutIcon(SHORTCUT.UpgradeWeapon, Added);
			shortcuticons.Add(item4);
			Added++;
		}
		if (NewHero)
		{
			ShorCutIcon item5 = new ShorCutIcon(SHORTCUT.NewHero, Added);
			shortcuticons.Add(item5);
			Added++;
		}
		if (UpgradeHero)
		{
			ShorCutIcon item6 = new ShorCutIcon(SHORTCUT.UpgradeHero, Added);
			shortcuticons.Add(item6);
			Added++;
		}
		if (WeaponFix)
		{
			ShorCutIcon item7 = new ShorCutIcon(SHORTCUT.WeaponFix, Added);
			shortcuticons.Add(item7);
			Added++;
		}
		if (IAP_Sale)
		{
			ShorCutIcon item8 = new ShorCutIcon(SHORTCUT.IAP_Sale, Added);
			shortcuticons.Add(item8);
			Added++;
		}
		if (TunnelOfTime)
		{
			ShorCutIcon item9 = new ShorCutIcon(SHORTCUT.TunnelOfTime, Added);
			shortcuticons.Add(item9);
			Added++;
		}
		DoNomadStuff(ref Added);
		if (DailyCheckIn && TownTutorialManager.activetowntutorial == ActiveTownTutorial.None)
		{
			ShorCutIcon item10 = new ShorCutIcon(SHORTCUT.DailyCheckIn, Added);
			shortcuticons.Add(item10);
			Added++;
		}
		if (shortcuticons.Count == 0)
		{
			ShortCutsActive = false;
		}
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using SEngine;
using SEngine.Input;
using SEngine.Localization;
using SEngine.Player;
using Spring.Comms;
using SpringSocial;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Font;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LandBattles;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.SignInContainer;
using TinyNiceVikings.Pets;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class Player
{
	internal static bool HasCompletedFileLoad = false;

	public PlayerInventory inventory;

	public PlayerStats stats;

	public Trophy_AndWorldProgress trophy_andworldprogress;

	public HeroStatusCollection herostatusinfo;

	public PlayerArmy playerarmy;

	public BoatDataManager boatdatamanager;

	public CurrentMissions currentmissions;

	public TravellingMerchentData travellingmerchentData;

	public Achievements_tlv achievements;

	internal static string FileNameForSave = "Viking_DataFile11";

	public Playerbehaviour playerbehaviour;

	public PlayerTracking Tracking;

	public PVPTicketSystem pvp_ticketsystem;

	public WorldBossStatus worldbossstatus;

	public SocialData socialData;

	public SEngine.Player.Player player;

	public PlayerPVPInfo playerpvpinfo;

	private bool HasKeyboard;

	public InputMap inputmap;

	public LiveStats livestats;

	public LeaderBoardEvents leaderboardevents;

	public PlayerMessageManager playermessagemanager;

	public CheckInSystem checkInSystem;

	internal static bool Bx;

	public FreindsList_tlv friendslist;

	private Player_SpringCentreManager springcentremanager;

	public Party_Current party;

	public int DaysSinceStartedPlaying = 0;

	public int GhostMerchantAppearances = 0;

	public int GhostMerchantStaminaProgress = 0;

	public SirgeTowerStatus siegetowerstatus;

	public PetInventory petinventory;

	public Stam stam;

	public Reciepts receipts;

	public PlayerMissions playermissions;

	public AnnalyticsSaveFlags annalyicsSaveFlags;

	private float RetryEventTimer;

	public Stam evemtstamina;

	public GPGS_GC_Counter gpgs_gc_SilentLogIng;

	private bool GivenSantoBonus;

	public Vector2 MousePosition;

	internal static bool SetMerch = false;

	public IdleGameState idlegamestate;

	public Language playersetlanguage;

	public SocialManagerMain socialmanager;

	private bool hasSignedIn;

	public Player(int PlayerIndex)
	{
		playerbehaviour = new Playerbehaviour();
		achievements = new Achievements_tlv();
		livestats = new LiveStats();
		pvp_ticketsystem = new PVPTicketSystem();
		currentmissions = new CurrentMissions();
		inventory = new PlayerInventory();
		stats = new PlayerStats();
		trophy_andworldprogress = new Trophy_AndWorldProgress();
		herostatusinfo = new HeroStatusCollection(this);
		playerarmy = new PlayerArmy();
		player = new SEngine.Player.Player(PlayerIndex);
		boatdatamanager = new BoatDataManager();
		InitializePlayerLanguage();
		socialData = new SocialData();
		socialmanager = new SocialManagerMain(DontForgetToCallInitialize: true, SocialType.Vikings_UID, UsePixBox: false, FileNameForSave);
		socialData.MigrateSocialDataToSocialManager(ref socialmanager);
		worldbossstatus = new WorldBossStatus();
		travellingmerchentData = new TravellingMerchentData();
		if (PlayerIndex == 0)
		{
			HasKeyboard = true;
			inputmap = new InputMap();
		}
		playerpvpinfo = new PlayerPVPInfo();
		leaderboardevents = new LeaderBoardEvents();
		playermessagemanager = new PlayerMessageManager();
		checkInSystem = new CheckInSystem();
		friendslist = new FreindsList_tlv();
		party = new Party_Current();
		springcentremanager = new Player_SpringCentreManager();
		siegetowerstatus = new SirgeTowerStatus();
		petinventory = new PetInventory();
		stam = new Stam(3, StaminaCosts.StartingStamina);
		stam.GiveStamina(15);
		receipts = new Reciepts();
		annalyicsSaveFlags = new AnnalyticsSaveFlags(this);
		playermissions = new PlayerMissions();
		trophy_andworldprogress.CheckGuardianForUnlockingEvents(stats);
		evemtstamina = new Stam(30, 3);
		gpgs_gc_SilentLogIng = new GPGS_GC_Counter();
		Tracking = new PlayerTracking();
		idlegamestate = new IdleGameState();
	}

	public void LevelCompleteCheckTargetRewards(int Wave, int TownID)
	{
		int num = TargetRewards.DoesThisLevelHaveASpecialTargetReward(Wave, TownID);
		if (num > -1)
		{
			BoatType boattypeforseabattle = BoatType.None;
			Weapon weaponforlandbattle = Weapon.None;
			HEROTYPE Heroforlandbattle = HEROTYPE.None;
			int HeroStones = 0;
			int PetTokens = 0;
			PETTYPE pettype = PETTYPE.None;
			int AdditionalStminaNibblets = 0;
			TargetRewards.GetRewardIndexToReward(num, ref boattypeforseabattle, ref weaponforlandbattle, ref Heroforlandbattle, ref HeroStones, ref PetTokens, ref pettype, ref AdditionalStminaNibblets);
			if (boattypeforseabattle != BoatType.None)
			{
				boatdatamanager.playerboatdata[(int)boattypeforseabattle].IsAvailableForPurchase = true;
			}
		}
	}

	public void BattleCompleteGiveGacha(GachaGen gachagen, int Wave, int TownID)
	{
		stats.TotalRaidsAttempted++;
		if (stats.TotalRaidsAttempted > 10 && stats.TotalRaidsAttempted % 10 == 0)
		{
			CloudSaveNetworkManager.ForceCloudSave = true;
		}
		RaidCharacterManager.RecruitGachaCount = gachagen.RecruitCount;
		GiveGacha(gachagen, PCSource.Soft_PostBattleLoot);
	}

	public void GiveGacha(GachaGen gachagen, PCSource source)
	{
		if (gachagen.MoneyCount > 0)
		{
			inventory.GiveLootToPlayerFromRaid(LootType.Gold, gachagen.MoneyCount, pvp_ticketsystem, source);
		}
		if (gachagen.GiveRecruits)
		{
		}
		if (gachagen.GiveWeapon)
		{
			inventory.weaponsInventory.PreGiveWeaponFromGacha((int)gachagen.FoundWeapon);
		}
		if (gachagen.LootCount > 0)
		{
			inventory.GiveLootToPlayerFromRaid(gachagen.loottypedrop, gachagen.LootCount, pvp_ticketsystem, source);
		}
		if (gachagen.pettypefound != PETTYPE.None)
		{
			petinventory.FoundPetTockenInGacha(gachagen.pettypefound, 1);
		}
	}

	public void PlayerSelectedTownLBTransfer()
	{
		livestats.RunComplete(this);
	}

	public void SetLanguage(Language newlanguage)
	{
		if (newlanguage != playersetlanguage)
		{
			playersetlanguage = newlanguage;
			Localization.SetUserLanguage(playersetlanguage);
			FontHolder.LoadLanguageModifiers(playersetlanguage);
		}
	}

	public Language GetLanguage()
	{
		return playersetlanguage;
	}

	public void InitializePlayerLanguage()
	{
		Localization.SetupLocalization(2762, 12, SystemLanguage.LanguageToString, "Localization");
		if (LoadFontSet.CheckIfLanguageLocalized(GetLanguage()))
		{
			FontHolder.InitializeFonts(AssetContainer.contentManager, GetLanguage());
			SetLanguage(GetLanguage());
		}
		else
		{
			FontHolder.InitializeFonts(AssetContainer.contentManager, Language.English);
			SetLanguage(Language.English);
		}
	}

	public void InitializeSignInToLocalGameCenter()
	{
		gpgs_gc_SilentLogIng.StartSignIn(this);
	}

	public void UpdateMouse()
	{
		if (FlagSettings.MouseSupport)
		{
			MousePosition = MouseStatus.MousePosition;
		}
	}

	public void UpdateVikingPlayer(float DeltaTime)
	{
		player.UpdatePlayer(DeltaTime);
		UpdateMouse();
		springcentremanager.UpdatevPlayer_SpringCentreManager(livestats, stats, socialData, achievements, this);
		livestats.UpdateLiveStats(this);
		gpgs_gc_SilentLogIng.UpdateGPGS_GC_Counter(DeltaTime, this);
		if (SpringCommManager.Singleton.ConnectedToServer && !livestats.getLocalPlayersScoreFromleaderboard)
		{
			if (SetMerch)
			{
				SetMerch = false;
				travellingmerchentData.uypk(this);
			}
			if (!livestats.HasGotScoreFromServer)
			{
				bool HasThisID = false;
				socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
				if (HasThisID)
				{
					livestats.getLocalPlayersScoreFromleaderboard = true;
				}
				else
				{
					livestats.HasGotScoreFromServer = true;
				}
			}
		}
		if (DealWithConflict.HasARemote)
		{
			DealWithConflict.DealWithOtherPlayerUpdatingUID(this);
		}
		if (HasKeyboard)
		{
			inputmap.UpdateInputMap(player.genericinput);
		}
		if (leaderboardevents != null)
		{
			leaderboardevents.UpdateLeaderBoardEvents(this);
		}
		socialmanager.UpdateSocialManager();
		if (!socialmanager.signins.SigningInTofacebook_TempVariable && !hasSignedIn && VikingFacebookHandler.facebookstatus == FaceBookStatus.WaitingForSginInResponse)
		{
			if (socialmanager.GetIsSignedIn(SocialType.Facebook))
			{
				hasSignedIn = true;
				VikingFacebookHandler.AfterSignInGetDertails(this);
			}
			else
			{
				VikingFacebookHandler.CancelOrFailSignInToFaceBook();
				bool HasThisID2 = false;
				if (FlagSettings.BlockWithoutFacebookSignIn && socialData.GetThisUID(SocialType.Facebook, out HasThisID2) != null)
				{
					bool HasName;
					LOCALMESSAGE_SocialSignInError messageToAdd = new LOCALMESSAGE_SocialSignInError(socialData.getSPecificDisplayName(SocialType.Facebook, out HasName), "ODIN", isLoggedin: false);
					PendingMessages.AddNewmessage(messageToAdd, this);
				}
			}
		}
		if (Bx)
		{
			Bx = false;
			int num = 200;
			int num2 = 100;
			int num3 = 1000;
			int num4 = 3;
			switch ((VikingsPType)(-IAPManager.Ix))
			{
			case VikingsPType.Pile_Of_HackSilver:
				if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
				{
					inventory.Gipc(698 - num4, PCSource.t05_hard);
				}
				else
				{
					inventory.Gipc(num * 2 + 95, PCSource.t05_hard);
				}
				break;
			case VikingsPType.Sack_Of_Hack:
				if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
				{
					inventory.Gipc(1498 - num4, PCSource.t10_hard);
				}
				else
				{
					inventory.Gipc(num3 + 40, PCSource.t10_hard);
				}
				break;
			case VikingsPType.Stash_Of_Hacksilver:
				if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
				{
					inventory.Gipc(3318 - num4, PCSource.t20_hard);
					if (herostatusinfo.herostatuses[54].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound)
					{
						herostatusinfo.herostatuses[54].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, this);
					}
					else
					{
						inventory.GiveHeroSouls(1503 - num4);
					}
				}
				else
				{
					inventory.Gipc(num3 * 2 + (num + 15), PCSource.t20_hard);
				}
				break;
			case VikingsPType.Chest_Of_HackSilver:
				if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
				{
					inventory.Gipc(9188 - num4, PCSource.t50_hard);
				}
				else
				{
					inventory.Gipc(num3 + (num3 * 4 + (num3 - 75)), PCSource.t50_hard);
				}
				break;
			case VikingsPType.GoldChest_ofHackSilver:
				if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
				{
					inventory.Gipc(20403 - num4, PCSource.t60_hard);
				}
				else
				{
					inventory.Gipc(num3 * 12 + (num3 - 250), PCSource.t60_hard);
				}
				break;
			case VikingsPType.FirstTimeBuyerPack_t05:
			{
				// Desktop: first milestone pack, unlocks at 10 land battles and grants the Wolf pet.
				tmcd tmcd2 = new tmcd();
				int pc2 = 0;
				travellingmerchentData.HasPurchasedFTBP0 = true;
				LootList values2 = tmcd2.GetValues(0, ref pc2);
				for (int j = 0; j < values2.lootentries.Count; j++)
				{
					inventory.AddLootFromPremiumGacha(values2.lootentries[j].loottype, values2.lootentries[j].GetPieceCount(), pvp_ticketsystem, PCSource.FTBP, petinventory);
				}
				if (pc2 > 0)
				{
					inventory.Gipc(pc2, PCSource.FTBP);
				}
				if (petinventory.EquipedPets.Count == 0)
				{
					petinventory.EquipThisPet(PETTYPE.Wolf, this);
				}
				tmcd2.Set(ref travellingmerchentData.IAPIndexesPurchased);
				travellingmerchentData.NumberOfLandBattlesWonOnLastPurchase = stats.LandBattlesWon;
				travellingmerchentData.NumberOfRaidsAttemptedOnLastPurchase = (int)stats.TotalRaidsAttempted;
				HintManager.ShowHintAbovePetShop = true;
				SetMerch = true;
				IAPViewManager.JustMadePurchaselOfFTB = true;
				break;
			}
			case VikingsPType.SecondTimeBuyerPack_t09:
			{
				// Desktop: repeatable supply pack, unlocks every 10 land battles from 20.
				tmcd tmcd = new tmcd();
				int pc = 0;
				LootList values = tmcd.GetValues(1, ref pc);
				for (int i = 0; i < values.lootentries.Count; i++)
				{
					inventory.AddLootFromPremiumGacha(values.lootentries[i].loottype, values.lootentries[i].GetPieceCount(), pvp_ticketsystem, PCSource.FTBP, petinventory);
				}
				if (pc > 0)
				{
					inventory.Gipc(pc, PCSource.FTBP);
				}
				tmcd.Set(ref travellingmerchentData.IAPIndexesPurchased);
				travellingmerchentData.NumberOfLandBattlesWonOnLastPurchase = stats.LandBattlesWon;
				travellingmerchentData.NumberOfRaidsAttemptedOnLastPurchase = (int)stats.TotalRaidsAttempted;
				SetMerch = true;
				IAPViewManager.JustMadePurchaselOfFTB = true;
				break;
			}
			}
			IAPManager.Ix = 0;
			SaveThisPlayer();
		}
		if (!CurrentEventStaticHolder.HasCurrentlyActiveEvent && !CurrentEventStaticHolder.IsServerTime && SpringCommManager.Singleton.IsSessionConnected)
		{
			RetryEventTimer -= DeltaTime;
			if (RetryEventTimer < 0f)
			{
				RetryEventTimer = 25f;
				CurrentEventStaticHolder.RefreshActiveTimings();
			}
		}
	}

	public void DrawEveryFrame(SpriteBatch pointspritebatch)
	{
		gpgs_gc_SilentLogIng.DrawSignIn(pointspritebatch);
	}

	public PlayerBoatData GetMostRecentlySelectedBoatData()
	{
		return boatdatamanager.GetMostRecentlySelectedBoatData();
	}

	public string SaveThisPlayer(bool GetSaveAsString = false, bool SaveAsBackUp = false)
	{
		if (!SocialRequestManager.BlockSaveWhileGhosting)
		{
			string fileName = FileNameForSave;
			if (SaveAsBackUp)
			{
				fileName = Reader.GetBackupFileName(FileNameForSave);
			}
			Writer writer = new Writer(fileName, FlagSettings.SaveIsEncrypted);
			writer.WriteInt("u", Game1.VersionNumber);
			inventory.SavePlayerInventory(writer);
			stats.SavePlayerStats(writer);
			trophy_andworldprogress.SaveTrophyCollection(writer);
			herostatusinfo.SaveHeroStatusCollection(writer);
			playerarmy.SaveThisPlayerArmyData(writer);
			boatdatamanager.SaveThisBoatDataManager(writer);
			currentmissions.SaveCurrentMissions(writer);
			socialData.SaveSocialData(writer);
			playerpvpinfo.SavePlayerPVPInfo(writer);
			travellingmerchentData.saveTravellingMerchentData(writer);
			writer.WriteFloat("z", SoundEffectsManager.SFXVolume);
			writer.WriteFloat("z", MusicManager.MusicVol);
			checkInSystem.SaveCheckInSystem(writer);
			SaveV3(writer);
			SaveV4(writer);
			SaveV5Data(writer);
			SaveV6Data(writer);
			SaveV7Data(writer);
			SaveV9Data(writer);
			SaveV10Data(writer);
			SaveV11Data(writer);
			SaveV12Data(writer);
			SaveV13Data(writer);
			SaveV14Data(writer);
			SaveV15Data(writer);
			SaveV16(writer);
			SaveV17(writer);
			SaveV18(writer);
			SaveV19(writer);
			SaveV20(writer);
			SaveV21(writer);
			SaveV22(writer);
			SaveV23(writer);
			SaveV24(writer);
			SaveV25(writer);
			SaveV28(writer);
			SaveV29(writer);
			SaveV30(writer);
			checkInSystem.SaveV31(writer);
			SaveV32(writer);
			SaveV33(writer);
			SaveV34(writer);
			SaveV35(writer);
			SaveV36(writer);
			SaveV37(writer);
			SaveV38(writer);
			SaveV39(writer);
			SaveV40(writer);
			SaveV41(writer);
			SaveV42(writer);
			SaveV43(writer);
			SaveV44(writer);
			SaveV45(writer);
			SaveV47(writer);
			SaveV48(writer);
			SaveV50(writer);
			SaveV58(writer);
			SaveV60(writer);
			SaveV61(writer);
			SaveV62(writer);
			SaveV66(writer);
			if (GetSaveAsString)
			{
				return writer.PrepareAndGetDataToWrite();
			}
			writer.Close();
			return null;
		}
		return null;
	}

	private void SaveV3(Writer writer)
	{
		friendslist.SaveFreindsList_tlv(writer);
	}

	private void SaveV4(Writer writer)
	{
		worldbossstatus.SaveWorldBossInfo(writer);
		achievements.SaveAchievements(writer);
	}

	private void SaveV5Data(Writer writer)
	{
		party.SaveParty(writer);
	}

	private void SaveV6Data(Writer writer)
	{
		worldbossstatus.SaveV6(writer);
	}

	private void SaveV7Data(Writer writer)
	{
		pvp_ticketsystem.SaveV7(writer);
	}

	private void SaveV9Data(Writer writer)
	{
		playerpvpinfo.SaveV9(writer);
	}

	private void SaveV10Data(Writer writer)
	{
		playerpvpinfo.SaveV10(writer);
	}

	private void SaveV11Data(Writer writer)
	{
		stats.SaveV11(writer);
	}

	private void SaveV12Data(Writer writer)
	{
		playerpvpinfo.SaveV12(writer);
	}

	private void SaveV13Data(Writer writer)
	{
		pvp_ticketsystem.SaveV13(writer);
		stats.SaveV13(writer);
	}

	private void SaveV14Data(Writer writer)
	{
		playerpvpinfo.SaveV14(writer);
		siegetowerstatus.SaveSiegeTowerStatus(writer);
		playerarmy.SaveV14(writer);
	}

	private void SaveV15Data(Writer writer)
	{
		siegetowerstatus.SaveV15(writer);
	}

	private void SaveV16(Writer writer)
	{
		herostatusinfo.SaveV16(writer);
	}

	private void SaveV17(Writer writer)
	{
		achievements.SaveV17(writer);
	}

	private void SaveV18(Writer writer)
	{
		LiveStats.TotalLandShieldsHeld = 0;
		LiveStats.HighestLandBattleEverReached = 0;
		trophy_andworldprogress.SaveV18(writer);
		petinventory.SavePets(writer);
		inventory.SaveV18(writer);
		Game1.timemanager.SaveTime(writer);
	}

	private void SaveV19(Writer writer)
	{
		stats.SaveV19(writer);
		stam.Savestam(writer);
	}

	private void SaveV20(Writer writer)
	{
		boatdatamanager.SaveV20(writer);
	}

	private void SaveV21(Writer writer)
	{
		stats.SaveV21(writer);
		trophy_andworldprogress.SaveV21(writer);
	}

	private void SaveV22(Writer writer)
	{
		receipts.SaveReciepts(writer);
		trophy_andworldprogress.SaveV22(writer);
	}

	private void SaveV23(Writer writer)
	{
		annalyicsSaveFlags.SaveAnnalyticsSaveFlags(writer);
	}

	private void SaveV24(Writer writer)
	{
		annalyicsSaveFlags.SaveProgressFlags(writer);
	}

	private void SaveV25(Writer writer)
	{
		stats.SaveV25(writer);
	}

	private void SaveV28(Writer writer)
	{
		playermissions.SavePlayerMissions(writer);
	}

	private void SaveV29(Writer writer)
	{
		stats.SaveV29(writer);
		checkInSystem.SaveV29(writer);
	}

	private void SaveV30(Writer writer)
	{
		inventory.Save30(writer);
	}

	private void SaveV32(Writer writer)
	{
		checkInSystem.SaveV32(writer);
		herostatusinfo.SaveV32(writer);
	}

	private void SaveV33(Writer writer)
	{
		checkInSystem.SaveV33(writer);
	}

	private void SaveV34(Writer writer)
	{
		stats.SaveV34(writer);
	}

	private void SaveV35(Writer writer)
	{
		friendslist.SaveV35(writer);
		socialData.SaveV35(writer);
		stats.SaveV35(writer);
	}

	private void SaveV36(Writer writer)
	{
		socialData.SaveV36(writer);
		CurrentEventStaticHolder.SavestatEvents(writer);
		worldbossstatus.SaveV36(writer);
	}

	private void SaveV37(Writer writer)
	{
		socialData.SaveV37(writer);
	}

	private void SaveV38(Writer writer)
	{
		worldbossstatus.SaveV38(writer);
	}

	private void SaveV39(Writer writer)
	{
		playerpvpinfo.SaveV39(writer);
	}

	private void SaveV40(Writer writer)
	{
		evemtstamina.Savestam(writer);
	}

	private void SaveV41(Writer writer)
	{
		worldbossstatus.SaveV41(writer);
	}

	private void SaveV42(Writer writer)
	{
		worldbossstatus.SaveV42(writer);
	}

	private void SaveV43(Writer writer)
	{
		petinventory.SavePetsV43(writer);
		stats.SaveV43(writer);
	}

	private void SaveV44(Writer writer)
	{
		worldbossstatus.SaveV44(writer);
	}

	private void SaveV45(Writer writer)
	{
		writer.WriteBool("s", GivenSantoBonus);
	}

	private void SaveV47(Writer writer)
	{
		travellingmerchentData.SaveTravellingMerchantData47(writer);
		petinventory.SavePetsV47(writer);
	}

	private void SaveV48(Writer writer)
	{
		idlegamestate.SaveIdleGameState(writer);
	}

	private void SaveV50(Writer writer)
	{
		writer.WriteInt("l", (int)playersetlanguage);
	}

	private void SaveV58(Writer writer)
	{
		idlegamestate.SaveIdleGame58(writer);
	}

	private void SaveV60(Writer writer)
	{
		playerbehaviour.SavePlayerbehaviour(writer);
		Tracking.SavePlayerTracking(writer);
	}

	private void SaveV61(Writer writer)
	{
		travellingmerchentData.SaveTravellingMerchantData61(writer);
	}

	private void SaveV62(Writer writer)
	{
		Game1.timemanager.SaveTimeDifferences(writer);
	}

	private void SaveV66(Writer writer)
	{
		writer.WriteInt("gm", GhostMerchantAppearances);
		writer.WriteInt("gm", GhostMerchantStaminaProgress);
	}

	public bool LoadThisPlayer(bool LoadBackUp = false)
	{
		EV_ChristmasPresent.HasCheckedSantos = false;
		bool result = false;
		string fileName = FileNameForSave;
		if (LoadBackUp)
		{
			fileName = Reader.GetBackupFileName(fileName);
		}
		if (Reader.DoesFileExist(fileName))
		{
			result = true;
		}
		Reader reader = new Reader(fileName, FlagSettings.SaveIsEncrypted);
		LoadPlayer(reader);
		MediaPlayer.Volume = MusicManager.MusicVol;
		socialData.GetThisUID(SocialType.Facebook, out var HasThisID);
		if (HasThisID)
		{
			livestats.WillTryToSignInToFacebook = true;
		}
		TargetZoneManager.SetAfterLoadingPlayer(this);
		return result;
	}

	public void LoadThisPlayerFromCloudSave(string SaveSTring)
	{
		Reader reader = new Reader();
		reader.FromString(SaveSTring);
		LoadPlayer(reader);
		MediaPlayer.Volume = MusicManager.MusicVol;
	}

	private void LoadPlayer(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("u", ref _out);
		inventory = new PlayerInventory();
		inventory.LoadPlayerInventory(reader, _out);
		Tracking = new PlayerTracking();
		stats = new PlayerStats();
		stats.LoadPlayerStats(reader, _out);
		playerbehaviour = new Playerbehaviour();
		trophy_andworldprogress = new Trophy_AndWorldProgress();
		trophy_andworldprogress.LoadTrophyCollection(reader, _out);
		herostatusinfo.LoadHeroStatusCollection(reader, _out, this);
		playerarmy = new PlayerArmy();
		playerarmy.LoadThisPlayerArmyData(reader, _out);
		boatdatamanager = new BoatDataManager();
		boatdatamanager.LoadThisBoatDataManager(reader, _out, this);
		currentmissions.LoadCurrentMissions(reader, _out);
		socialData = new SocialData();
		socialData.LoadUSocialData(reader, _out);
		socialData.MigrateSocialDataToSocialManager(ref socialmanager);
		playerpvpinfo.LoadPlayerPVPInfo(reader, _out);
		travellingmerchentData.LoadTravellingMerchentData(reader, _out);
		reader.ReadFloat("z", ref SoundEffectsManager.SFXVolume);
		reader.ReadFloat("z", ref MusicManager.MusicVol);
		checkInSystem.LoadCheckInSystem(reader, _out);
		if (_out > 2)
		{
			LoadV3Data(reader);
		}
		if (_out > 3)
		{
			LoadV4Data(reader, _out);
		}
		if (_out > 4)
		{
			LoadV5Data(reader, _out);
		}
		if (_out > 5)
		{
			LoadV6Data(reader);
		}
		if (_out > 6)
		{
			LoadV7Data(reader);
		}
		if (_out > 8)
		{
			playerpvpinfo.LoadV9(reader);
		}
		if (_out > 9)
		{
			playerpvpinfo.LoadV10(reader);
		}
		if (_out > 10)
		{
			stats.LoadV11(reader);
		}
		if (_out > 11)
		{
			playerpvpinfo.LoadV12(reader);
		}
		if (_out > 12)
		{
			LoadV13Data(reader);
		}
		else
		{
			stats.TryToUnlockPVP_ForOldPlayers(trophy_andworldprogress);
		}
		if (_out > 13)
		{
			playerpvpinfo.LoadV14(reader);
			siegetowerstatus.LoadSiegeTowerStatus(reader);
			playerarmy.LoadV14(reader);
		}
		if (_out > 14)
		{
			siegetowerstatus.LoadV15(reader);
		}
		if (_out > 15)
		{
			herostatusinfo.LoadV16(reader);
		}
		if (_out > 16)
		{
			achievements.LoadV17(reader);
		}
		if (_out > 17)
		{
			LiveStats.TotalLandShieldsHeld = 0;
			LiveStats.HighestLandBattleEverReached = 0;
			trophy_andworldprogress.LoadV18(reader);
			petinventory.LoadPets(reader);
			inventory.LoadV18(reader);
			Game1.timemanager.LoadTime(reader);
		}
		if (_out > 18)
		{
			stats.LoadV19(reader);
			stam.LoadStam(reader, this, VallidateGameStamina: false);
		}
		if (_out > 19)
		{
			boatdatamanager.LoadV20(reader);
		}
		if (_out > 20)
		{
			stats.LoadV21(reader);
			trophy_andworldprogress.LoadV21(reader);
		}
		if (_out > 21)
		{
			receipts.LoadReciepts(reader);
			trophy_andworldprogress.loadV22(reader);
		}
		if (_out > 22)
		{
			annalyicsSaveFlags.LoadAnnalyticsSaveFlags(reader);
		}
		if (_out > 23)
		{
			annalyicsSaveFlags.LoadProgressFlags(reader);
		}
		if (_out > 24)
		{
			stats.LoadV25(reader);
			if (_out < 27)
			{
				stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipFirstWeapon);
				stats.SetNewTutorialsShown(NEWTUTORIALS.Town_EquipHeroSewyn);
				stats.SetNewTutorialsShown(NEWTUTORIALS.Town_ShownMerchentGuy);
				stats.SetNewTutorialsShown(NEWTUTORIALS.Town_IntroducedFirstLandBattle);
				for (int i = 0; i < trophy_andworldprogress.trophiesandprogress_FullWave.Count; i++)
				{
					if (i > 0)
					{
						for (int j = 0; j < trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses.Length; j++)
						{
							trophy_andworldprogress.trophiesandprogress_FullWave[i].relicstatuses[j].Thisrelicstatus = RELICSTATUS.NOTHELD;
						}
					}
				}
			}
		}
		if (_out > 27)
		{
			playermissions.LoadPlayerMissions(reader);
		}
		if (_out > 28)
		{
			stats.LoadV29(reader);
			checkInSystem.LoadV29(reader);
		}
		if (_out > 29)
		{
			inventory.LoadV30(reader);
		}
		if (_out > 30)
		{
			checkInSystem.LoadV31(reader);
		}
		if (_out > 31)
		{
			checkInSystem.LoadV32(reader);
		}
		herostatusinfo.LoadV32(reader, _out);
		if (_out > 32)
		{
			checkInSystem.LoadV33(reader, _out);
		}
		if (_out > 33)
		{
			stats.LoadV34(reader);
		}
		if (_out > 34)
		{
			friendslist.LoadV35(reader);
			socialData.LoadV35(reader);
			stats.LoadV35(reader);
			trophy_andworldprogress.CheckGuardianForUnlockingEvents(stats);
		}
		if (_out > 35)
		{
			socialData.LoadV36(reader);
			CurrentEventStaticHolder.LoadstatEvents(reader);
			worldbossstatus.LoadV36(reader);
		}
		if (_out > 36)
		{
			socialData.LoadV37(reader);
			if (!socialData.HasPixonaID)
			{
				socialData.GetThisUID(SocialType.Facebook, out var HasThisID);
				if (HasThisID)
				{
					socialData.Removefacebook();
				}
			}
		}
		if (_out > 37)
		{
			worldbossstatus.LoadV38(reader, _out);
		}
		if (_out > 38)
		{
			playerpvpinfo.LoadV39(reader);
		}
		if (_out > 39)
		{
			evemtstamina = new Stam(30, 3);
			evemtstamina.LoadStam(reader, this, VallidateGameStamina: false);
		}
		if (_out > 40)
		{
			worldbossstatus.LoadV41(reader);
		}
		if (_out > 41)
		{
			worldbossstatus.LoadV42(reader);
		}
		if (_out > 42)
		{
			petinventory.LoadOetsV43(reader);
			stats.LoadV43(reader);
		}
		if (_out > 43)
		{
			worldbossstatus.LoadV44(reader);
		}
		if (_out > 44)
		{
			reader.ReadBool("s", ref GivenSantoBonus);
		}
		if (_out > 46)
		{
			travellingmerchentData.LoadTravellingMerchantData47(reader);
			petinventory.LoadOetsV47(reader);
		}
		if (_out > 47)
		{
			idlegamestate.LoadIdleGameState(reader);
		}
		if (_out > 49)
		{
			int _out2 = 0;
			reader.ReadInt("l", ref _out2);
			SetLanguage((Language)_out2);
		}
		if (_out > 57)
		{
			idlegamestate.LoadIdleGameV58(reader);
		}
		if (_out > 59)
		{
			playerbehaviour.LoadPlayerbehaviour(reader);
			Tracking.LoadPlayerTracking(reader);
		}
		if (_out > 60)
		{
			travellingmerchentData.LoadTravellingMerchantData61(reader);
		}
		else if (travellingmerchentData.IAPIndexesPurchased.Count >= 1)
		{
			travellingmerchentData.HasPurchasedFTBP0 = true;
		}
		if (_out > 61)
		{
			Game1.timemanager.LoadTimeDifferences(reader);
		}
		if (_out > 65)
		{
			LoadV66(reader);
		}
		if (_out <= 62)
		{
			// Desktop v63 swapped the first FTB pack (now the Wolf pet pack)
			// with the repeatable supply pack. Rebuild the purchase list so
			// saves created before the swap keep the pet and the new order.
			travellingmerchentData.MigrateToSwappedPacks();
		}
		if (_out <= 38)
		{
		}
		if (_out < 46)
		{
			if (_out < 46 && herostatusinfo.herostatuses[70].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound && !GivenSantoBonus)
			{
				int num = 1500;
				int heroSouls = inventory.GetHeroSouls(QuickGet: true);
				GivenSantoBonus = true;
				if (num < 100)
				{
					num = 100;
				}
				inventory.GiveHeroSouls(num);
				List<string> list = new List<string>();
				list.Add("AS AN EXTRA REWARD FOR BEING A REGULAR PLAYER, AND ENGAGING IN OUR XMAS EVENT!");
				list.Add("ODIN HAS DEEMED YOU WORTHY OF THE GIFT OF " + num + " HERO SOULS!");
				MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, "REWARD FROM ODIN!");
				PendingMessages.AddNewmessage(messageToAdd, this);
			}
			stats.NEWTUTORIALS_Shown[6] = false;
			stats.NEWTUTORIALS_Shown[2] = false;
			stats.NEWTUTORIALS_Shown[3] = false;
			stats.NEWTUTORIALS_Shown[18] = false;
			stats.NEWTUTORIALS_Shown[19] = false;
			stats.NEWTUTORIALS_Shown[20] = false;
			stats.NEWTUTORIALS_Shown[21] = false;
			stats.NEWTUTORIALS_Shown[23] = false;
			stats.NEWTUTORIALS_Shown[22] = false;
			TargetZoneManager.SetAfterLoadingPlayer(this);
			landBattkleTutorialManager.SpecialFlagForShowingNewTutorialsToOldPlayers = true;
		}
		if (_out > 45)
		{
		}
		if (stats.TotalRaidsAttempted == 2 && !stats.IsNewTutorialShown(NEWTUTORIALS.Town_EquipFirstWeapon) && inventory.weaponsInventory.WeaponInventoryStatus[3].NumberHeldInReserve < 1 && inventory.weaponsInventory.WeaponInventoryStatus[11].NumberHeldInReserve < 1)
		{
			inventory.weaponsInventory.GiveWeaponToPlayerFromGP(3, this);
		}
		LootList.VallidateInvisibleCurrency(this);
	}

	private void LoadV66(Reader reader)
	{
		reader.ReadInt("gm", ref GhostMerchantAppearances);
		reader.ReadInt("gm", ref GhostMerchantStaminaProgress);
	}

	private void LoadV3Data(Reader reader)
	{
		friendslist = new FreindsList_tlv();
		friendslist.LoadFreindsList_tlv(reader);
	}

	private void LoadV4Data(Reader reader, int VersionNumber_ForLoad)
	{
		worldbossstatus = new WorldBossStatus();
		worldbossstatus.LoadWorldBoasInfo(reader, VersionNumber_ForLoad);
		achievements.LoadAchievements(reader);
		stats.LoadV4(reader);
		stats.LoadV65LootCaveSpinBank(reader, VersionNumber_ForLoad);
	}

	private void LoadV5Data(Reader reader, int VersionNumber_ForLoad)
	{
		party.LoadParty_Current(reader);
	}

	private void LoadV6Data(Reader reader)
	{
		worldbossstatus.LoadV6(reader);
	}

	private void LoadV7Data(Reader reader)
	{
		pvp_ticketsystem.LoadV7(reader);
	}

	private void LoadV13Data(Reader reader)
	{
		pvp_ticketsystem.LoadV13(reader);
		stats.LoadV13(reader);
	}
}

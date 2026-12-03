using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet.AwardHUD;
using TinyNiceVikings.Gashapon.GachaRevealScreen.Spinner;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen;

internal class GachaRevealManager
{
	private GachaRevealBG gachaBG;

	private MultiSpinnerHolder spinnerholder;

	private ChestManager chestmanager;

	private Vector2 Position;

	private float Timer;

	private bool Exiting;

	private LerpHandler_Float lerper;

	private bool WillUseLerper;

	private Vector2 DrawOffsetForExit;

	private float WaitTimer;

	private AwardHUD_Manager awardhud;

	private GachaLocation giftorigin;

	public bool StartedExitThisFrame;

	private SongTitle previoussong;

	public GachaRevealManager(GachaPair gachapair, Player player, bool _WillUseLerper = true, float _PauseBeforeGo = 0f, GachaLocation gachalocation = GachaLocation.None)
	{
		previoussong = MusicManager.CurrentlyPlayingSong;
		MusicManager.playsong(SongTitle.Chest, ref Game1.MusicMngr, restart: true, Looping: false);
		giftorigin = gachalocation;
		Position = Sengine.ReferenceScreenRes * 0.5f;
		chestmanager = new ChestManager(gachapair);
		gachaBG = new GachaRevealBG(gachapair.rarity_droptype);
		spinnerholder = new MultiSpinnerHolder();
		Exiting = false;
		lerper = new LerpHandler_Float();
		DrawOffsetForExit = Vector2.Zero;
		WillUseLerper = _WillUseLerper;
		WaitTimer = _PauseBeforeGo;
		awardhud = new AwardHUD_Manager(gachapair);
		GiveStuffToPlayer(gachapair, player);
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			player.stats.SetNewTutorialsShown(NEWTUTORIALS.Town_ShownMerchentGuy);
			TownTutorialManager.DeactivateTutorial(player);
		}
		if (TownTutorialManager.activetowntutorial != ActiveTownTutorial.ShowBarry)
		{
			player.SaveThisPlayer();
		}
	}

	private static PCSource GetGachaLocationToPCSource(GachaLocation gachaloc)
	{
		PCSource result = PCSource.None;
		switch (gachaloc)
		{
		case GachaLocation.Maria:
			result = PCSource.Colo;
			break;
		case GachaLocation.Advertising:
			result = PCSource.Advertising;
			break;
		case GachaLocation.Merchant:
			result = PCSource.Merchant;
			break;
		case GachaLocation.Achievement:
			result = PCSource.Achievement;
			break;
		case GachaLocation.BarryTheGhostShip:
			result = PCSource.Soft_GhostShip;
			break;
		case GachaLocation.Daily:
			result = PCSource.DailyCheckIn;
			break;
		case GachaLocation.EventReward:
			result = PCSource.EventReward;
			break;
		case GachaLocation.SellWeapons:
			result = PCSource.SellWeapons;
			break;
		}
		return result;
	}

	private void GiveStuffToPlayer(GachaPair gachapair, Player player)
	{
		switch (gachapair.GetGachaType())
		{
		case GACHATYPE.Weapon:
			player.inventory.weaponsInventory.GiveWeaponToPlayerFromPremiumGacha(gachapair.CountOrIndex, player);
			break;
		case GACHATYPE.Hero:
			if (gachapair.HSo > 0)
			{
				player.inventory.GiveHeroSouls(gachapair.HSo);
			}
			else
			{
				player.herostatusinfo.GiveHeroFromPreliumGacha(gachapair.CountOrIndex, player, gachapair.Weapon_Or_Hero_Or_Pet_Level);
			}
			break;
		case GACHATYPE.Gold:
			player.inventory.AddLootFromPremiumGacha(LootType.Gold, gachapair.CountOrIndex, player.pvp_ticketsystem, GetGachaLocationToPCSource(giftorigin), player.petinventory);
			break;
		case GACHATYPE.Resource:
			player.inventory.AddLootFromPremiumGacha(gachapair.loottype, gachapair.CountOrIndex, player.pvp_ticketsystem, GetGachaLocationToPCSource(giftorigin), player.petinventory);
			break;
		case GACHATYPE.PremiumCurrency:
			player.inventory.Gipc(gachapair.CountOrIndex, GetGachaLocationToPCSource(giftorigin));
			break;
		case GACHATYPE.PetToken:
			player.petinventory.FoundPetTockenInGacha((PETTYPE)gachapair.CountOrIndex, gachapair.Evolution_OrPetTokenCount);
			break;
		}
	}

	public bool UpdateGachaRevealManager(float DeltaTime, Player player)
	{
		bool flag = false;
		StartedExitThisFrame = false;
		if (WaitTimer > 0f)
		{
			WaitTimer -= DeltaTime;
		}
		else
		{
			spinnerholder.UpdateMultiSpinnerHolder(DeltaTime);
			chestmanager.UpdateChestManager(DeltaTime, player);
			if (chestmanager.itemgetmanager.IsComplete && awardhud.UpdateAwardHUD_Manager(DeltaTime, player) && !Exiting)
			{
				StartedExitThisFrame = true;
				Exiting = true;
				if (WillUseLerper)
				{
					lerper.SetLerp(SetStartingSize: true, 0f, -1200f, 3f);
				}
				else
				{
					chestmanager.StartLerpyExit();
					awardhud.StartLerpyExit();
					flag = true;
					MusicManager.playsong(previoussong, ref Game1.MusicMngr, restart: true);
				}
			}
			lerper.UpdateLerpHandler(DeltaTime);
			if (Exiting)
			{
				if (lerper.Value < -1024f && !flag)
				{
					flag = true;
					MusicManager.playsong(previoussong, ref Game1.MusicMngr, restart: true);
				}
				DrawOffsetForExit = new Vector2(lerper.Value, 0f);
			}
		}
		player.inputmap.ConsumBackButton();
		return flag;
	}

	public void DrawGachaRevealManager(SpriteBatch pointspritebatch)
	{
		gachaBG.DrawGachaRevealBG(pointspritebatch, DrawOffsetForExit);
		spinnerholder.DrawMultiSpinnerHolder(pointspritebatch, Position + DrawOffsetForExit + awardhud.SlideOffset);
		chestmanager.DrawChestManager(pointspritebatch, Position + DrawOffsetForExit + awardhud.SlideOffset, DrawOffsetForExit);
		awardhud.DRawAwardHUD_Manager(pointspritebatch, DrawOffsetForExit);
	}
}

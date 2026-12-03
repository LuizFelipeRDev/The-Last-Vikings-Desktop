using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.LootGrid;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class LootReveal
{
	private GiftPack giftstogive;

	private LootGridManager lootgridmanager;

	private LootList lootlist;

	private LootList GL;

	private bool HG;

	private int C;

	private float ScreenTimer;

	public bool IsReadyToExit;

	private PCSource source;

	private int PC;

	public LootReveal(GiftPack giftpack, Player player, HSData hsdata)
	{
		IsReadyToExit = false;
		giftstogive = giftpack;
		lootlist = new LootList(UseCon: false);
		GL = new LootList(UseCon: true);
		bool flag = false;
		int c = 0;
		for (int i = 0; i < giftpack.lootlist.Count; i++)
		{
			if (giftpack.lootlist[i].X == -1)
			{
				c = giftpack.lootlist[i].Y;
				flag = true;
			}
			else
			{
				lootlist.AddLootEntry((LootType)giftpack.lootlist[i].X, giftpack.lootlist[i].Y);
				GL.AddLootEntry((LootType)giftpack.lootlist[i].X, giftpack.lootlist[i].Y);
			}
		}
		if (giftpack.source == 0)
		{
			source = PCSource.OtherMessage;
		}
		else
		{
			source = PCSource.CompletingWave;
		}
		C = 0;
		if (flag && giftpack.CheckCheckSum())
		{
			C = c;
		}
		bool isFromHyperPremiumIAP = false;
		lootgridmanager = new LootGridManager(GL, C, giftstogive.HeroesToUnlock_WithLevel, giftstogive.WeaponsToGive_WithLevel, player, hsdata, isFromHyperPremiumIAP, giftpack.CS);
		HG = false;
		ScreenTimer = 0f;
		PC = C;
	}

	public void UpdateLootReveal(float DeltaTime, Player player)
	{
		lootgridmanager.UpdateLootGridManager(DeltaTime);
		if (!HG)
		{
			bool flag = false;
			for (int i = 0; i < GL.lootentries.Count; i++)
			{
				if (GL.lootentries[i].loottype == LootType.Pet)
				{
					player.petinventory.petstatuses[giftstogive.CS].GiveToken(GL.lootentries[i].GetPieceCount());
					flag = true;
				}
				else
				{
					player.inventory.AddLootFromMessage(GL.lootentries[i].loottype, GL.lootentries[i].GetPieceCount(), player.pvp_ticketsystem, source);
				}
			}
			if (giftstogive.CS != 0 && !flag)
			{
				if (giftstogive.CheckCheckSum())
				{
				}
				player.inventory.Gipc(C, source);
				C = 0;
				giftstogive.CS = 0;
			}
			if (giftstogive.HeroesToUnlock_WithLevel != null)
			{
				for (int j = 0; j < giftstogive.HeroesToUnlock_WithLevel.Count; j++)
				{
					if (giftstogive.HeroesToUnlock_WithLevel[j].X < player.herostatusinfo.herostatuses.Length)
					{
						if (player.herostatusinfo.herostatuses[giftstogive.HeroesToUnlock_WithLevel[j].X].Getherocollectedstatus() != HeroCollectedState.Found_And_Alive)
						{
							player.herostatusinfo.herostatuses[giftstogive.HeroesToUnlock_WithLevel[j].X].Setherocollectedstatus(HeroCollectedState.Found_And_Alive, player);
						}
						else
						{
							HSData hSData = new HSData();
							player.inventory.GiveHeroSouls(hSData.GetHSDropforHero((HEROTYPE)giftstogive.HeroesToUnlock_WithLevel[j].X, giftstogive.HeroesToUnlock_WithLevel[j].Y, 0, DropLocation.DeveloperMessage));
						}
						if (player.herostatusinfo.herostatuses[giftstogive.HeroesToUnlock_WithLevel[j].X].GetAsscensionLevel() < giftstogive.HeroesToUnlock_WithLevel[j].Y)
						{
							player.herostatusinfo.LevelUpFromGP(giftstogive.HeroesToUnlock_WithLevel[j].X, player, giftstogive.HeroesToUnlock_WithLevel[j].Y);
						}
					}
				}
			}
			if (giftstogive.WeaponsToGive_WithLevel != null)
			{
				for (int k = 0; k < giftstogive.WeaponsToGive_WithLevel.Count; k++)
				{
					if (giftstogive.WeaponsToGive_WithLevel[k].X < player.inventory.weaponsInventory.WeaponInventoryStatus.Length)
					{
						if (player.inventory.weaponsInventory.WeaponInventoryStatus[giftstogive.WeaponsToGive_WithLevel[k].X].CurrentUpgradeLevel <= giftstogive.WeaponsToGive_WithLevel[k].Y)
						{
							player.inventory.weaponsInventory.SetLVfromGP(giftstogive.WeaponsToGive_WithLevel[k].X, giftstogive.WeaponsToGive_WithLevel[k].Y);
						}
						player.inventory.weaponsInventory.GiveWeaponToPlayerFromGP(giftstogive.WeaponsToGive_WithLevel[k].X, player);
					}
				}
			}
			player.SaveThisPlayer();
			HG = true;
		}
		ScreenTimer += DeltaTime;
		if (ScreenTimer > 1.5f || (player.player.touchinput.MultiTouchTapArray[0].X > 0f && ScreenTimer > 0.3f))
		{
			IsReadyToExit = true;
		}
	}

	public void DrawLootReveal(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		lootgridmanager.DRawLootGridManager(pointspritebatch, Offset);
	}
}

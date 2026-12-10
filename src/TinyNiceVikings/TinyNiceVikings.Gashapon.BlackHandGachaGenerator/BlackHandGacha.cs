using System;
using System.Collections.Generic;
using TinyNiceVikings.Economy;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

internal class BlackHandGacha
{
	// Desktop: 50 HS ~= 1.000-1.250 gold when bought (1 HS ~= 20-25 gold).
	internal const int GoldRewardNormal = 400;

	internal const int GoldRewardRare = 450;

	internal const int GoldRewardVeryRare = 500;

	internal const int GoldRewardUltraRare = 550;

	public List<GachaPair> gachapairs;

	private int ConsecutiveGachas;

	private HSData hsdata;

	public BlackHandGacha()
	{
		ConsecutiveGachas = 1;
		hsdata = new HSData();
	}

	public void SetUpANewGacha(Player player)
	{
		int num = 3;
		if (ConsecutiveGachas % 3 == 0)
		{
		}
		if (ConsecutiveGachas % 10 == 0)
		{
		}
		for (int i = player.checkInSystem.bpred_Res.Count; i < 3; i++)
		{
			GachaPair gachaPair = new GachaPair();
			GetResources(gachaPair);
			Bpredict item = new Bpredict(gachaPair);
			player.checkInSystem.bpred_Res.Add(item);
		}
		for (int j = player.checkInSystem.bpred_Gold.Count; j < 3; j++)
		{
			GachaPair gachaPair2 = new GachaPair();
			GetGold(gachaPair2);
			Bpredict item2 = new Bpredict(gachaPair2);
			player.checkInSystem.bpred_Gold.Add(item2);
		}
		for (int k = player.checkInSystem.bpred_Hero.Count; k < 3; k++)
		{
			GachaPair gachaPair3 = new GachaPair();
			GetHero_Wepaon(gachaPair3, player, k);
			Bpredict item3 = new Bpredict(gachaPair3);
			player.checkInSystem.bpred_Hero.Add(item3);
		}
		// Older saves still hold gold predictions with the pre-rebalance
		// values (3.000-5.000). They are paid from the saved pair, so repair
		// any out-of-range reward before it reaches the shop.
		for (int m = 0; m < player.checkInSystem.bpred_Gold.Count; m++)
		{
			GachaPair savedGold = player.checkInSystem.bpred_Gold[m].Gac;
			if (savedGold.GetGachaType() == GACHATYPE.Gold && (savedGold.CountOrIndex < GoldRewardNormal || savedGold.CountOrIndex > GoldRewardUltraRare))
			{
				GetGold(savedGold);
			}
		}
		gachapairs = new List<GachaPair>();
		for (int l = 0; l < num; l++)
		{
			GachaPair gachaPair4 = l switch
			{
				0 => player.checkInSystem.bpred_Res[0].Gac, 
				1 => player.checkInSystem.bpred_Gold[0].Gac, 
				_ => player.checkInSystem.bpred_Hero[0].Gac, 
			};
			gachaPair4.HackSilverCost = EconomyData.GetCostForBlackHand(gachaPair4.GetGachaType());
			if (gachaPair4.HackSilverCost < 29)
			{
				throw new Exception("");
			}
			gachapairs.Add(gachaPair4);
		}
	}

	private void GetGold(GachaPair GP)
	{
		GP.SetGachaType(GACHATYPE.Gold);
		GP.rarity_droptype = GetGoldSeed();
		// Keep the max below 50 * 19.6 ~= 980 so this ball can't be a gold loop.
		if (GP.rarity_droptype == RarityDropType.Normal)
		{
			GP.CountOrIndex = GoldRewardNormal;
		}
		else if (GP.rarity_droptype == RarityDropType.Rare)
		{
			GP.CountOrIndex = GoldRewardRare;
		}
		else if (GP.rarity_droptype == RarityDropType.VeryRare)
		{
			GP.CountOrIndex = GoldRewardVeryRare;
		}
		else
		{
			GP.CountOrIndex = GoldRewardUltraRare;
		}
	}

	public RarityDropType GetStandardSeed()
	{
		RarityDropType rarityDropType = RarityDropType.Normal;
		int num = Game1.Rnd.Next(0, 11);
		if (num < 5)
		{
			return RarityDropType.Normal;
		}
		if (num < 8)
		{
			return RarityDropType.Rare;
		}
		if (num < 10)
		{
			return RarityDropType.VeryRare;
		}
		return RarityDropType.VeryRare;
	}

	public RarityDropType GetGoldSeed()
	{
		RarityDropType rarityDropType = RarityDropType.Normal;
		int num = Game1.Rnd.Next(0, 9);
		if (num < 3)
		{
			return RarityDropType.Rare;
		}
		if (num < 6)
		{
			return RarityDropType.VeryRare;
		}
		return RarityDropType.UltraRare;
	}

	public RarityDropType GetStandardSeedForResources()
	{
		RarityDropType rarityDropType = RarityDropType.Normal;
		int num = Game1.Rnd.Next(0, 10);
		if (num < 5)
		{
			return RarityDropType.Rare;
		}
		if (num < 9)
		{
			return RarityDropType.VeryRare;
		}
		return RarityDropType.VeryRare;
	}

	private void GetResources(GachaPair GP)
	{
		GP.SetGachaType(GACHATYPE.Resource);
		switch (Game1.Rnd.Next(0, 4))
		{
		case 0:
			GP.loottype = LootType.Wood;
			break;
		case 1:
			GP.loottype = LootType.Nails;
			break;
		case 2:
			GP.loottype = LootType.Rope;
			break;
		case 3:
			GP.loottype = LootType.Cloth;
			break;
		}
		GP.rarity_droptype = GetStandardSeedForResources();
		GP.rarity_droptype = RarityDropType.UltraRare;
		GP.CountOrIndex = 80;
	}

	private void GetHero_Wepaon(GachaPair GP, Player player, int BpredIndex)
	{
		GP.SetGachaType(GACHATYPE.WeaponOrHero);
		HEROTYPE hEROTYPE = HEROTYPE.None;
		Weapon weapon = Weapon.None;
		int num = Game1.Rnd.Next(0, 10);
		RarityDropType raritytype = RarityDropType.Normal;
		if (num < 4)
		{
			int num2 = 0;
			int num3 = player.stats.PremiumGachas_SinceHeroes + 1;
			bool flag = false;
			while (num3 > 0 && !flag)
			{
				if (hEROTYPE == HEROTYPE.None)
				{
					hEROTYPE = HeroGachaList.getHeroFromRareGachaList(RarityDropType.Rare, ref raritytype);
					if (player.herostatusinfo.herostatuses[(int)hEROTYPE].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound)
					{
						GP.CountOrIndex = (int)hEROTYPE;
						GP.rarity_droptype = raritytype;
						GP.SetHeroType(player, hsdata, DropLocation.Barry);
						GP.SetGachaType(GACHATYPE.Hero);
						player.stats.PremiumGachas_SinceHeroes = 0;
						flag = true;
					}
					else if (Game1.Rnd.Next(0, 3) != 0)
					{
						hEROTYPE = HEROTYPE.None;
					}
					else if (num2 > 10)
					{
						flag = true;
					}
				}
				num3--;
				num2++;
				if (num2 > 100)
				{
					break;
				}
			}
			if (hEROTYPE != HEROTYPE.None)
			{
				GP.CountOrIndex = (int)hEROTYPE;
				GP.SetHeroType(player, hsdata, DropLocation.Barry);
				GP.SetGachaType(GACHATYPE.Hero);
			}
		}
		if (GP.GetGachaType() != GACHATYPE.Hero)
		{
			player.stats.PremiumGachas_SinceHeroes++;
			while (weapon == Weapon.None)
			{
				weapon = WeaponGachaListt.getWeaponForPremiumGacha(RarityDropType.Rare, ref raritytype);
			}
			GP.rarity_droptype = raritytype;
			GP.CountOrIndex = (int)weapon;
			GP.SetGachaType(GACHATYPE.Weapon);
		}
		else
		{
			GP.SetHeroType(player, hsdata, DropLocation.Barry);
			GP.SetGachaType(GACHATYPE.Hero);
		}
		if (player.stats.GachaC_GachaWeaponHero_Opened == 0 && BpredIndex == 0)
		{
			GP.rarity_droptype = RarityDropType.Rare;
			GP.CountOrIndex = 1;
			GP.SetHeroType(player, hsdata, DropLocation.Barry);
			GP.SetGachaType(GACHATYPE.Hero);
		}
	}
}

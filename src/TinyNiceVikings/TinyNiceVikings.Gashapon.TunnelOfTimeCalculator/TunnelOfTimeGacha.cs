using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Gashapon.TunnelOfTimeCalculator;

internal class TunnelOfTimeGacha
{
	public GachaPair gacha;

	public TunnelOfTimeGacha(Player player)
	{
		GetGachaForTunnelOfTime(player);
	}

	public RarityDropType GetVideoGachaSeed()
	{
		RarityDropType rarityDropType = RarityDropType.Normal;
		int num = Game1.Rnd.Next(0, 100);
		if (num < 70)
		{
			return RarityDropType.Normal;
		}
		if (num < 90)
		{
			return RarityDropType.Rare;
		}
		return RarityDropType.VeryRare;
	}

	public void GetGachaForTunnelOfTime(Player player)
	{
		gacha = new GachaPair();
		if (Game1.Rnd.Next(0, 100) < TunnelOfTimeDesktopRules.GoldPrizeChancePercent)
		{
			gacha.SetGachaType(GACHATYPE.Gold);
			gacha.loottype = LootType.Gold;
			gacha.rarity_droptype = RarityDropType.Normal;
			gacha.CountOrIndex = TunnelOfTimeDesktopRules.GoldPrizeAmount;
		}
		else
		{
			gacha.rarity_droptype = GetVideoGachaSeed();
			switch (gacha.rarity_droptype)
			{
			case RarityDropType.Normal:
				gacha.CountOrIndex = 2;
				break;
			case RarityDropType.Rare:
				gacha.CountOrIndex = 4;
				break;
			case RarityDropType.VeryRare:
				gacha.CountOrIndex = 8;
				break;
			default:
				gacha.CountOrIndex = 2;
				break;
			}
			int num = Game1.Rnd.Next(0, 100);
			gacha.SetGachaType(GACHATYPE.Resource);
			if (num < 25)
			{
				gacha.loottype = LootType.Rope;
			}
			else if (num < 50)
			{
				gacha.loottype = LootType.Nails;
			}
			else if (num < 75)
			{
				gacha.loottype = LootType.Wood;
			}
			else
			{
				gacha.loottype = LootType.Cloth;
			}
		}
		player.stats.VideoViewer_PremiumStacker++;
		if (player.stats.VideoViewer_PremiumStacker >= TunnelOfTimeDesktopRules.SpinsPerHacksilverBonus)
		{
			player.stats.VideoViewer_PremiumStacker = 0;
			gacha.SetGachaType(GACHATYPE.PremiumCurrency);
			gacha.rarity_droptype = RarityDropType.VeryRare;
			gacha.CountOrIndex = TunnelOfTimeDesktopRules.RollHacksilverBonus();
			// The cave closes until the player spends stamina on a raid again.
			TunnelOfTimeDesktopRules.BeginRecharge(player);
		}
	}
}

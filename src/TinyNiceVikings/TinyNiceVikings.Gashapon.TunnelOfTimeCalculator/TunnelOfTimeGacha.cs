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
		gacha.rarity_droptype = GetVideoGachaSeed();
		switch (gacha.rarity_droptype)
		{
		case RarityDropType.Normal:
			gacha.CountOrIndex = 4;
			break;
		case RarityDropType.Rare:
			gacha.CountOrIndex = 6;
			break;
		case RarityDropType.VeryRare:
			gacha.CountOrIndex = 8;
			break;
		case RarityDropType.UltraRare:
			gacha.CountOrIndex = 10;
			break;
		}
		int num = Game1.Rnd.Next(0, 100);
		if (num < 20)
		{
			gacha.SetGachaType(GACHATYPE.Resource);
			gacha.loottype = LootType.Rope;
		}
		else if (num < 40)
		{
			gacha.SetGachaType(GACHATYPE.Resource);
			gacha.loottype = LootType.Nails;
		}
		else if (num < 60)
		{
			gacha.SetGachaType(GACHATYPE.Resource);
			gacha.loottype = LootType.Wood;
		}
		else if (num < 80)
		{
			gacha.SetGachaType(GACHATYPE.Resource);
			gacha.loottype = LootType.Cloth;
		}
		else
		{
			gacha.SetGachaType(GACHATYPE.Gold);
			gacha.loottype = LootType.Gold;
			gacha.rarity_droptype = RarityDropType.Normal;
			gacha.CountOrIndex = 250;
		}
		player.stats.VideoViewer_PremiumStacker++;
		if (player.stats.VideoViewer_PremiumStacker > 10 && Game1.Rnd.Next(0, 10) == 0)
		{
			player.stats.VideoViewer_PremiumStacker = 0;
			gacha.SetGachaType(GACHATYPE.PremiumCurrency);
			gacha.rarity_droptype = RarityDropType.VeryRare;
			gacha.CountOrIndex = 5;
		}
	}
}

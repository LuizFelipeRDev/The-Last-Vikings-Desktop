using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl.gs;

internal class gst
{
	public GachaPair gc;

	public gst(Player player)
	{
		gc = new GachaPair();
		if (player.checkInSystem.TreasureTrackerHasBeenClaimedToday)
		{
			gc.SetGachaType(GACHATYPE.Gold);
			gc.CountOrIndex = 1;
		}
		else
		{
			if (player.stats.MariaTreasureTaken == 0)
			{
				gc.SetGachaType(GACHATYPE.PremiumCurrency);
				gc.CountOrIndex = 5;
				gc.rarity_droptype = RarityDropType.UltraRare;
			}
			else
			{
				gc.SetGachaType(GACHATYPE.PremiumCurrency);
				gc.CountOrIndex = 5;
				gc.rarity_droptype = RarityDropType.UltraRare;
			}
			if (GameFlags.IsValentines)
			{
				gc.SetGachaType(GACHATYPE.PetToken);
				gc.CountOrIndex = 16;
				gc.rarity_droptype = RarityDropType.UltraRare;
				gc.Evolution_OrPetTokenCount = 8;
			}
		}
		player.stats.MariaTreasureTaken++;
		player.achievements.HasMetTreasureTracker(player.stats.MariaTreasureTaken);
	}
}

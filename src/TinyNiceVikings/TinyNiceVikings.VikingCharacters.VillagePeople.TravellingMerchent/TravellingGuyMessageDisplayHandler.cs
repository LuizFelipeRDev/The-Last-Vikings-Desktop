using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Iap;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class TravellingGuyMessageDisplayHandler
{
	public LootList lootlist;

	public int PremiumCurrency;

	public SalesmanMessageType salesmanMessageType;

	public GachaPair gachapair;

	public VikingsPType apytype;

	public void SetLootList(LootList _lootlist, int _PremiumCurrency, SalesmanMessageType _messagetype, GachaPair _gachapair, VikingsPType _apt)
	{
		apytype = _apt;
		salesmanMessageType = _messagetype;
		if (_messagetype == SalesmanMessageType.Gift)
		{
			gachapair = _gachapair;
		}
		lootlist = new LootList(UseCon: true);
		if (_messagetype != SalesmanMessageType.MonsterBox)
		{
			int itemCount = _lootlist.GetItemCount(LootType.Gold);
			lootlist.AddLootEntry(LootType.Gold, itemCount);
			if (itemCount > 0)
			{
				itemCount = _lootlist.GetItemCount(LootType.Wood);
			}
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.Wood, itemCount);
			}
			itemCount = _lootlist.GetItemCount(LootType.Nails);
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.Nails, itemCount);
			}
			itemCount = _lootlist.GetItemCount(LootType.Cloth);
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.Cloth, itemCount);
			}
			itemCount = _lootlist.GetItemCount(LootType.Rope);
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.Rope, itemCount);
			}
			itemCount = _lootlist.GetItemCount(LootType.heroSoul);
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.heroSoul, itemCount);
			}
			itemCount = _lootlist.GetItemCount(LootType.Pet);
			if (itemCount > 0)
			{
				lootlist.AddLootEntry(LootType.Pet, itemCount);
			}
			PremiumCurrency = _PremiumCurrency;
		}
	}
}

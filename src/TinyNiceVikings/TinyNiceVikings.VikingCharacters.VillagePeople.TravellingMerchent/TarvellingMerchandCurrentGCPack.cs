using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class TarvellingMerchandCurrentGCPack
{
	private LootList loottoGive;

	private int Xp;

	public SalesmanMessageType salemanmessagetype;

	public TarvellingMerchandCurrentGCPack(LootList loot, SalesmanMessageType _salemanmessagetype, int _Xp = 0)
	{
		salemanmessagetype = _salemanmessagetype;
	}

	public void SetXps()
	{
	}
}

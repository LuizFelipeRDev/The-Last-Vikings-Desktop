using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;

internal class AlchemistData
{
	public LocationOfSpend spendloc;

	public int HCS;

	public LootList lootlist;

	public AlchemistData(LocationOfSpend _spendloc, int _HCS, LootList _lootlist)
	{
		HCS = _HCS;
		spendloc = _spendloc;
		lootlist = _lootlist;
	}

	public PCSource GetSpendLoc()
	{
		if (spendloc == LocationOfSpend.BoatSeat || spendloc == LocationOfSpend.NewBoat)
		{
			return PCSource.Alchemist_Boat;
		}
		if (spendloc == LocationOfSpend.SiegeTower_Barracks || spendloc == LocationOfSpend.SiegeTower_BarSpeed || spendloc == LocationOfSpend.SiegeTower_Herores || spendloc == LocationOfSpend.SiegeTower_RecruitTraining)
		{
			return PCSource.Alchemist_Siege;
		}
		return PCSource.None;
	}

	public int GetHCS()
	{
		return HCS / 2 * -1;
	}
}

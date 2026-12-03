using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class LevelUpCost
{
	public LootList GetHeroLevelUpCostAsLootList(Player player, int HeroIndex)
	{
		LootList lootList = new LootList(UseCon: false);
		int num = player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel() + 1;
		switch (num)
		{
		case 1:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		case 2:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		case 3:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		case 4:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		case 5:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		default:
			lootList.AddLootEntry(LootType.Gold, GetCostForLevel(num));
			break;
		}
		return lootList;
	}

	public int GetCostForLevel(int Level)
	{
		int num = 11111110;
		return Level switch
		{
			1 => 500, 
			2 => 1000, 
			3 => 5000, 
			4 => 10000, 
			5 => 50000, 
			_ => 50000, 
		};
	}
}

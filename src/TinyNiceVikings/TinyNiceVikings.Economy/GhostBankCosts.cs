using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class GhostBankCosts
{
	public int GetLevel(LootType loottype, Player player)
	{
		int num = 0;
		int NextValue = 0;
		int count = player.inventory.CurrentGhostBankCaps.GetCount(loottype, QuickGet: false);
		while (NextValue < count)
		{
			GetGhostVaultCost(loottype, player, out NextValue, NextValue);
			num++;
		}
		return num;
	}

	public int GetGhostVaultCost(LootType loottype, Player player, out int NextValue, int Override = -1)
	{
		int num = Override;
		if (Override == -1)
		{
			num = player.inventory.CurrentGhostBankCaps.GetCount(loottype, QuickGet: false);
		}
		NextValue = 0;
		int num2 = 0;
		switch (num)
		{
		case 0:
			NextValue = 5;
			num2 = NextValue * 2;
			break;
		case 5:
			NextValue = 10;
			num2 = NextValue * 2;
			break;
		default:
			NextValue = num + 10;
			num2 = ((NextValue >= 50) ? ((NextValue >= 75) ? ((NextValue >= 200) ? ((NextValue >= 400) ? ((NextValue >= 600) ? (NextValue * 50) : (NextValue * 25)) : (NextValue * 15)) : (NextValue * 10)) : (NextValue * 7)) : (NextValue * 5));
			break;
		}
		if (loottype == LootType.Gold)
		{
			num2 /= 4;
		}
		return num2;
	}
}

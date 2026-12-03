using TinyNiceVikings.Economy;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.LootVault.GhostBank;

internal class GhostBankResourceInfo
{
	public LootType resourceKind;

	public int currentResourceCount;

	public int upgradeCost;

	public int currentLevel;

	public int currentCapacity;

	public bool isSafe;

	public int amountSafeOrRisky;

	public int nextLevelCapacityIncrement;

	private static GhostBankCosts ghostbankcosts = new GhostBankCosts();

	internal static GhostBankResourceInfo GenerateGhostBankResourceInfo(LootType _lootType, Player _player)
	{
		GhostBankCosts ghostBankCosts = new GhostBankCosts();
		GhostBankResourceInfo ghostBankResourceInfo = new GhostBankResourceInfo();
		ghostBankResourceInfo.resourceKind = _lootType;
		ghostBankResourceInfo.amountSafeOrRisky = _player.inventory.InvisibleLootlist.GetItemCount(_lootType);
		ghostBankResourceInfo.currentCapacity = _player.inventory.CurrentGhostBankCaps.GetCount(_lootType, QuickGet: true);
		int NextValue;
		int ghostVaultCost = ghostBankCosts.GetGhostVaultCost(_lootType, _player, out NextValue);
		ghostBankResourceInfo.nextLevelCapacityIncrement = NextValue - ghostBankResourceInfo.currentCapacity;
		ghostBankResourceInfo.upgradeCost = ghostVaultCost;
		ghostBankResourceInfo.currentLevel = ghostbankcosts.GetLevel(_lootType, _player);
		ghostBankResourceInfo.currentResourceCount = _player.inventory.GetItemCount(_lootType);
		ghostBankResourceInfo.isSafe = ghostBankResourceInfo.currentResourceCount <= ghostBankResourceInfo.currentCapacity;
		if (!ghostBankResourceInfo.isSafe)
		{
			ghostBankResourceInfo.amountSafeOrRisky = _player.inventory.GetItemCount(_lootType);
			int itemCount = _player.inventory.InvisibleLootlist.GetItemCount(_lootType);
			ghostBankResourceInfo.amountSafeOrRisky -= ghostBankResourceInfo.currentCapacity;
			ghostBankResourceInfo.amountSafeOrRisky -= itemCount;
			if (ghostBankResourceInfo.amountSafeOrRisky >= 0)
			{
			}
		}
		return ghostBankResourceInfo;
	}
}

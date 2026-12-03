using System;
using System.Collections.Generic;
using System.Linq;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Economy;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.WeaponMergeReveal;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings;

internal class WeaponsInventory
{
	public ActiveWeapon[] WeaponInventoryStatus;

	public List<Vector2Int> CurrelyEquippedWeaponIndexes;

	public List<int> WeaponsEarned_ButNotTransferred;

	public WeaponsInventory()
	{
		WeaponInventoryStatus = new ActiveWeapon[51];
		CurrelyEquippedWeaponIndexes = new List<Vector2Int>();
		for (int i = 0; i < 4; i++)
		{
			Vector2Int item = new Vector2Int(-1, -1);
			CurrelyEquippedWeaponIndexes.Add(item);
		}
		MakeNewWeapons();
	}

	public void SellWeapons(int WeponIndex)
	{
		if (WeponIndex >= 0 && WeaponInventoryStatus[WeponIndex].NumberHeldInReserve > 0)
		{
			if (WeaponInventoryStatus[WeponIndex].IsCurrentlyInUse)
			{
				WeaponInventoryStatus[WeponIndex].NumberHeldInReserve = 0;
			}
			else
			{
				WeaponInventoryStatus[WeponIndex].NumberHeldInReserve = 1;
			}
		}
	}

	public bool TryToUnNewThisIcon(int Index)
	{
		if (Index >= 1 && WeaponInventoryStatus[Index].IsNew)
		{
			WeaponInventoryStatus[Index].IsNew = false;
			return true;
		}
		return false;
	}

	public int GetNumberOfUniqueWeaponsInReserve(bool ExcludeEquipped)
	{
		int num = 0;
		for (int i = 0; i < WeaponInventoryStatus.Length; i++)
		{
			if (WeaponInventoryStatus[i].NumberHeldInReserve > 0 && (!ExcludeEquipped || !WeaponInventoryStatus[i].IsCurrentlyInUse))
			{
				num++;
			}
		}
		return num;
	}

	public bool PerformMerge(int WeaponIndex, int Percentage, int GoldCost, Player player)
	{
		bool flag = false;
		if (player.inventory.SpendGold(GoldCost, player.pvp_ticketsystem, LocationOfSpend.ForgeWeapon))
		{
			flag = WeaponMerging.TryTomergeweapon(Percentage, WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel + 1, player.inventory.weaponsInventory.WeaponInventoryStatus[WeaponIndex].MergeAtemptsForThisLevel, player.stats, player.achievements, player);
			WeaponMergeRevealManager.WeaponIndexForReveal = WeaponIndex;
			WeaponMergeRevealManager.WeaponMergeWasSuccess = flag;
			WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve--;
			if (flag)
			{
				WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel++;
				WeaponInventoryStatus[WeaponIndex].MergeAtemptsForThisLevel = 0;
				Gpgs_Weapons.WeaponForgeSuccess();
			}
			else
			{
				WeaponInventoryStatus[WeaponIndex].MergeAtemptsForThisLevel++;
				Gpgs_Weapons.WeaponForgesFailed();
			}
			player.SaveThisPlayer();
		}
		return flag;
	}

	public int GetNumberOfEquippedWeapons()
	{
		int num = 0;
		for (int i = 0; i < CurrelyEquippedWeaponIndexes.Count; i++)
		{
			if (CurrelyEquippedWeaponIndexes[i].X > -1)
			{
				num++;
			}
		}
		return num;
	}

	public void PreGiveWeaponFromGacha(int WeaponIndex)
	{
		if (WeaponsEarned_ButNotTransferred == null)
		{
			WeaponsEarned_ButNotTransferred = new List<int>();
		}
		if (WeaponIndex > -1 && WeaponIndex < WeaponInventoryStatus.Count())
		{
			WeaponsEarned_ButNotTransferred.Add(WeaponIndex);
		}
	}

	public void ConfirmTransferWeaponsFromtempGachaListToPermanent(Player player)
	{
		for (int i = 0; i < CurrelyEquippedWeaponIndexes.Count; i++)
		{
			for (int j = 0; j < WeaponsEarned_ButNotTransferred.Count; j++)
			{
				if (WeaponsEarned_ButNotTransferred[j] == CurrelyEquippedWeaponIndexes[i].X)
				{
					ShortCutmanager.UpgradeWeapon = true;
				}
			}
		}
		for (int k = 0; k < WeaponsEarned_ButNotTransferred.Count; k++)
		{
			WeaponInventoryStatus[WeaponsEarned_ButNotTransferred[k]].GiveNewWeaponToThisSlot(player);
		}
		WeaponsEarned_ButNotTransferred = new List<int>();
	}

	public void GiveWeaponToPlayerFromPremiumGacha(int WeaponIndex, Player player)
	{
		if (WeaponIndex < WeaponInventoryStatus.Length)
		{
			WeaponInventoryStatus[WeaponIndex].GiveNewWeaponToThisSlot(player);
		}
	}

	public void GiveWeaponToPlayerFromGP(int WeaponIndex, Player player)
	{
		if (WeaponIndex < WeaponInventoryStatus.Length)
		{
			WeaponInventoryStatus[WeaponIndex].GiveNewWeaponToThisSlot(player);
		}
	}

	public void SetLVfromGP(int WeaponIndex, int L)
	{
		if (WeaponIndex < WeaponInventoryStatus.Length && (float)L < WeaponData.MaxNumberOfLevelsForWeaponUpgrades)
		{
			WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel = L;
		}
	}

	public bool DoesPlayerHaveWeaponToTranfer()
	{
		bool result = false;
		if (WeaponsEarned_ButNotTransferred != null && WeaponsEarned_ButNotTransferred.Count > 0)
		{
			result = true;
		}
		return result;
	}

	public bool CanThisWeaponBeUpgraded(int WeaponIndex)
	{
		int num = 0;
		for (int i = 0; i < CurrelyEquippedWeaponIndexes.Count; i++)
		{
			if (CurrelyEquippedWeaponIndexes[i].X == WeaponIndex)
			{
				num = 1;
			}
		}
		if (WeaponIndex > -1 && WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve > -1)
		{
			num += WeaponInventoryStatus[WeaponIndex].NumberHeldInReserve;
		}
		bool result = false;
		if (num > 1 && (float)WeaponInventoryStatus[WeaponIndex].CurrentUpgradeLevel < WeaponData.MaxNumberOfLevelsForWeaponUpgrades)
		{
			result = true;
		}
		return result;
	}

	public int GetNumberOfWeaponsThatCanBeUpgraded(out int LowestLevelToBeUpgraded, bool ActiveWeaponsOnly = true)
	{
		LowestLevelToBeUpgraded = -1;
		int num = 0;
		if (ActiveWeaponsOnly)
		{
			for (int i = 0; i < CurrelyEquippedWeaponIndexes.Count; i++)
			{
				if (CurrelyEquippedWeaponIndexes[i].X > -1 && WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].NumberHeldInReserve > 0 && WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].CurrentUpgradeLevel < WeaponData.GetHighestLevelForWeapon())
				{
					num++;
					if (LowestLevelToBeUpgraded < 0)
					{
						LowestLevelToBeUpgraded = WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].CurrentUpgradeLevel;
					}
					else if (WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].CurrentUpgradeLevel < LowestLevelToBeUpgraded)
					{
						LowestLevelToBeUpgraded = WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].CurrentUpgradeLevel;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < WeaponInventoryStatus.Length; j++)
			{
				if (WeaponInventoryStatus[j].NumberHeldInReserve > 0 && WeaponInventoryStatus[j].CurrentUpgradeLevel < WeaponData.GetHighestLevelForWeapon())
				{
					num++;
					if (LowestLevelToBeUpgraded < 0)
					{
						LowestLevelToBeUpgraded = WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[j].X].CurrentUpgradeLevel;
					}
					else if (WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[j].X].CurrentUpgradeLevel < LowestLevelToBeUpgraded)
					{
						LowestLevelToBeUpgraded = WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[j].X].CurrentUpgradeLevel;
					}
				}
			}
		}
		return num;
	}

	public int GetNumberOfNearlyBrokenWeaponsThatAreEquipped()
	{
		int num = 0;
		for (int i = 0; i < CurrelyEquippedWeaponIndexes.Count; i++)
		{
			if (CurrelyEquippedWeaponIndexes[i].X > -1 && WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[i].X].BattlesRemainingUntilDestroyed < ActiveWeapon.NumberOfBattlesRemainingUntilShowAlert)
			{
				num++;
			}
		}
		return num;
	}

	private void MakeNewWeapons()
	{
		WeaponInventoryStatus = new ActiveWeapon[51];
		for (int i = 0; i < 51; i++)
		{
			WeaponInventoryStatus[i] = new ActiveWeapon((Weapon)i);
		}
	}

	public TryToAssignWeaponResult TryToSwapThisACtiveWeaponWithAnotherActiveSlot(int SlotWeaponWasPicedUpFrom, int SlotTryingToBeDroppedIn, Player player)
	{
		TryToAssignWeaponResult result = TryToAssignWeaponResult.CannotBePlaced_UnknownError;
		if (SlotTryingToBeDroppedIn == -1)
		{
			result = TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot;
		}
		else
		{
			int x = CurrelyEquippedWeaponIndexes[SlotWeaponWasPicedUpFrom].X;
			CurrelyEquippedWeaponIndexes[SlotWeaponWasPicedUpFrom] = new Vector2Int(CurrelyEquippedWeaponIndexes[SlotTryingToBeDroppedIn].X, CurrelyEquippedWeaponIndexes[SlotTryingToBeDroppedIn].Y);
			CurrelyEquippedWeaponIndexes[SlotTryingToBeDroppedIn].X = x;
			player.pvp_ticketsystem.SetUploadArmy();
		}
		return result;
	}

	public TryToAssignWeaponResult CanWeaponBePlaced(int WeaponToBePlacedSlotIndex, Weapon WeaponTypeTryingToBePlaced)
	{
		TryToAssignWeaponResult tryToAssignWeaponResult = TryToAssignWeaponResult.CannotBePlaced_UnknownError;
		if (WeaponToBePlacedSlotIndex >= CurrelyEquippedWeaponIndexes.Count)
		{
			throw new Exception("YOU ARE PLACING IN A SLOT THAT DOESNT EXIST - if your placement slots went up, you need to catch the growth and better assign it");
		}
		tryToAssignWeaponResult = ((CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X != -1) ? ((CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X == (int)WeaponTypeTryingToBePlaced) ? TryToAssignWeaponResult.CanBeMerged : ((WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X].BattlesRemainingUntilDestroyed > 0) ? TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot : TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot_WeaponInSlotIsDestroyed)) : TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty);
		if (WeaponInventoryStatus[(int)WeaponTypeTryingToBePlaced].IsCurrentlyInUse && tryToAssignWeaponResult != TryToAssignWeaponResult.CanBeMerged)
		{
			tryToAssignWeaponResult = TryToAssignWeaponResult.CannotBePlacedOrSwapped_AnotherSlotHasSameWeapon;
		}
		return tryToAssignWeaponResult;
	}

	public void UnnasignWeapon(int CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex, Player player)
	{
		if (CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex >= 0 && CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex < CurrelyEquippedWeaponIndexes.Count && CurrelyEquippedWeaponIndexes[CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex].X > -1 && CurrelyEquippedWeaponIndexes[CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex].X < WeaponInventoryStatus.Length)
		{
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex].X].NumberHeldInReserve++;
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex].X].IsCurrentlyInUse = false;
			CurrelyEquippedWeaponIndexes[CurrelyEquippedWeaponIndexes_WeaponToBePlacedSlotIndex].X = -1;
			player.pvp_ticketsystem.SetUploadArmy();
		}
	}

	public void AssignWepon(int WeaponToBePlacedSlotIndex, TryToAssignWeaponResult assigntype, Weapon weapontype, Player player)
	{
		switch (assigntype)
		{
		case TryToAssignWeaponResult.WeapponCanBePlacedInThisSlot_AsItIsEmpty:
			CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X = (int)weapontype;
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X].IsCurrentlyInUse = true;
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X].NumberHeldInReserve--;
			player.pvp_ticketsystem.SetUploadArmy();
			break;
		case TryToAssignWeaponResult.WeapinCanBeSwappedWithOneInSlot:
			UnnasignWeapon(WeaponToBePlacedSlotIndex, player);
			CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X = (int)weapontype;
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X].IsCurrentlyInUse = true;
			WeaponInventoryStatus[CurrelyEquippedWeaponIndexes[WeaponToBePlacedSlotIndex].X].NumberHeldInReserve--;
			break;
		}
		player.annalyicsSaveFlags.WPN_DragWeaponIcon();
	}

	public void SaveWeaponsInvetory(Writer writer)
	{
		writer.WriteInt("a", WeaponInventoryStatus.Length);
		for (int i = 0; i < WeaponInventoryStatus.Length; i++)
		{
			WeaponInventoryStatus[i].SaveThisWeapon(writer);
		}
		writer.WriteInt("a", CurrelyEquippedWeaponIndexes.Count);
		for (int j = 0; j < CurrelyEquippedWeaponIndexes.Count; j++)
		{
			writer.WriteInt("a", CurrelyEquippedWeaponIndexes[j].X);
		}
	}

	public void LoadWeaponsInventory(Reader reader)
	{
		MakeNewWeapons();
		int _out = 0;
		reader.ReadInt("a", ref _out);
		for (int i = 0; i < _out; i++)
		{
			WeaponInventoryStatus[i].LoadThisWeapon(reader);
		}
		CurrelyEquippedWeaponIndexes = new List<Vector2Int>();
		reader.ReadInt("a", ref _out);
		for (int j = 0; j < _out; j++)
		{
			int _out2 = 0;
			reader.ReadInt("a", ref _out2);
			CurrelyEquippedWeaponIndexes.Add(new Vector2Int(_out2, 0));
		}
	}

	public void LoadV33(Reader reader)
	{
		for (int i = 0; i < WeaponInventoryStatus.Length; i++)
		{
			WeaponInventoryStatus[i].LoadV33(reader);
		}
		int _out = 0;
		for (int j = 0; j < CurrelyEquippedWeaponIndexes.Count; j++)
		{
			reader.ReadInt("a", ref _out);
			CurrelyEquippedWeaponIndexes[j].Y = _out;
		}
	}

	public void SaveV33(Writer writer)
	{
		for (int i = 0; i < WeaponInventoryStatus.Length; i++)
		{
			WeaponInventoryStatus[i].SaveV33(writer);
		}
		for (int j = 0; j < CurrelyEquippedWeaponIndexes.Count; j++)
		{
			writer.WriteInt("a", CurrelyEquippedWeaponIndexes[j].Y);
		}
	}
}

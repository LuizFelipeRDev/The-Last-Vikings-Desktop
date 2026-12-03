using System;
using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings.LootUsage;

internal class LootList
{
	public List<LootEntry> lootentries;

	private bool UsingCon;

	public LootList(bool UseCon)
	{
		UsingCon = UseCon;
		lootentries = new List<LootEntry>();
	}

	public void AddLootEntry(LootType loottype, int NumberOfEntries)
	{
		if (loottype == LootType.Nothing)
		{
			return;
		}
		bool flag = false;
		foreach (LootEntry lootentry in lootentries)
		{
			if (lootentry.loottype == loottype)
			{
				flag = true;
				lootentry.AddPieceCount(NumberOfEntries);
			}
		}
		if (!flag)
		{
			LootEntry item = new LootEntry(loottype, NumberOfEntries, UsingCon);
			lootentries.Add(item);
		}
	}

	internal static void VallidateInvisibleCurrency(Player player)
	{
		DoThin(LootType.Gold, player);
		DoThin(LootType.Wood, player);
		DoThin(LootType.Rope, player);
		DoThin(LootType.Cloth, player);
		DoThin(LootType.Nails, player);
	}

	private static void DoThin(LootType loottype, Player player)
	{
		int count = player.inventory.CurrentGhostBankCaps.GetCount(loottype, QuickGet: true);
		int itemCount = player.inventory.GetItemCount(loottype);
		int itemCount2 = player.inventory.InvisibleLootlist.GetItemCount(loottype);
		if (count + itemCount2 > itemCount)
		{
			player.inventory.InvisibleLootlist.ForceSetItemCount(loottype, Math.Max(0, itemCount - count));
		}
	}

	public int SubtractAsMuchAsPoissible(LootType loottype, int NumberOfEntriesToSubtract)
	{
		bool flag = false;
		foreach (LootEntry lootentry in lootentries)
		{
			if (lootentry.loottype == loottype)
			{
				int pieceCount = lootentry.GetPieceCount();
				if (NumberOfEntriesToSubtract > pieceCount)
				{
					NumberOfEntriesToSubtract = pieceCount;
				}
				lootentry.AddPieceCount(-NumberOfEntriesToSubtract);
				flag = true;
			}
		}
		if (flag)
		{
			return NumberOfEntriesToSubtract;
		}
		return 0;
	}

	public bool SubtractLootEntry(LootType loottype, int NumberOfEntriesToSubtract, bool CheckSubtractOnly = false)
	{
		bool result = false;
		foreach (LootEntry lootentry in lootentries)
		{
			if (lootentry.loottype != loottype)
			{
				continue;
			}
			if (CheckSubtractOnly)
			{
				if (lootentry.GetPieceCount() >= NumberOfEntriesToSubtract)
				{
					return true;
				}
				return false;
			}
			lootentry.AddPieceCount(-NumberOfEntriesToSubtract);
			if (lootentry.GetPieceCount() < 0)
			{
				lootentry.SetPieceCountToZero();
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	public void ForceSetItemCount(LootType loottype, int Value)
	{
		int num = 0;
		foreach (LootEntry lootentry in lootentries)
		{
			if (lootentry.loottype == loottype)
			{
				lootentry.HSP(Value);
			}
		}
	}

	public int GetItemCount(LootType loottype)
	{
		int result = 0;
		foreach (LootEntry lootentry in lootentries)
		{
			if (lootentry.loottype == loottype)
			{
				result = lootentry.GetPieceCount();
			}
		}
		return result;
	}

	public void MergeList(LootList listtomerge)
	{
		foreach (LootEntry lootentry in listtomerge.lootentries)
		{
			AddLootEntry(lootentry.loottype, lootentry.GetPieceCount());
		}
	}

	public bool SubtractAsMuchOfThisLootListAsPossible(LootList lootlisttosubtract)
	{
		foreach (LootEntry lootentry in lootlisttosubtract.lootentries)
		{
			int num = SubtractAsMuchAsPoissible(lootentry.loottype, lootentry.GetPieceCount());
			if (lootentry.GetPieceCount() != num)
			{
				lootentry.HSP(num);
			}
		}
		return true;
	}

	public bool SubtractThisLootList(LootList lootlisttosubtract)
	{
		bool flag = true;
		foreach (LootEntry lootentry in lootlisttosubtract.lootentries)
		{
			if (!SubtractLootEntry(lootentry.loottype, lootentry.GetPieceCount(), CheckSubtractOnly: true))
			{
				flag = false;
			}
		}
		if (flag)
		{
			foreach (LootEntry lootentry2 in lootlisttosubtract.lootentries)
			{
				if (!SubtractLootEntry(lootentry2.loottype, lootentry2.GetPieceCount()))
				{
					flag = false;
				}
			}
		}
		return flag;
	}

	internal static bool CanThisLootListBeAfforded(LootList Cost, LootList Inventory)
	{
		bool result = true;
		foreach (LootEntry lootentry in Cost.lootentries)
		{
			if (lootentry.GetPieceCount() > Inventory.GetItemCount(lootentry.loottype))
			{
				result = false;
			}
		}
		return result;
	}

	public void SaveThisLootList(Writer writer)
	{
		writer.WriteInt("b", lootentries.Count);
		foreach (LootEntry lootentry in lootentries)
		{
			lootentry.SaveThisLootEntry(writer);
		}
	}

	public void LoadThisLootList(Reader reader)
	{
		int _out = 0;
		lootentries = new List<LootEntry>();
		reader.ReadInt("b", ref _out);
		for (int i = 0; i < _out; i++)
		{
			LootEntry lootEntry = new LootEntry();
			lootEntry.LoadThisLootEntry(reader);
			lootentries.Add(lootEntry);
		}
	}
}

using SEngine;
using SEngine.Objects;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings;

internal class GCount
{
	private NumberObfiscatorV1[] GhostBases;

	public GCount()
	{
		GhostBases = new NumberObfiscatorV1[5];
		for (int i = 0; i < GhostBases.Length; i++)
		{
			GhostBases[i] = new NumberObfiscatorV1(Game1.Rnd);
		}
	}

	private int GetIDFromLootType(LootType loottype)
	{
		int result = (int)loottype;
		if (loottype == LootType.Gold)
		{
			result = 4;
		}
		return result;
	}

	public int GetCount(LootType loottypetoget, bool QuickGet)
	{
		int num = 0;
		int iDFromLootType = GetIDFromLootType(loottypetoget);
		if (QuickGet)
		{
			return GhostBases[iDFromLootType].GetUnvallidatedValue();
		}
		bool VallidationSucceeded = false;
		return GhostBases[iDFromLootType].GetvallidateValue(ref VallidationSucceeded);
	}

	public bool SetNewBaseValue(LootType loottypetoset, int NewValue)
	{
		int iDFromLootType = GetIDFromLootType(loottypetoset);
		return GhostBases[iDFromLootType].SetNewValue(NewValue);
	}

	public void SaveGCount(Writer writer)
	{
		writer.WriteInt("g", GhostBases.Length);
		for (int i = 0; i < GhostBases.Length; i++)
		{
			GhostBases[i].SaveObfiscator(writer);
		}
	}

	public void LoadGCount(Reader reader)
	{
		int _out = 0;
		reader.ReadInt("g", ref _out);
		for (int i = 0; i < GhostBases.Length; i++)
		{
			if (i < _out)
			{
				GhostBases[i] = new NumberObfiscatorV1(Game1.Rnd);
				GhostBases[i].LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
			}
		}
	}
}

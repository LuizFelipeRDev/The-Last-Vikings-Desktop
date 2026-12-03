using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.LootUsage;

internal class LootEntry
{
	public LootType loottype;

	private int NumberOfPieces;

	private bool UsingC;

	private NumberObfiscatorV1 obf;

	public LootEntry(LootType _loottype, int _NumberOfEntries, bool UseC)
	{
		UsingC = UseC;
		loottype = _loottype;
		NumberOfPieces = _NumberOfEntries;
		UsingC = UseC;
		if (UsingC)
		{
			obf = new NumberObfiscatorV1(Game1.Rnd);
			obf.AddOrRemoveValue(NumberOfPieces);
		}
	}

	public int GetPieceCount()
	{
		if (UsingC)
		{
			return obf.GetUnvallidatedValue();
		}
		return NumberOfPieces;
	}

	public void AddPieceCount(int NumberToAdd)
	{
		NumberOfPieces += NumberToAdd;
		if (UsingC && !obf.AddOrRemoveValue(NumberToAdd))
		{
			obf.ForceSetNewValue(Game1.Rnd, 0);
		}
	}

	public void HSP(int CNT)
	{
		NumberOfPieces = CNT;
		if (UsingC)
		{
			obf.ForceSetNewValue(Game1.Rnd, CNT);
		}
	}

	public void SetPieceCountToZero()
	{
		NumberOfPieces = 0;
		if (UsingC)
		{
			obf.ForceSetNewValue(Game1.Rnd, 0);
		}
	}

	public LootEntry()
	{
	}

	public void SaveThisLootEntry(Writer writer)
	{
		writer.WriteBool("b", UsingC);
		if (UsingC)
		{
			obf.SaveObfiscator(writer);
		}
		writer.WriteInt("b", (int)loottype);
		writer.WriteInt("b", NumberOfPieces);
	}

	public void LoadThisLootEntry(Reader reader)
	{
		reader.ReadBool("b", ref UsingC);
		if (UsingC)
		{
			obf = new NumberObfiscatorV1(Game1.Rnd);
			obf.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		}
		reader.ReadInt("b", ref NumberOfPieces);
		loottype = (LootType)NumberOfPieces;
		reader.ReadInt("b", ref NumberOfPieces);
	}
}

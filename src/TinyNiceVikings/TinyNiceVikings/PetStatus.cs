using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Pets.InGame.PetDataStuff;

namespace TinyNiceVikings;

internal class PetStatus
{
	public int TokensHeld;

	public NumberObfiscatorV1 tokens;

	private int EXPLevel;

	private bool IsUnlocked;

	internal static int MaxPetLevel = 30;

	public bool IsNew;

	public bool LeveledUp;

	public PetStatus()
	{
		LeveledUp = false;
		IsUnlocked = false;
		tokens = new NumberObfiscatorV1(Game1.Rnd);
		IsNew = false;
	}

	public void SetUnlocked(bool _IsUnlocked)
	{
		IsUnlocked = _IsUnlocked;
	}

	public bool GetUnlcoked()
	{
		return IsUnlocked;
	}

	public bool TryToUnlockNow()
	{
		bool result = false;
		if (!IsUnlocked)
		{
			bool VallidationSucceeded = false;
			int num = tokens.GetvallidateValue(ref VallidationSucceeded);
			if (VallidationSucceeded)
			{
				if (PetData.GetTokns(0) <= num)
				{
					tokens.ForceSetNewValue(Game1.Rnd, num - PetData.GetTokns(0));
					IsUnlocked = true;
					EXPLevel = 1;
					result = true;
					IsNew = true;
				}
			}
			else
			{
				tokens.ForceSetNewValue(Game1.Rnd, 0);
			}
		}
		return result;
	}

	private void TryToLevelUp()
	{
		if (IsAtMaxLevel())
		{
			return;
		}
		bool VallidationSucceeded = false;
		int num = tokens.GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			bool flag = false;
			while (!flag)
			{
				num = tokens.GetvallidateValue(ref VallidationSucceeded);
				if (!VallidationSucceeded)
				{
					tokens.ForceSetNewValue(Game1.Rnd, EXPLevel);
					num = 0;
				}
				else if (PetData.GetTokns(EXPLevel) <= num)
				{
					tokens.ForceSetNewValue(Game1.Rnd, num - PetData.GetTokns(EXPLevel));
					EXPLevel++;
					if (IsAtMaxLevel())
					{
						flag = true;
						IsNew = true;
					}
				}
				else
				{
					flag = true;
				}
			}
		}
		else
		{
			tokens.ForceSetNewValue(Game1.Rnd, 0);
		}
	}

	public bool IsAtMaxLevel()
	{
		return EXPLevel >= MaxPetLevel;
	}

	public void GiveToken(int Count)
	{
		if (tokens.AddOrRemoveValue(Count))
		{
			if (!IsUnlocked)
			{
				TryToUnlockNow();
			}
			if (IsUnlocked)
			{
				TryToLevelUp();
			}
		}
		else
		{
			tokens.ForceSetNewValue(Game1.Rnd, 0);
		}
	}

	public int GetTokens(bool QuickGet)
	{
		if (QuickGet)
		{
			return tokens.GetUnvallidatedValue();
		}
		bool VallidationSucceeded = false;
		tokens.GetvallidateValue(ref VallidationSucceeded);
		if (!VallidationSucceeded)
		{
			tokens.ForceSetNewValue(Game1.Rnd, 0);
		}
		return tokens.GetUnvallidatedValue();
	}

	public void AddLevel()
	{
		if (EXPLevel < MaxPetLevel)
		{
			EXPLevel++;
		}
	}

	public int GetEXPLevel()
	{
		return EXPLevel;
	}

	public void SetEXPLevel(int NewLevel)
	{
		EXPLevel = NewLevel;
	}

	public void LoadThisPet(Reader reader)
	{
		reader.ReadInt("p", ref TokensHeld);
		reader.ReadInt("p", ref EXPLevel);
		reader.ReadBool("p", ref IsUnlocked);
	}

	public void SaveThisPet(Writer writer)
	{
		writer.WriteInt("p", TokensHeld);
		writer.WriteInt("p", EXPLevel);
		writer.WriteBool("p", IsUnlocked);
	}

	public void SaveV47(Writer writer)
	{
		tokens.SaveObfiscator(writer);
		writer.WriteBool("p", IsNew);
		writer.WriteBool("p", LeveledUp);
	}

	public void LoadV47(Reader reader)
	{
		tokens.LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
		reader.ReadBool("p", ref IsNew);
		reader.ReadBool("p", ref LeveledUp);
	}
}

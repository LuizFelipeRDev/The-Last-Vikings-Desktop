using System;
using System.IO;

namespace SEngine.Objects;

public class NumberObfiscatorV1
{
	private int CoreVariable0;

	private int CoreVariable1;

	private int CoreVariable2;

	private int CoreVariable3;

	private int CoreVariable4;

	private int ValueCheckSum;

	private int Modulus;

	private int VariableChoice;

	public NumberObfiscatorV1(Random Rnd)
	{
		if (Rnd != null)
		{
			VariableChoice = Rnd.Next(0, 5);
		}
		ForceVallidate();
	}

	public NumberObfiscatorV1(int StartingValue)
	{
		VariableChoice = Game1.Rnd.Next(0, 5);
		ForceVallidate();
		ForceSetNewValue(StartingValue);
	}

	public NumberObfiscatorV1(Reader reader)
	{
		LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public NumberObfiscatorV1()
	{
		VariableChoice = Game1.Rnd.Next(0, 5);
		ForceVallidate();
	}

	public void ForceSetNewValue(Random Rnd, int Value)
	{
		SetValue(Value);
		ForceVallidate();
	}

	public void ForceSetNewValue(int Value)
	{
		SetValue(Value);
		ForceVallidate();
	}

	public void SaveObfiscator(BinaryWriter writer)
	{
		int value = GetValue();
		writer.Write(value);
		writer.Write(ValueCheckSum);
		writer.Write(Modulus);
	}

	public bool LoadObfiscatorValuesFromFile(BinaryReader reader)
	{
		VariableChoice = Game1.Rnd.Next(0, 5);
		int num = 0;
		num = reader.ReadInt32();
		ValueCheckSum = reader.ReadInt32();
		Modulus = reader.ReadInt32();
		return DoSubLoad(num);
	}

	public void SaveObfiscator(Writer writer)
	{
		int value = GetValue();
		writer.WriteInt("", value);
		writer.WriteInt("", ValueCheckSum);
		writer.WriteInt("", Modulus);
	}

	public void LoadObfiscatorValuesFromFile(Reader reader)
	{
		LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public bool LoadObfiscatorValuesFromFile(Random Rnd, Reader reader)
	{
		VariableChoice = Rnd.Next(0, 5);
		int _out = 0;
		reader.ReadInt("", ref _out);
		reader.ReadInt("", ref ValueCheckSum);
		reader.ReadInt("", ref Modulus);
		return DoSubLoad(_out);
	}

	public bool LoadObfiscatorValuesFromFile(Random Rnd, BinaryReader binaryreader)
	{
		VariableChoice = Rnd.Next(0, 5);
		int num = 0;
		num = binaryreader.ReadInt32();
		ValueCheckSum = binaryreader.ReadInt32();
		Modulus = binaryreader.ReadInt32();
		return DoSubLoad(num);
	}

	private bool DoSubLoad(int Value)
	{
		for (int i = 0; i < 5; i++)
		{
			if (i == VariableChoice)
			{
				switch (VariableChoice)
				{
				case 0:
					CoreVariable0 = Value;
					break;
				case 1:
					CoreVariable1 = Value;
					break;
				case 2:
					CoreVariable2 = Value;
					break;
				case 3:
					CoreVariable3 = Value;
					break;
				case 4:
					CoreVariable4 = Value;
					break;
				}
			}
			else
			{
				switch (i)
				{
				case 0:
					CoreVariable0 = Game1.Rnd.Next(0, 10000);
					break;
				case 1:
					CoreVariable1 = Game1.Rnd.Next(0, 10000);
					break;
				case 2:
					CoreVariable2 = Game1.Rnd.Next(0, 10000);
					break;
				case 3:
					CoreVariable3 = Game1.Rnd.Next(0, 10000);
					break;
				case 4:
					CoreVariable4 = Game1.Rnd.Next(0, 10000);
					break;
				}
			}
		}
		return CheckVallidationIsAcurate();
	}

	public bool AddOrRemoveValue(int ValueToAdd)
	{
		if (CheckVallidationIsAcurate())
		{
			SetValue(GetValue() + ValueToAdd);
			ForceVallidate();
			return true;
		}
		return false;
	}

	public bool SetNewValue(int NewValue)
	{
		if (CheckVallidationIsAcurate())
		{
			SetValue(NewValue);
			ForceVallidate();
			return true;
		}
		return false;
	}

	public bool SmartAddValue_MinimumThreshold(bool QukcAdd, int ValueToAddOrRemove, int Min, int ErrorValue = 0)
	{
		bool result = false;
		int num = SmartGetValue(QukcAdd, ErrorValue);
		if (num + ValueToAddOrRemove >= Min)
		{
			ForceSetNewValue(Game1.Rnd, num + ValueToAddOrRemove);
		}
		else
		{
			ForceSetNewValue(Game1.Rnd, Min);
		}
		if (num + ValueToAddOrRemove == Min)
		{
			result = true;
		}
		return result;
	}

	public int SmartGetValue(bool QuickGet, int ErrorValue = 0)
	{
		if (QuickGet)
		{
			return GetUnvallidatedValue();
		}
		bool VallidationSucceeded = false;
		int result = GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			return result;
		}
		ForceSetNewValue(Game1.Rnd, ErrorValue);
		return ErrorValue;
	}

	public int GetUnvallidatedValue()
	{
		return GetValue();
	}

	public int GetvallidateValue(ref bool VallidationSucceeded)
	{
		if (CheckVallidationIsAcurate())
		{
			VallidationSucceeded = true;
			return GetValue();
		}
		VallidationSucceeded = false;
		return 0;
	}

	private void ForceVallidate()
	{
		int value = GetValue();
		ValueCheckSum = ((value + 1) * 3 - 1) * 2;
		Modulus = value % 3;
	}

	private int GetCheckSumToValue(ref int ExpectedModulus)
	{
		int num = (ValueCheckSum / 2 + 1) / 3 - 1;
		ExpectedModulus = num % 3;
		return num;
	}

	public bool CheckVallidationIsAcurate()
	{
		int value = GetValue();
		int ExpectedModulus = 0;
		int checkSumToValue = GetCheckSumToValue(ref ExpectedModulus);
		if (checkSumToValue == value && ExpectedModulus == Modulus)
		{
			return true;
		}
		return false;
	}

	public void ResetValueToLowestFromCheckSum()
	{
		int value = GetValue();
		int ExpectedModulus = 0;
		int checkSumToValue = GetCheckSumToValue(ref ExpectedModulus);
		int value2 = Math.Min(value, checkSumToValue);
		Modulus = ExpectedModulus;
		SetValue(value2);
		ForceVallidate();
	}

	private void SetValue(int NewValue)
	{
		switch (VariableChoice)
		{
		case 0:
			CoreVariable0 = NewValue;
			break;
		case 1:
			CoreVariable1 = NewValue;
			break;
		case 2:
			CoreVariable2 = NewValue;
			break;
		case 3:
			CoreVariable3 = NewValue;
			break;
		default:
			CoreVariable4 = NewValue;
			break;
		}
	}

	private int GetValue()
	{
		int result = 0;
		switch (VariableChoice)
		{
		case 0:
			result = CoreVariable0;
			break;
		case 1:
			result = CoreVariable1;
			break;
		case 2:
			result = CoreVariable2;
			break;
		case 3:
			result = CoreVariable3;
			break;
		case 4:
			result = CoreVariable4;
			break;
		}
		return result;
	}
}

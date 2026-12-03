using System;
using System.IO;

namespace SEngine.Objects;

public class Longfiscator_V1
{
	private long CoreVariable0;

	private long CoreVariable1;

	private long CoreVariable2;

	private long CoreVariable3;

	private long CoreVariable4;

	private long ValueCheckSum;

	private long Modulus;

	private int VariableChoice;

	public Longfiscator_V1(Random Rnd)
	{
		if (Rnd != null)
		{
			VariableChoice = Rnd.Next(0, 5);
		}
		ForceVallidate();
	}

	public Longfiscator_V1(int StartingValue)
	{
		VariableChoice = Game1.Rnd.Next(0, 5);
		ForceVallidate();
		ForceSetNewValue(StartingValue);
	}

	public Longfiscator_V1(Reader reader)
	{
		LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public Longfiscator_V1()
	{
		VariableChoice = Game1.Rnd.Next(0, 5);
		ForceVallidate();
	}

	public void ForceSetNewValue(Random Rnd, long Value)
	{
		SetValue(Value);
		ForceVallidate();
	}

	public void ForceSetNewValue(long Value)
	{
		SetValue(Value);
		ForceVallidate();
	}

	public void SaveObfiscator(BinaryWriter writer)
	{
		long value = GetValue();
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
		long value = GetValue();
		writer.WriteLong("", value);
		writer.WriteLong("", ValueCheckSum);
		writer.WriteLong("", Modulus);
	}

	public void LoadObfiscatorValuesFromFile(Reader reader)
	{
		LoadObfiscatorValuesFromFile(Game1.Rnd, reader);
	}

	public bool LoadObfiscatorValuesFromFile(Random Rnd, Reader reader)
	{
		VariableChoice = Rnd.Next(0, 5);
		long _out = 0L;
		reader.ReadLong("", ref _out);
		reader.ReadLong("", ref ValueCheckSum);
		reader.ReadLong("", ref Modulus);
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

	private bool DoSubLoad(long Value)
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

	public bool AddOrRemoveValue(long ValueToAdd)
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

	public bool SmartAddValue_MinimumThreshold(bool QukcAdd, long ValueToAddOrRemove, long Min, long ErrorValue = 0L)
	{
		bool result = false;
		long num = SmartGetValue(QukcAdd, ErrorValue);
		if (num + ValueToAddOrRemove >= Min)
		{
			ForceSetNewValue(Game1.Rnd, num + ValueToAddOrRemove);
		}
		if (num + ValueToAddOrRemove == Min)
		{
			result = true;
		}
		return result;
	}

	public long SmartGetValue(bool QuickGet, long ErrorValue = 0L)
	{
		if (QuickGet)
		{
			return GetUnvallidatedValue();
		}
		bool VallidationSucceeded = false;
		long result = GetvallidateValue(ref VallidationSucceeded);
		if (VallidationSucceeded)
		{
			return result;
		}
		ForceSetNewValue(Game1.Rnd, ErrorValue);
		return ErrorValue;
	}

	public long GetUnvallidatedValue()
	{
		return GetValue();
	}

	public long GetvallidateValue(ref bool VallidationSucceeded)
	{
		if (CheckVallidationIsAcurate())
		{
			VallidationSucceeded = true;
			return GetValue();
		}
		VallidationSucceeded = false;
		return 0L;
	}

	private void ForceVallidate()
	{
		long value = GetValue();
		ValueCheckSum = ((value + 1) * 3 - 1) * 2;
		Modulus = value % 3;
	}

	private long GetCheckSumToValue(ref long ExpectedModulus)
	{
		long num = (ValueCheckSum / 2 + 1) / 3 - 1;
		ExpectedModulus = num % 3;
		return num;
	}

	public bool CheckVallidationIsAcurate()
	{
		long value = GetValue();
		long ExpectedModulus = 0L;
		long checkSumToValue = GetCheckSumToValue(ref ExpectedModulus);
		if (checkSumToValue == value && ExpectedModulus == Modulus)
		{
			return true;
		}
		return false;
	}

	public void ResetValueToLowestFromCheckSum()
	{
		long value = GetValue();
		long ExpectedModulus = 0L;
		long checkSumToValue = GetCheckSumToValue(ref ExpectedModulus);
		long value2 = Math.Min(value, checkSumToValue);
		Modulus = ExpectedModulus;
		SetValue(value2);
		ForceVallidate();
	}

	private void SetValue(long NewValue)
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

	private long GetValue()
	{
		long result = 0L;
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

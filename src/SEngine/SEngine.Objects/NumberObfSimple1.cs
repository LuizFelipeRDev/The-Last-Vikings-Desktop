namespace SEngine.Objects;

public class NumberObfSimple1
{
	private int Value;

	private int Multiplier;

	private int SecondV;

	public NumberObfSimple1(int _Value, int _Multiplier = 2)
	{
		Value = _Value;
		Multiplier = _Multiplier;
		SecondV = Value * Multiplier;
	}

	public void ForceSetNewValue(int _Value)
	{
		Value = _Value;
		SecondV = Value * Multiplier;
	}

	public bool AddOrRemoveValue(int AddThis, int ReplaceValueIfFailValidation = 0)
	{
		bool Failed;
		int value = GetValue(out Failed, QuickGet: false, ReplaceValueIfFailValidation);
		if (!Failed)
		{
			Value += AddThis;
			SecondV = Value * Multiplier;
			return true;
		}
		return false;
	}

	public int QuickGetValue()
	{
		bool Failed;
		return GetValue(out Failed);
	}

	public int GetValue(out bool Failed, bool QuickGet = true, int ReplaceValue = 0)
	{
		Failed = false;
		if (QuickGet)
		{
			return Value;
		}
		if (Multiplier * Value == SecondV)
		{
			return Value;
		}
		Failed = true;
		Value = ReplaceValue;
		SecondV = Value * Multiplier;
		return Value;
	}
}

using System;

namespace SEngine.Objects;

public class FixedPointNumberToOneDecimalPlace
{
	private long FixedPointValue;

	private static int Precision = 2;

	private static int MultiplierForPrecision = 10;

	public FixedPointNumberToOneDecimalPlace(int PrimeValue, int SecondaryNumber)
	{
		FixedPointValue = PrimeValue * MultiplierForPrecision;
		SnapSecondaryForNewDecimal(SecondaryNumber);
	}

	public FixedPointNumberToOneDecimalPlace(long FullValueIncludingMultiPlier_OnlyUseThisConstrustorIfYouKnowWhatYouAReDoing)
	{
		FixedPointValue = FullValueIncludingMultiPlier_OnlyUseThisConstrustorIfYouKnowWhatYouAReDoing;
	}

	private void SnapSecondaryForNewDecimal(int SecondaryValue)
	{
		if (SecondaryValue > 9)
		{
			string text = Convert.ToString(SecondaryValue);
			int num = text[0];
			int num2 = text[1];
			if (num2 > 4)
			{
				if (num < 9)
				{
					num++;
					FixedPointValue += num;
				}
				else
				{
					FixedPointValue += MultiplierForPrecision;
				}
			}
			else
			{
				FixedPointValue += num;
			}
		}
		else
		{
			FixedPointValue += SecondaryValue;
		}
	}

	public int Divide(int ValueToDivideBy)
	{
		FixedPointNumberToOneDecimalPlace valueToDivideBy = new FixedPointNumberToOneDecimalPlace(ValueToDivideBy, 0);
		return Divide(valueToDivideBy);
	}

	public int Divide(FixedPointNumberToOneDecimalPlace ValueToDivideBy)
	{
		return (int)(FixedPointValue / ValueToDivideBy.FixedPointValue);
	}

	public FixedPointNumberToOneDecimalPlace DivideReturnFixedPoint(int ValueToDivideBy)
	{
		FixedPointNumberToOneDecimalPlace valueToDivideBy = new FixedPointNumberToOneDecimalPlace(ValueToDivideBy, 0);
		return DivideReturnFixedPoint(valueToDivideBy);
	}

	public FixedPointNumberToOneDecimalPlace DivideReturnFixedPoint(FixedPointNumberToOneDecimalPlace ValueToDivideBy)
	{
		ValueToDivideBy.FixedPointValue = FixedPointValue / ValueToDivideBy.FixedPointValue;
		return ValueToDivideBy;
	}

	public int Multiply(int ValueToMultiplyBy)
	{
		FixedPointNumberToOneDecimalPlace valueToMultiplyBy = new FixedPointNumberToOneDecimalPlace(ValueToMultiplyBy, 0);
		return Multiply(valueToMultiplyBy);
	}

	public int Multiply(FixedPointNumberToOneDecimalPlace ValueToMultiplyBy)
	{
		ValueToMultiplyBy.FixedPointValue *= FixedPointValue;
		return (int)(ValueToMultiplyBy.FixedPointValue / 10);
	}

	public FixedPointNumberToOneDecimalPlace MultiplyReturnFixedPoint(int ValueToMultiplyBy)
	{
		FixedPointNumberToOneDecimalPlace valueToMultiplyBy = new FixedPointNumberToOneDecimalPlace(ValueToMultiplyBy, 0);
		return MultiplyReturnFixedPoint(valueToMultiplyBy);
	}

	public FixedPointNumberToOneDecimalPlace MultiplyReturnFixedPoint(FixedPointNumberToOneDecimalPlace ValueToMultiplyBy)
	{
		ValueToMultiplyBy.FixedPointValue *= FixedPointValue;
		return ValueToMultiplyBy;
	}

	public float GetFixedPointAsAFloat()
	{
		return (float)FixedPointValue / (float)MultiplierForPrecision;
	}
}

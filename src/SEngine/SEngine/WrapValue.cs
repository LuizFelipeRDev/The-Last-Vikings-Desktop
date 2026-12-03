namespace SEngine;

internal class WrapValue
{
	internal static void Wrap(ref int Value, int Min, int Max)
	{
		if (Value > Max)
		{
			Value = Min;
		}
		else if (Value < Min)
		{
			Value = Max;
		}
	}
}

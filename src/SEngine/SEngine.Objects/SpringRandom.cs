using System;

namespace SEngine.Objects;

public class SpringRandom : Random
{
	private int Seed;

	public SpringRandom()
	{
	}

	public SpringRandom(int _Seed)
		: base(_Seed)
	{
		Seed = _Seed;
	}

	public override int Next(int Min, int Max)
	{
		if (Min > Max)
		{
			throw new Exception("Dang");
		}
		if (Min == Max)
		{
			return Min;
		}
		Seed ^= Seed >> 13;
		Seed ^= Seed << 18;
		int num = Seed & 0x7FFFFFFF;
		num -= Min;
		num %= Max - Min;
		return base.Next(Min, Max);
	}
}

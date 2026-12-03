using SEngine;

namespace TinyNiceVikings;

internal class DoubleBool
{
	private bool BoolA;

	private bool BoolB;

	private int Percent;

	public DoubleBool(int _Percent)
	{
		Percent = _Percent;
		BoolA = GetValeue();
		BoolB = GetValeue();
	}

	private bool GetValeue()
	{
		return Game1.Rnd.Next(0, 100) <= Percent;
	}

	public bool getThisDropResult(bool Consume = true)
	{
		bool boolA = BoolA;
		if (Consume)
		{
			BoolA = BoolB;
			BoolB = GetValeue();
		}
		return boolA;
	}

	public void SaveDoubleBool(Writer writer)
	{
		writer.WriteBool("cc", BoolA);
		writer.WriteBool("cc", BoolB);
	}

	public void LoadDoubleBool(Reader reader)
	{
		reader.ReadBool("cc", ref BoolA);
		reader.ReadBool("cc", ref BoolB);
	}
}

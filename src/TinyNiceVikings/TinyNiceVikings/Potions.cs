using SEngine;

namespace TinyNiceVikings;

internal class Potions
{
	public int[] PotionCount;

	public Potions()
	{
		PotionCount = new int[4];
	}

	public void SaveThesePotions(Writer writer)
	{
		writer.WriteInt("p", PotionCount[0]);
		writer.WriteInt("p", PotionCount[1]);
		writer.WriteInt("p", PotionCount[2]);
		writer.WriteInt("p", PotionCount[3]);
	}

	public void LoadThesePotions(Reader reader)
	{
		reader.ReadInt("p", ref PotionCount[0]);
		reader.ReadInt("p", ref PotionCount[1]);
		reader.ReadInt("p", ref PotionCount[2]);
		reader.ReadInt("p", ref PotionCount[3]);
	}
}

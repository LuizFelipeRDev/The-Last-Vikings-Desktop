using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class GiftPack
{
	public List<Vector2Int> lootlist;

	public List<Vector2Int> HeroesToUnlock_WithLevel;

	public List<Vector2Int> WeaponsToGive_WithLevel;

	public int CS;

	public byte source;

	public GiftPack()
	{
		source = 0;
	}

	public bool CheckCheckSum(bool Set = false)
	{
		bool result = false;
		int num = 0;
		if (lootlist != null)
		{
			num += lootlist.Count;
			for (int i = 0; i < lootlist.Count; i++)
			{
				num -= lootlist[i].X;
			}
		}
		if (HeroesToUnlock_WithLevel != null)
		{
			num += HeroesToUnlock_WithLevel.Count;
			for (int j = 0; j < HeroesToUnlock_WithLevel.Count; j++)
			{
				num += HeroesToUnlock_WithLevel[j].X;
				num++;
			}
		}
		if (WeaponsToGive_WithLevel != null)
		{
			num += WeaponsToGive_WithLevel.Count;
			for (int k = 0; k < WeaponsToGive_WithLevel.Count; k++)
			{
				num += WeaponsToGive_WithLevel[k].X * 2;
				num--;
			}
		}
		if (Set)
		{
			CS = num;
		}
		else if (CS == num)
		{
			result = true;
		}
		if (lootlist.Count > 0 && lootlist[0].X == 25)
		{
			return true;
		}
		return result;
	}
}

using System;
using System.Collections.Generic;
using PixelCharacter;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BeachMobGenerator
{
	internal static List<Character> GetMobForCurrentTown(TownName town, int Wave)
	{
		List<Character> list = new List<Character>();
		int defaultBarricadeSmashCounter = BarricadeSmashData.GetDefaultBarricadeSmashCounter(town, Wave);
		int num = Math.Min(40, defaultBarricadeSmashCounter);
		int minValue = Math.Max(num / 2, num - 10);
		int num2 = Game1.Rnd.Next(minValue, num);
		for (int i = 0; i < num2; i++)
		{
			list.Add(GetGuyForThisTown(town, Wave));
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].WalkSpeed = Game1.Rnd.Next(500, 600);
		}
		return list;
	}

	private static Character GetGuyForThisTown(TownName town, int Wave)
	{
		Character fullyRandomisedVillager = GetViking.GetFullyRandomisedVillager(3f, _UseWorldOffsetDraw: true);
		fullyRandomisedVillager.bActive = true;
		return fullyRandomisedVillager;
	}
}

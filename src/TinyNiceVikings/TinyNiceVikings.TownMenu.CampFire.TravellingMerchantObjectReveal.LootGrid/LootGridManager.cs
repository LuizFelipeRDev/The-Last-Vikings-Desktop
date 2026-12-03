using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Pets.InGame;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.LootGrid;

internal class LootGridManager
{
	private List<LootGridDisplayEntry> lootentries;

	public LootGridManager(LootList lootlist, int cr, List<Vector2Int> HeroesAndLevels, List<Vector2Int> WeaponsAndLevels, Player player, HSData hsdata, bool IsFromHyperPremiumIAP, int CS)
	{
		lootentries = new List<LootGridDisplayEntry>();
		if (cr != 0)
		{
			LootGridDisplayEntry item = new LootGridDisplayEntry(GashaponCategories.PC, new GachaGen
			{
				MoneyCount = Math.Abs(cr)
			}, IsWeapon: false, IsHero: false, null, player, hsdata, IsFromHyperPremiumIAP);
			lootentries.Add(item);
		}
		if (WeaponsAndLevels != null)
		{
			for (int i = 0; i < WeaponsAndLevels.Count; i++)
			{
				LootGridDisplayEntry item2 = new LootGridDisplayEntry(GashaponCategories.LootDrop, null, IsWeapon: true, IsHero: false, WeaponsAndLevels[i], player, hsdata, IsFromHyperPremiumIAP);
				lootentries.Add(item2);
			}
		}
		if (HeroesAndLevels != null)
		{
			for (int j = 0; j < HeroesAndLevels.Count; j++)
			{
				LootGridDisplayEntry item3 = new LootGridDisplayEntry(GashaponCategories.Count, null, IsWeapon: false, IsHero: true, HeroesAndLevels[j], player, hsdata, IsFromHyperPremiumIAP);
				lootentries.Add(item3);
			}
		}
		if (lootlist != null)
		{
			for (int k = 0; k < lootlist.lootentries.Count; k++)
			{
				if (lootlist.lootentries[k].loottype > (LootType)(-1))
				{
					GachaGen lootTypeToGachagen = LootTypeToGachaGen.GetLootTypeToGachagen(lootlist.lootentries[k].loottype, lootlist.lootentries[k].GetPieceCount());
					if (lootlist.lootentries[k].loottype == LootType.Gold)
					{
						LootGridDisplayEntry item4 = new LootGridDisplayEntry(GashaponCategories.Gold, lootTypeToGachagen, IsWeapon: false, IsHero: false, null, player, hsdata, IsFromHyperPremiumIAP);
						lootentries.Add(item4);
					}
					else if (lootlist.lootentries[k].loottype == LootType.Pet)
					{
						lootTypeToGachagen.pettypefound = (PETTYPE)CS;
						LootGridDisplayEntry lootGridDisplayEntry = new LootGridDisplayEntry(GashaponCategories.LandBattle_HeroeAndPets, lootTypeToGachagen, IsWeapon: false, IsHero: false, null, player, hsdata, IsFromHyperPremiumIAP);
						lootGridDisplayEntry.ForceToPet((PETTYPE)CS, lootlist.lootentries[k].GetPieceCount());
						lootentries.Add(lootGridDisplayEntry);
					}
					else
					{
						LootGridDisplayEntry item5 = new LootGridDisplayEntry(GashaponCategories.LootDrop, lootTypeToGachagen, IsWeapon: false, IsHero: false, null, player, hsdata, IsFromHyperPremiumIAP);
						lootentries.Add(item5);
					}
				}
			}
		}
		int num = lootentries.Count - 1;
		int num2 = 80;
		int num3 = 512 - num * num2;
		for (int l = 0; l < lootentries.Count; l++)
		{
			lootentries[l].Location.X = num3 + l * num2 * 2;
			lootentries[l].Location.Y = 300f;
		}
	}

	public void UpdateLootGridManager(float DeltaTime)
	{
		for (int i = 0; i < lootentries.Count; i++)
		{
			lootentries[i].UpdateLootGridDisplayEntry(DeltaTime);
		}
	}

	public void DRawLootGridManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < lootentries.Count; i++)
		{
			lootentries[i].DrawLootGridDisplayEntry(pointspritebatch, Offset);
		}
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon.HeroGacha;
using TinyNiceVikings.Gashapon.PetG;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class RarefindsGrid
{
	private List<RareFind> rarefinds;

	public RarefindsGrid(int TownID, int Wave, Player player, bool IsLandBattle, ref HSData hsdata)
	{
		List<HEROTYPE> list = new List<HEROTYPE>();
		List<int> list2 = new List<int>();
		List<PetGachaData> list3 = new List<PetGachaData>();
		rarefinds = new List<RareFind>();
		if (!IsLandBattle)
		{
			list2 = WeaponData.GetAllWeaponsForSeaBattleThisTown(TownID, Wave);
		}
		else
		{
			list = heroGachaCalculator.GetAllheroesFromThisTown((TownName)TownID, Wave);
			PetCoinGacha petCoinGacha = new PetCoinGacha();
			list3 = petCoinGacha.Getallpetsthatcanbefoundhere(TownID, Wave, TrimList: true, player);
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			rarefinds.Add(new RareFind(list[i], player, ref hsdata));
		}
		for (int j = 0; j < list2.Count; j++)
		{
			rarefinds.Add(new RareFind((Weapon)list2[j], player));
		}
		for (int k = 0; k < list3.Count; k++)
		{
			rarefinds.Add(new RareFind(list3[k], player));
		}
		if (rarefinds.Count > 10)
		{
			int num2 = rarefinds.Count;
			for (int num3 = rarefinds.Count - 1; num3 > -1; num3--)
			{
				if (num2 > 10 && rarefinds[num3].ACtive && !rarefinds[num3].IsLocked)
				{
					rarefinds[num3].ACtive = false;
					num2--;
				}
			}
			if (num2 > 10)
			{
				for (int num4 = rarefinds.Count - 1; num4 > -1; num4--)
				{
					if (num2 > 10 && rarefinds[num4].ACtive)
					{
						rarefinds[num4].ACtive = false;
						num2--;
					}
				}
			}
		}
		num = 0;
		for (int l = 0; l < rarefinds.Count; l++)
		{
			if (rarefinds[l].ACtive)
			{
				rarefinds[l].SetLocation(num);
				num++;
			}
		}
	}

	public void UpdateRarefindsGrid(float DeltaTime)
	{
	}

	public void DrawRarefindsGrid(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < rarefinds.Count; i++)
		{
			rarefinds[i].DrawRareFind(pointspritebatch, Offset);
		}
	}
}

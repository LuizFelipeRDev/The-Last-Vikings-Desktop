using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.Icon;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha;

internal class HeroOrWeaponGrid
{
	private List<HeroWeaponIcon> icons;

	private List<NumberPopUp> numberpops;

	internal static int LevelOfLastThingSelected;

	private bool UsingNumberPops;

	private bool[] AlreadyHeld;

	private GameObject Tick;

	public HeroOrWeaponGrid(bool IsForSixDice, TravellingSalesmanScheduler travellingSalesmanScheduler, Player player)
	{
		icons = new List<HeroWeaponIcon>();
		int count = travellingSalesmanScheduler.mbox.mbps.Count;
		int num = 1;
		if (count > 8)
		{
			num = 2;
		}
		if (count > 16)
		{
			num = 3;
		}
		int num2 = count / num;
		int num3 = 0;
		int num4 = 0;
		float num5 = 100f;
		if (IsForSixDice)
		{
			num5 = 120f;
		}
		float num6 = 300f;
		float num7 = 150f;
		float num8 = (float)num - 1f;
		num8 *= 0.5f;
		num6 -= num8 * num7;
		numberpops = new List<NumberPopUp>();
		Tick = new GameObject();
		Tick.scale = 2f;
		Tick.DrawRect = staticContainer.GreenTickRectangle;
		Tick.DrawOrigin = new Vector2(-13f, 20f);
		AlreadyHeld = new bool[count];
		for (int i = 0; i < count; i++)
		{
			HeroWeaponIcon heroWeaponIcon = new HeroWeaponIcon(_IsHero: true, (HEROTYPE)travellingSalesmanScheduler.mbox.mbps[i].Index, travellingSalesmanScheduler.mbox.mbps[i].Level, travellingSalesmanScheduler.mbox.mbps[i].Ex);
			AlreadyHeld[i] = false;
			if (travellingSalesmanScheduler.mbox.mbps[i].Index < player.herostatusinfo.herostatuses.Length && player.herostatusinfo.herostatuses[travellingSalesmanScheduler.mbox.mbps[i].Index].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
			{
				AlreadyHeld[i] = true;
			}
			float num9 = (float)(num2 - 1) - ((float)(num2 - 1) * 0.5f + (float)num4);
			heroWeaponIcon.vLocation.X = 512f - num9 * num5;
			heroWeaponIcon.vLocation.Y = num6 + num7 * (float)num3;
			icons.Add(heroWeaponIcon);
			num4++;
			if (num4 >= num2)
			{
				num4 = 0;
				num3++;
			}
			if (IsForSixDice)
			{
				UsingNumberPops = true;
				NumberPopUp item = new NumberPopUp(i + 1);
				numberpops.Add(item);
			}
		}
	}

	public void GachaCompleteResetAlpha()
	{
		for (int i = 0; i < numberpops.Count; i++)
		{
			numberpops[i].GachaCompleteResetAlpha();
			icons[i].GachaCompleteResetAlpha();
		}
	}

	public void SetValue(int Value, bool RollStopped)
	{
		if (Value < icons.Count)
		{
			numberpops[Value].SetActive(RollStopped);
			icons[Value].SetActive(RollStopped);
			if (RollStopped)
			{
				AlreadyHeld[Value] = true;
			}
		}
	}

	public void UpdateDuringDiceRoll(float DeltaTime)
	{
		for (int i = 0; i < numberpops.Count; i++)
		{
			numberpops[i].UpdateNumberPopUp(DeltaTime);
			icons[i].UpdateDuringRoll(DeltaTime);
		}
	}

	public void UpdateHeroOrWeaponGrid(float DeltaTime, ref HEROTYPE ht, Player player, Vector2 Offset)
	{
		for (int i = 0; i < icons.Count; i++)
		{
			if (UsingNumberPops)
			{
				numberpops[i].UpdateNumberPopUp(DeltaTime);
			}
			if (icons[i].UpdateHeroWeaponIcon(DeltaTime, player, Offset) && icons[i].IsHero)
			{
				ht = icons[i].herotype;
				LevelOfLastThingSelected = icons[i].Rank;
			}
		}
	}

	public void DrawHeroOrWeaponGrid(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < icons.Count; i++)
		{
			if (UsingNumberPops)
			{
				numberpops[i].DrawNumberPopUp(icons[i].vLocation + Offset, pointspritebatch);
			}
			icons[i].DrawHeroWeaponIcon(pointspritebatch, Offset);
			if (AlreadyHeld[i])
			{
				Tick.Draw(pointspritebatch, AssetContainer.UISheet, icons[i].vLocation + Offset);
			}
		}
	}
}

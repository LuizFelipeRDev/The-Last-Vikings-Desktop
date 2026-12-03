using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class BarryItemSet
{
	private List<ThingForFinding> things;

	private Vector2 Location;

	private string Text;

	private GameObject text;

	public float Height;

	public float TextHeight;

	private Vector2 TextLoc;

	private static int TotalPerRow = 8;

	public BarryItemSet(int TotalThings, string NameOfSet)
	{
		Text = NameOfSet;
		things = new List<ThingForFinding>();
		Location.X = 512f;
		Location.Y = 102f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextHeight = 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		text = new GameObject();
		text.SetAllColours(ColourData.DarkerGoldTextColour);
		float num = 102f;
		TextLoc.X = num * -4f;
		TextLoc.Y = num * -0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextLoc.Y -= TextHeight * 0.5f;
	}

	public void AddWeaponToList(WeaponGachaPair weapongachapair, Player player, int Index)
	{
		things.Add(new ThingForFinding(weapongachapair, player));
		float num = 102f;
		things[things.Count - 1].Location.X = (float)(Index % TotalPerRow) * num;
		things[things.Count - 1].Location.X -= num * (float)(TotalPerRow - 1) * 0.5f;
		things[things.Count - 1].Location.Y = (float)(Index / TotalPerRow) * num * Sengine.ScreenRatioUpwardsMultiplier.Y;
		Height = things[things.Count - 1].Location.Y + TextHeight + num * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void AddHeroList(HEROTYPE hero, Player player, int Index)
	{
		things.Add(new ThingForFinding(hero, player));
		float num = 102f;
		things[things.Count - 1].Location.X = (float)(Index % TotalPerRow) * num;
		things[things.Count - 1].Location.X -= num * (float)(TotalPerRow - 1) * 0.5f;
		things[things.Count - 1].Location.Y = (float)(Index / TotalPerRow) * num * Sengine.ScreenRatioUpwardsMultiplier.Y;
		Height = things[things.Count - 1].Location.Y + TextHeight + num * 0.5f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateBarryItemSet()
	{
	}

	public void DrawBarryItemSet(Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(Text, 3f, Location + Offset + TextLoc, text.GetColour(), 1f, AssetContainer.RevisedPixelFont, AssetContainer.pointspritebatch, ConvertToUppr: true);
		for (int i = 0; i < things.Count; i++)
		{
			things[i].DrawThingForFinding(Location + Offset);
		}
	}
}

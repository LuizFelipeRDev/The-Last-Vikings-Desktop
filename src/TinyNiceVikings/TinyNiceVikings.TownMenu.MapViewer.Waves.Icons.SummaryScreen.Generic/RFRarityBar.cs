using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.Gashapon.PetG;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class RFRarityBar : GameObject
{
	private List<RFPip> pips;

	private string TextToWrite;

	private RarityDropType raritydrop;

	public RFRarityBar(HEROTYPE hero, ref HSData hsdata)
	{
		if (hsdata == null)
		{
			hsdata = new HSData();
		}
		raritydrop = hsdata.GetHeroRarity(hero);
		MakeNew();
	}

	public RFRarityBar(PetGachaData petdata)
	{
		raritydrop = PetCoinGacha.GetPetRarity(petdata.pettype);
		MakeNew();
	}

	public RFRarityBar(Weapon weapon)
	{
		raritydrop = WeaponData.GetWeaponRarity(weapon);
		MakeNew();
	}

	private void MakeNew()
	{
		TextToWrite = GachaPair.GetRarityDropTypeToString(raritydrop);
		scale = AssetContainer.TextScaleTwo;
		SetAllColours(ColourData.GetRarityColour(raritydrop));
		vLocation.Y = 35f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void DrawRFRarityBar(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(TextToWrite, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

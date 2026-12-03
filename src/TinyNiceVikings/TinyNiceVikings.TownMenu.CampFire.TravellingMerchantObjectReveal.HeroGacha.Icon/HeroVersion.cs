using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.Icon;

internal class HeroVersion
{
	private HeroPortrait heroportrait;

	public HeroIconFrame iconframe;

	private HeroIconStarContainer herostarcontainer;

	public HEROTYPE herotype;

	public HeroVersion(HEROTYPE herotype, int Rank, bool Ex)
	{
		iconframe = new HeroIconFrame();
		herostarcontainer = new HeroIconStarContainer(Rank);
		heroportrait = new HeroPortrait(herotype);
		heroportrait.scale = Math.Min(60f / (float)heroportrait.DrawRect.Width, 60f / (float)heroportrait.DrawRect.Height);
		heroportrait.scale = Math.Min(heroportrait.scale, 3f);
	}

	public void UpdateHeroVersion()
	{
	}

	public void DrawHeroVersion(Vector2 Location, SpriteBatch pointspritebatch)
	{
		iconframe.DrawHeroIconFrame(pointspritebatch, Location);
	}

	public void PostDrawHeroVersion(Vector2 Location, SpriteBatch pointspritebatch)
	{
		herostarcontainer.DrawHeroStars(pointspritebatch, Location);
		heroportrait.DrawHeroPortrait(pointspritebatch, Location);
	}
}

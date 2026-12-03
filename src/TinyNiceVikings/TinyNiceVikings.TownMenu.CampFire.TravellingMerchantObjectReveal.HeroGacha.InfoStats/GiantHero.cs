using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class GiantHero
{
	private HeroPortrait heroportrait;

	public GiantHero(HEROTYPE herotype)
	{
		heroportrait = new HeroPortrait(herotype);
		float num = 200f;
		heroportrait.scale = Math.Min(num / (float)heroportrait.DrawRect.Width, num / (float)heroportrait.DrawRect.Height);
		heroportrait.scale = Math.Min(heroportrait.scale, 20f);
		heroportrait.vLocation = new Vector2(200f, 400f);
	}

	public void UpdateGiantHero()
	{
	}

	public void DrawGiantHero(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		heroportrait.DrawHeroPortrait(pointspritebatch, Offset);
	}
}

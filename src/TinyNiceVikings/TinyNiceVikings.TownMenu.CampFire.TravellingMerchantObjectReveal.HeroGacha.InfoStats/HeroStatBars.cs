using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class HeroStatBars
{
	private HeroStatBarsMain herostatbars;

	private HeroIconStarContainer herostarcontainer;

	private GameObject BG;

	public HeroStatBars(HEROTYPE herotype, int AscensionLevel, int EvolutionLevel)
	{
		herostatbars = new HeroStatBarsMain();
		herostatbars.SetNewValues(herotype, AscensionLevel, EvolutionLevel);
		herostarcontainer = new HeroIconStarContainer(AscensionLevel);
		BG = new GameObject();
		BG.scale = 3f;
		BG.DrawRect = new Rectangle(261, 389, 84, 48);
		BG.SetDrawOriginToCentre();
	}

	public void DrawHeroStatBars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset += new Vector2(700f, 200f);
		BG.DrawOrigin = new Vector2(50f, 19f);
		BG.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		herostatbars.DrawHeroStatBarsMain(pointspritebatch, Offset);
		Offset.Y += 30f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		Offset.X -= 15f;
		herostarcontainer.DrawHeroStars(pointspritebatch, Offset);
	}
}

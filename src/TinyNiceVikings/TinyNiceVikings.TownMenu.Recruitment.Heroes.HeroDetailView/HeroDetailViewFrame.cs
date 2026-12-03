using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class HeroDetailViewFrame : GameObject
{
	private CremeHoleFiller holefiller;

	public HeroTextManager herotextmangr;

	private HeroStatBarsMain herostatbars;

	public HeroDetailViewFrame(float ParentScale, Player player)
	{
		vLocation = new Vector2(0f, 61f);
		DrawRect = new Rectangle(863, 778, 73, 176);
		vLocation.Y += DrawRect.Height;
		vLocation *= ParentScale;
		DrawOrigin.Y = DrawRect.Height;
		scale = ParentScale;
		holefiller = new CremeHoleFiller(ParentScale);
		herotextmangr = new HeroTextManager(HEROTYPE.None, player, holefiller.vScale.Y, vLocation, new Vector2(DrawRect.Width, DrawRect.Height) * scale);
		herostatbars = new HeroStatBarsMain();
	}

	public void SelectNewHero(HEROTYPE herotype, Player player, float ExtraFromButtonsForDetailView)
	{
		herotextmangr.SelectNewHero(herotype, player, ExtraFromButtonsForDetailView);
		herostatbars.SetNewValues(herotype, player);
	}

	public void UpdateDetailViewFrame(float DeltaTime, Player player, Vector2 Offset)
	{
		herotextmangr.UpdateHeroTextManager(DeltaTime, player, vLocation + Offset);
		herostatbars.UpdateHeroStatBarsMain();
	}

	public void PreDrawDetailViewFrame(SpriteBatch pointspritebatch, Vector2 Offset, HeroSelectButtonManager herobuttons)
	{
		holefiller.DrawCremeHoleFiller(pointspritebatch, vLocation + Offset);
		herotextmangr.DrawHeroTextManager(pointspritebatch, Vector2.Zero + Offset, new Vector2(0f, herobuttons.ExtraDrawHeight + HeroSelectButtonManager.ExtraYForText));
		herobuttons.DrawHeroButtonManager(pointspritebatch, Offset, herotextmangr.herotextdragcontroller.CurrentOffset.Y);
	}

	public void DrawDetailViewFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
		herostatbars.DrawHeroStatBarsMain(pointspritebatch, Offset + PowerSummary.HeightForPowerBars);
	}
}

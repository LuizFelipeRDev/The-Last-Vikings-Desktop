using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.BeachBattle.HeroFinding;

internal class HeroPortrait
{
	private LerpHandler_Float lerper;

	private HeroIcon heroicon;

	private bool Exiting;

	private bool HeroHasBeenSetUp;

	public HeroPortrait(Player player, HEROTYPE herotype)
	{
		HeroHasBeenSetUp = false;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -768f, 0f, 3f);
		heroicon = new HeroIcon(herotype, player, _IsForBeachBattle: true);
		Exiting = false;
	}

	public void UpdateHeroPortrait(float DeltaTime, bool StartExitNow)
	{
		if (HeroHasBeenSetUp && StartExitNow && !Exiting)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -768f, 3f, ForceResetSpeed: true);
			Exiting = true;
		}
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawHeroPortrait(SpriteBatch pointspritebatch)
	{
		heroicon.DrawHeroIcon(pointspritebatch, new Vector2(512f, 256f + lerper.Value - 70f));
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView;

internal class HeroXPPortraitManager
{
	private XPHeroGuy xpheroguy;

	private CyclingBeam cyclingbeam;

	private CentreBeam centrebeam;

	private heroParticles heroparticles;

	internal static float VerticalPosition;

	internal static float HeroGap;

	private GrassManager grassmanager;

	public HeroXPPortraitManager(Player player)
	{
		VerticalPosition = Sengine.ReferenceScreenRes.Y * 0.7f;
		HeroGap = VerticalPosition;
		HeroGap -= 70f;
		xpheroguy = new XPHeroGuy(player);
		cyclingbeam = new CyclingBeam(xpheroguy.scale);
		centrebeam = new CentreBeam(xpheroguy.scale);
		heroparticles = new heroParticles(xpheroguy.scale);
		grassmanager = new GrassManager(xpheroguy.scale);
	}

	public void UpdateHeroXPPortraitManager(float DeltaTime)
	{
		xpheroguy.UpdateXPHeroGuy(DeltaTime);
		cyclingbeam.UpdateCyclingBeam(DeltaTime);
		centrebeam.UpdateCentreBeam(DeltaTime);
		heroparticles.UpdateheroParticles(DeltaTime);
		grassmanager.UpdateGrassManager(DeltaTime);
	}

	public void DrawHeroXPPortraitManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		cyclingbeam.DrawCyclingBeam(pointspritebatch, Offset + xpheroguy.vLocation);
		heroparticles.DrawheroParticles(pointspritebatch, Offset + xpheroguy.vLocation);
		centrebeam.DrawCentreBeam(pointspritebatch, Offset + xpheroguy.vLocation);
		grassmanager.DrawGrassManager(pointspritebatch, Offset + xpheroguy.vLocation);
		xpheroguy.DrawXPHeroGuy(pointspritebatch, Offset);
	}
}

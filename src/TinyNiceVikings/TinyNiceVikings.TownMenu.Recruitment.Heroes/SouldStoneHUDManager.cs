using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI.HeroSouls;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes;

internal class SouldStoneHUDManager
{
	private HeroSoulCounter hscounter;

	private bool Active;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	public SouldStoneHUDManager(Player player)
	{
		Active = true;
		hscounter = new HeroSoulCounter();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 600f, 0f, 3f);
		hscounter.vLocation.X = 990f;
		hscounter.vLocation.Y = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
		hscounter.vLocation.Y -= 192f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 600f, 3f);
	}

	public void UpdateSouldStoneHUDManager(float DeltaTime, Player player)
	{
		if (Active)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			Offset = new Vector2(lerper.Value, 0f);
			hscounter.UpdateHeroSoulCounter(player);
		}
	}

	public void DrawSouldStoneHUDManager(SpriteBatch pointspritebatch, Vector2 ExtraOfffset)
	{
		if (Active)
		{
			hscounter.DrawHeroSoulCounter(pointspritebatch, Offset);
		}
	}
}

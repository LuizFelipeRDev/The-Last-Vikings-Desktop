using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class RouteProgressBGFrame : GameObject
{
	private Vector2 vScale;

	private Vector2 Biggvscale;

	public RouteProgressBGFrame()
	{
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		SetAllColours(1f, 1f, 1f);
		SetAlpha(AlphaTargetOnly: false, 0f, 0.6f, 0.6f);
		vScale = new Vector2(600f, 100f);
		Biggvscale = vScale;
		Biggvscale.X += 10f;
		Biggvscale.Y += 10f;
	}

	public void UpdateRouteProgressBGFrame()
	{
	}

	public void DrawRouteProgressBGFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		SetAllColours(0f, 0f, 0f);
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, Biggvscale);
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}

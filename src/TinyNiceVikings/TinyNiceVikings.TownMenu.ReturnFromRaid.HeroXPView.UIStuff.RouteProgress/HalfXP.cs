using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class HalfXP
{
	private GameObject BGObj;

	private Vector2 Size;

	public HalfXP()
	{
		BGObj = new GameObject();
		BGObj.DrawRect = Game1.WHitePixelRect;
		BGObj.SetDrawOriginToCentre();
		BGObj.SetAlpha(0.8f);
		Size = new Vector2(500f, 40f);
		BGObj.SetAllColours(0f, 0f, 0f);
		BGObj.vLocation.Y = 80f;
	}

	public void DrawHalfXP(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		BGObj.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, Size);
		TextFunctions.DrawJustifiedText("AUTO-FIRE, XP EARNED AT 50%", AssetContainer.TextScaleFour, Offset + BGObj.vLocation + new Vector2(0f, 3f), Color.Gray, 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

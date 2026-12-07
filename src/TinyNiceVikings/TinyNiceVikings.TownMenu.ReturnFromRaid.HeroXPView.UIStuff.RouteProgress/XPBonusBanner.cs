using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class XPBonusBanner
{
	private GameObject BGObj;

	private Vector2 Size;

	public XPBonusBanner()
	{
		BGObj = new GameObject();
		BGObj.DrawRect = Game1.WHitePixelRect;
		BGObj.SetDrawOriginToCentre();
		BGObj.SetAlpha(0.8f);
		Size = new Vector2(500f, 40f);
		BGObj.SetAllColours(0.05f, 0.2f, 0.05f);
		BGObj.vLocation.Y = 80f;
	}

	public void DrawXPBonusBanner(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		BGObj.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, Size);
		TextFunctions.DrawJustifiedText("NO AUTO-FIRE: +10% XP", AssetContainer.TextScaleFour, Offset + BGObj.vLocation + new Vector2(0f, 3f), Color.LightGreen, 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

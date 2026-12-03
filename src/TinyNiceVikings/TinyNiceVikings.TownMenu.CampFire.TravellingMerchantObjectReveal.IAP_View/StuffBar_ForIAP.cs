using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.IAP_View;

internal class StuffBar_ForIAP : GameObject
{
	private Vector2 vscale;

	public StuffBar_ForIAP()
	{
		DrawRect = new Rectangle(190, 0, 1, 50);
		SetDrawOriginToCentre();
		DrawOrigin.X = 0f;
		vscale = new Vector2(1024f, 4f);
	}

	public void DrawStuffBar_ForIAP(Vector2 OriginLeft, SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, OriginLeft, vscale);
	}
}

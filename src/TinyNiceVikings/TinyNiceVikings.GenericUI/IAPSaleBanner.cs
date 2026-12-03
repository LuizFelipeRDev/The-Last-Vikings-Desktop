using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class IAPSaleBanner : GameObject
{
	private GameObject textgameobject;

	public IAPSaleBanner()
	{
		DrawRect = new Rectangle(783, 1002, 209, 22);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 60f);
		textgameobject = new GameObject();
		textgameobject.SetAllColours(ColourData.GoldTextColour);
		textgameobject.vLocation.Y = 22f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateIAPSaleBanner()
	{
	}

	public void DrawIAPSaleBanner(SpriteBatch pointspritebatch)
	{
		if (GameFlags.IsCNY || GameFlags.IsCNYTwo)
		{
			Draw(pointspritebatch, AssetContainer.UISheetTwo);
			TextFunctions.DrawJustifiedText("ENDS 25TH FEB", 3f, vLocation + textgameobject.vLocation, textgameobject.GetColour(), textgameobject.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPage;

internal class EventHeading : GameObject
{
	private GameObject Bar;

	private Vector2 VSize;

	private string PageHeading;

	public EventHeading(int PageIndex)
	{
		if (PageIndex == 0)
		{
			PageHeading = Localization.GetText(275);
		}
		else if (PageIndex < 0)
		{
			PageHeading = Localization.GetText(276);
		}
		else
		{
			PageHeading = Localization.GetText(277);
		}
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleFive;
		vLocation = new Vector2(512f, MainPageHeadingButtons.YHeightForButtons + 5f);
		Bar = new GameObject();
		Bar.DrawRect = Game1.WHitePixelRect;
		Bar.SetDrawOriginToCentre();
		Bar.vLocation = new Vector2(0f, -4f);
		Bar.SetAllColours(ColourData.StandardDarkBGCenter);
		VSize = new Vector2(700f, 50f);
	}

	public void UpdateEventHeading()
	{
	}

	public void DrawEventHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Bar.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset + vLocation, VSize);
		TextFunctions.DrawJustifiedText(PageHeading, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

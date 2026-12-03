using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.HeadingsManager;

internal class Heading : GameObject
{
	public string AreaName;

	private Vector2 TextPosition;

	public void SetNewHeading(MenuState menustate)
	{
		scale = 4f;
		TextPosition = new Vector2(20f, 25f);
		AreaName = menuStateManager.GetMenuStateToString(menustate);
		SetAllColours(ColourData.GoldTextColour);
	}

	public void DrawHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Offset.X > -500f)
		{
			TextFunctions.DrawTextWithDropShadow(AreaName, scale, TextPosition + Offset, GetColour(), 1f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, RightJustified: false);
		}
	}
}

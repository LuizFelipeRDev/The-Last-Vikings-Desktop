using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Events.PreBattleDisplay.MainPage;

internal class HeadingButtonNew : GameObject
{
	public HeadingButtonNew()
	{
		SetAllColours(ColourData.DarkGreen);
	}

	public void UpdateHeadingButtonNew(float DeltaTime)
	{
		AlphaCycle(0.4f, 1f, 0.5f);
		UpdateColours(DeltaTime);
	}

	public void DrawHeadingButtonNew(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText("NEW", AssetContainer.TextScaleFour, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

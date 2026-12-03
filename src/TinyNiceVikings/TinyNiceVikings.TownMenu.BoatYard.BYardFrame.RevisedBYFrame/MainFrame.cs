using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class MainFrame : GameObject
{
	private GenericFrame_Revised frame;

	public MainFrame()
	{
		vLocation = new Vector2(512f, Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight);
		vLocation.Y -= 171f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		frame = new GenericFrame_Revised(360f * Sengine.ScreenRatioUpwardsMultiplier.Y, 900f, vLocation, 0f, 0f, MiddleIsBlack: false, SetAlphaToFull: true);
		frame.SetHeading(Localization.GetText(2172));
	}

	public void DrawMainFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		frame.DrawGenericFrame_Revised(pointspritebatch, Offset);
	}
}

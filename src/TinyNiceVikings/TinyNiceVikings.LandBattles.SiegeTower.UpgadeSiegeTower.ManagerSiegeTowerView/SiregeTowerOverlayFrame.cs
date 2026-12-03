using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView;

internal class SiregeTowerOverlayFrame
{
	private LerpHandler_Float lerper;

	public Vector2 Offset;

	private GameObject BackAlphaThing;

	private GameObject RightEdge;

	private GameObject BottomRightCorner;

	private GameObject BottomLine;

	private Vector2 RightEdgeVScale;

	private Vector2 BackAlphaThingvScale;

	private Vector2 BottomLinevScale;

	private Vector2 TopFrameStretchervScale;

	private GameObject TopFrame;

	private GameObject TopFrameStretcher;

	private Vector2 TopPos;

	private GameObject TextObj;

	internal static float MaxLerpOn = 980f;

	private string TextForHeading;

	public SiregeTowerOverlayFrame(float Height, Vector2 Top)
	{
		TopPos = Top;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, 0f, 3f);
		RightEdge = new GameObject();
		RightEdge.DrawRect = new Rectangle(191, 133, 2, 1);
		RightEdgeVScale = new Vector2(3f, Height - 6f);
		RightEdge.vLocation.Y = 3f;
		RightEdge.DrawOrigin.X = RightEdge.DrawRect.Width;
		BackAlphaThing = new GameObject();
		BackAlphaThing.DrawRect = Game1.WHitePixelRect;
		BackAlphaThing.SetAllColours(13f / 85f, 9f / 85f, 0.07450981f);
		BackAlphaThing.SetAlpha(0.8f);
		BackAlphaThingvScale = new Vector2(1024f, Height);
		BackAlphaThing.vLocation = new Vector2(-2f, 3f);
		BackAlphaThing.DrawOrigin.X = 1f;
		BottomRightCorner = new GameObject();
		BottomRightCorner.DrawRect = new Rectangle(191, 182, 2, 2);
		BottomRightCorner.DrawOrigin = new Vector2(2f, 2f);
		BottomRightCorner.scale = 3f;
		BottomRightCorner.vLocation = new Vector2(0f, Height);
		BottomLine = new GameObject();
		BottomLinevScale = new Vector2(1024f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BottomLine.DrawRect = new Rectangle(178, 182, 1, 2);
		BottomLine.DrawOrigin = new Vector2(1f, 2f);
		BottomLine.vLocation.Y = Height;
		BottomLine.vLocation.X -= 4f;
		TopFrame = new GameObject();
		TopFrame.DrawRect = new Rectangle(392, 307, 28, 13);
		TopFrame.scale = 3f;
		TopFrame.DrawOrigin.X = 17f;
		TopFrameStretcher = new GameObject();
		TopFrameStretcher.DrawRect = new Rectangle(334, 307, 1, 13);
		TopFrameStretcher.scale = 3f;
		TopFrameStretcher.DrawOrigin.X = 1f;
		TopFrameStretchervScale = new Vector2(1024f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObj = new GameObject();
		TextObj.scale = AssetContainer.TextScaleFour;
		TextObj.vLocation = new Vector2(-80f, 5f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObj.SetAllColours(ColourData.BrownTextColour);
		TextForHeading = " ";
	}

	public void SetHeading(string Text)
	{
		TextForHeading = Text;
	}

	public void LerpOn(bool LerpOn = true, float Width = 512f)
	{
		if (LerpOn)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, Width, 3f);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -100f, 3f);
		}
		Offset = new Vector2(lerper.Value, 0f) + TopPos;
	}

	public void UpdateSiregeTowerOverlayFrame(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(lerper.Value, 0f) + TopPos;
	}

	public void DrawSiegeTowerOverlayFrame(SpriteBatch pointspritebatch)
	{
		BackAlphaThing.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, BackAlphaThingvScale);
		RightEdge.Draw(pointspritebatch, AssetContainer.UISheet, Offset, RightEdgeVScale);
		BottomRightCorner.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		BottomLine.Draw(pointspritebatch, AssetContainer.UISheet, Offset, BottomLinevScale);
		TopFrameStretcher.Draw(pointspritebatch, AssetContainer.UISheet, Offset, TopFrameStretchervScale);
		TopFrame.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		TextFunctions.DrawTextWithDropShadow(TextForHeading, TextObj.scale, TextObj.vLocation + Offset, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class GenericFrame_Revised
{
	private GameObject BackAlphaThing;

	private GameObject RightEdge;

	private GameObject BottomRightCorner;

	private GameObject BottomLine;

	private GameObject LeftEdge;

	private GameObject BottomLeftCorner;

	private Vector2 RightEdgeVScale;

	private Vector2 BackAlphaThingvScale;

	private Vector2 BottomLinevScale;

	private Vector2 TopFrameStretchervScale;

	private Vector2 LeftEdgevScale;

	private LerpHandler_Float lerper;

	private GameObject TopFrame;

	private GameObject TopFrameLeftBit;

	private GameObject TopFrameStretcher;

	private Vector2 TopPos;

	private GameObject TextObj;

	public float WidthWithoutPiintyBits;

	private string TextForHeading;

	public Vector2 Position;

	private bool Exiting;

	private float LerpReturnValue;

	private bool LerpingOffToRight;

	public GenericFrame_Revised(float Height, float Width, Vector2 TopCentre, float LerpStartPos, float LerpEndPos, bool MiddleIsBlack = false, bool SetAlphaToFull = false)
	{
		Exiting = false;
		float num = 13f;
		WidthWithoutPiintyBits = Width - num * 2f * 3f;
		TopPos = TopCentre;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, LerpStartPos, LerpEndPos, 3f);
		RightEdge = new GameObject();
		RightEdge.DrawRect = new Rectangle(191, 133, 2, 1);
		RightEdgeVScale = new Vector2(3f, Height - 6f);
		RightEdge.vLocation.Y = 3f;
		RightEdge.vLocation.X = Width * 0.5f - num * 3f;
		RightEdge.DrawOrigin.X = 2f;
		LeftEdge = new GameObject();
		LeftEdge.DrawRect = new Rectangle(146, 133, 2, 1);
		LeftEdgevScale = new Vector2(3f, Height - 6f);
		LeftEdge.vLocation.Y = 3f;
		LeftEdge.vLocation.X = (Width * 0.5f - num * 3f) * -1f;
		LeftEdge.DrawOrigin.X = 0f;
		BackAlphaThing = new GameObject();
		BackAlphaThing.DrawRect = Game1.WHitePixelRect;
		BackAlphaThing.SetAllColours(13f / 85f, 9f / 85f, 0.07450981f);
		if (MiddleIsBlack)
		{
			BackAlphaThing.SetAllColours(0f, 0f, 0f);
		}
		BackAlphaThing.SetAlpha(0.8f);
		BackAlphaThingvScale = new Vector2(Width - num * 2f * 3f, Height);
		BackAlphaThingvScale.X -= 8f;
		BackAlphaThingvScale.Y -= 6f;
		BackAlphaThing.vLocation = new Vector2(0f, 0f);
		BackAlphaThing.DrawOrigin.X = 0.5f;
		if (SetAlphaToFull)
		{
			BackAlphaThing.SetAlpha(1f);
		}
		BottomLine = new GameObject();
		BottomLinevScale = new Vector2(Width - num * 2f * 3f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		BottomLinevScale.X -= 8f;
		BottomLine.DrawRect = new Rectangle(178, 182, 1, 2);
		BottomLine.DrawOrigin = new Vector2(0.5f, 2f);
		BottomLine.vLocation.Y = Height;
		BottomRightCorner = new GameObject();
		BottomRightCorner.DrawRect = new Rectangle(191, 182, 2, 2);
		BottomRightCorner.DrawOrigin = new Vector2(2f, 2f);
		BottomRightCorner.scale = 3f;
		BottomRightCorner.vLocation = new Vector2(Width * 0.5f - num * 3f, Height);
		BottomLeftCorner = new GameObject();
		BottomLeftCorner.DrawRect = new Rectangle(146, 182, 2, 2);
		BottomLeftCorner.DrawOrigin = new Vector2(0f, 2f);
		BottomLeftCorner.scale = 3f;
		BottomLeftCorner.vLocation = new Vector2(Width * -0.5f + num * 3f, Height);
		TopFrame = new GameObject();
		TopFrame.DrawRect = new Rectangle(392, 307, 28, 13);
		TopFrame.scale = 3f;
		TopFrame.DrawOrigin.X = 27.5f;
		TopFrame.vLocation.X = Width * 0.5f;
		TopFrameLeftBit = new GameObject();
		TopFrameLeftBit.DrawRect = new Rectangle(228, 307, 28, 13);
		TopFrameLeftBit.scale = 3f;
		TopFrameLeftBit.vLocation.X = Width * -0.5f;
		TopFrameLeftBit.DrawOrigin.X = 0f;
		TopFrameStretcher = new GameObject();
		TopFrameStretcher.DrawRect = new Rectangle(334, 307, 1, 13);
		TopFrameStretcher.scale = 3f;
		TopFrameStretcher.DrawOrigin.X = 0.5f;
		TopFrameStretchervScale = new Vector2(Width - num * 3f * 2f, 3f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObj = new GameObject();
		TextObj.scale = AssetContainer.TextScaleFour;
		TextObj.vLocation = new Vector2(0f, 22f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextObj.SetAllColours(ColourData.BrownTextColour);
		TextForHeading = " ";
		Position = new Vector2(lerper.Value, 0f) + TopPos;
	}

	public void LerpOff(float LerpEndPos, float LerpReturnCompleteLevel)
	{
		if (!Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, LerpEndPos, 3f);
			LerpReturnValue = LerpReturnCompleteLevel;
			if (LerpReturnCompleteLevel > lerper.Value)
			{
				LerpingOffToRight = true;
			}
			else
			{
				LerpingOffToRight = false;
			}
		}
	}

	public void SetHeading(string Text)
	{
		TextForHeading = Text;
	}

	public bool UpdateGenericFrame_Revised(float DeltaTime)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Position = new Vector2(lerper.Value, 0f) + TopPos;
		if (Exiting && ((LerpingOffToRight && lerper.Value > LerpReturnValue) || (!LerpingOffToRight && lerper.Value < LerpReturnValue)))
		{
			result = true;
		}
		return result;
	}

	public void DrawGenericFrame_Revised(SpriteBatch pointspritebatch)
	{
		DrawGenericFrame_Revised(pointspritebatch, Vector2.Zero);
	}

	public void DrawGenericFrame_Revised(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BackAlphaThing.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position + Offset, BackAlphaThingvScale);
		RightEdge.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset, RightEdgeVScale);
		BottomLine.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset, BottomLinevScale);
		BottomRightCorner.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset);
		BottomLeftCorner.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset);
		LeftEdge.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset, LeftEdgevScale);
		TopFrameStretcher.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset, TopFrameStretchervScale);
		TopFrame.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset);
		TopFrameLeftBit.Draw(pointspritebatch, AssetContainer.UISheet, Position + Offset);
		TextFunctions.DrawJustifiedText(TextForHeading, TextObj.scale, TextObj.vLocation + Position + Offset, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, Uppercase: true);
	}
}

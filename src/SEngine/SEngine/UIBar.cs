using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;

namespace SEngine;

public class UIBar : GameObject
{
	public GameObject FrameOuter;

	private GameObject FrameInner;

	public GameObject BarContentsTopHighLight;

	public GameObject BarContentsBottomLowlight;

	public GameObject BarContents;

	private float FullNess;

	private Vector2 SizeOfContents;

	private float PixelSizeForBorder;

	private Vector2 TopHighlightScale;

	private Vector2 BaseHighlightScale;

	private Vector2 ContentsScale;

	private Vector2 FrameInnerScale;

	public Vector2 FrameOuterScale;

	public bool DrawFromLeft;

	private bool SkipMicroBarSCale;

	private float FlashFadeTime;

	private float FlashAlpha;

	private float FlashStartAlpha;

	private float FlashFadeTimer;

	private Vector2 Border;

	public UIBar(Vector2 _SizeOfContents, float _PixelSizeForBorder, Rectangle WhitePixelRectangle, bool _DrawFromLeft = false)
	{
		DrawFromLeft = _DrawFromLeft;
		PixelSizeForBorder = _PixelSizeForBorder;
		SizeOfContents = _SizeOfContents;
		FrameOuter = new GameObject();
		FrameOuter.DrawRect = WhitePixelRectangle;
		FrameOuter.SetDrawOriginToCentre();
		FrameInner = new GameObject();
		FrameInner.DrawRect = WhitePixelRectangle;
		FrameInner.SetDrawOriginToCentre();
		BarContentsTopHighLight = new GameObject();
		BarContentsTopHighLight.DrawRect = WhitePixelRectangle;
		BarContentsTopHighLight.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		BarContentsBottomLowlight = new GameObject();
		BarContentsBottomLowlight.DrawRect = WhitePixelRectangle;
		BarContentsBottomLowlight.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		BarContents = new GameObject();
		BarContents.DrawRect = WhitePixelRectangle;
		BarContents.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		SetPositionsOnRotate();
	}

	public void SetUpColours(Vector3 _FrameOuter, Vector3 _FrameInner, Vector3 BarContent, Vector3 BarHighlight, Vector3 BarLowlight)
	{
		FrameOuter.SetAllColours(_FrameOuter.X, _FrameOuter.Y, _FrameOuter.Z);
		FrameInner.SetAllColours(_FrameInner.X, _FrameInner.Y, _FrameInner.Z);
		BarContents.SetAllColours(BarContent.X, BarContent.Y, BarContent.Z);
		BarContentsBottomLowlight.SetAllColours(BarLowlight.X, BarLowlight.Y, BarLowlight.Z);
		BarContentsTopHighLight.SetAllColours(BarHighlight.X, BarHighlight.Y, BarHighlight.Z);
	}

	public void SetUpGreenBar(bool FrameIsBlack = true)
	{
		if (!FrameIsBlack)
		{
			FrameOuter.SetAllColours(0.8f, 0.8f, 0.8f);
		}
		else
		{
			FrameOuter.SetAllColours(0f, 0f, 0f);
		}
		FrameInner.SetAllColours(0.2f, 0.2f, 0.2f);
		BarContents.SetAllColours(new Vector3(21f, 251f, 0f) / 255f);
		BarContentsBottomLowlight.SetAllColours(new Vector3(22f, 74f, 13f) / 255f);
		BarContentsTopHighLight.SetAllColours(new Vector3(160f, 230f, 148f) / 255f);
	}

	public void SetWhiteFlash(float AlphaFadeTime, float _FlashAlpha = 0.5f)
	{
		FlashFadeTime = AlphaFadeTime;
		FlashAlpha = _FlashAlpha;
		FlashStartAlpha = _FlashAlpha;
		FlashFadeTimer = AlphaFadeTime;
	}

	public void SetFullness(float _FullNess)
	{
		FullNess = _FullNess;
		SetPositionsOnRotate();
	}

	public bool CheckUIBarForTaps(Vector2[] TouchArray, Vector2 Offset)
	{
		bool result = false;
		if (TouchArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Offset, 1f, FrameOuterScale.X, FrameOuterScale.Y, TouchArray[0]))
		{
			result = true;
		}
		return result;
	}

	public void UpdateUIBar(float DeltaTime)
	{
		if (FlashFadeTimer > 0f)
		{
			FlashFadeTimer -= DeltaTime;
			if (FlashFadeTimer < 0f)
			{
				FlashFadeTimer = 0f;
			}
		}
	}

	public void DrawUI_Bar(SpriteBatch pointspritebatch, Vector2 Offset, Texture2D SpriteSheet, bool SkipDrawFrame = false, float OverAllScaleMult = -1f)
	{
		bool flag = false;
		if (OverAllScaleMult == -1f)
		{
			OverAllScaleMult = 1f;
		}
		else
		{
			flag = true;
		}
		if (DrawFromLeft)
		{
			Offset.X += FrameOuterScale.X * 0.5f * OverAllScaleMult;
		}
		if (!SkipDrawFrame)
		{
			FrameOuter.Draw(pointspritebatch, SpriteSheet, Offset, FrameOuterScale * OverAllScaleMult);
			FrameInner.Draw(pointspritebatch, SpriteSheet, Offset, FrameInnerScale * OverAllScaleMult);
		}
		if (!(FullNess > 0f))
		{
			return;
		}
		if (flag)
		{
			BarContentsBottomLowlight.vLocation = vLocation;
			BarContentsBottomLowlight.vLocation.X -= FrameInnerScale.X * OverAllScaleMult * 0.5f;
		}
		BarContentsBottomLowlight.Draw(pointspritebatch, SpriteSheet, Offset, BaseHighlightScale * OverAllScaleMult);
		if (TopHighlightScale.X > 0f)
		{
			if (flag)
			{
				BarContentsTopHighLight.vLocation.X = BarContentsBottomLowlight.vLocation.X;
				BarContentsTopHighLight.vLocation.Y = vLocation.Y;
				BarContentsTopHighLight.vLocation.Y -= Border.Y * 0.5f * OverAllScaleMult * Sengine.ScreenRatioUpwardsMultiplier.Y;
			}
			BarContentsTopHighLight.Draw(pointspritebatch, SpriteSheet, Offset, TopHighlightScale * OverAllScaleMult);
		}
		if (flag)
		{
			BarContents.vLocation = vLocation;
			SkipMicroBarSCale = true;
			BarContents.vLocation.X -= FrameInnerScale.X * OverAllScaleMult * 0.5f;
			if (!SkipMicroBarSCale)
			{
				BarContents.vLocation.X += Border.X * OverAllScaleMult;
			}
		}
		BarContents.Draw(pointspritebatch, SpriteSheet, Offset, ContentsScale * OverAllScaleMult);
		_ = FlashFadeTimer;
		_ = 0f;
	}

	private void SetPositions(float Mult = 1f)
	{
		Vector2 vector = new Vector2(SizeOfContents.X * 0.5f * Mult, 0f);
		if (!Orientation.IsLandscape)
		{
			vector = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(vector);
		}
		vector.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		BarContentsTopHighLight.vLocation = vLocation - vector;
		BarContentsBottomLowlight.vLocation = BarContentsTopHighLight.vLocation;
		BarContents.vLocation = BarContentsTopHighLight.vLocation + new Vector2(Border.X * Mult, 0f);
	}

	public void SetPositionsOnRotate()
	{
		SkipMicroBarSCale = false;
		Border = new Vector2(PixelSizeForBorder, PixelSizeForBorder);
		FrameInnerScale = SizeOfContents;
		FrameOuterScale = SizeOfContents + new Vector2(PixelSizeForBorder * 2f, PixelSizeForBorder * 2f);
		if (!Orientation.IsLandscape)
		{
			Border = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(Border);
			FrameInnerScale = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(FrameInnerScale);
			FrameOuterScale = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(FrameOuterScale);
		}
		FrameInnerScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		FrameOuterScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		Border.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (FullNess > 0f)
		{
			SetPositions();
			ContentsScale = FrameInnerScale;
			ContentsScale.X *= FullNess;
			BaseHighlightScale = ContentsScale;
			TopHighlightScale = ContentsScale;
			ContentsScale.Y -= Border.Y * 2f;
			TopHighlightScale.Y -= Border.Y;
			BarContentsTopHighLight.vLocation.Y -= Border.Y * 0.5f;
			if (ContentsScale.X < 0f)
			{
				ContentsScale.X = BaseHighlightScale.X;
				ContentsScale.X = FrameInnerScale.X;
				ContentsScale.X *= FullNess;
				BarContents.vLocation.X = BarContentsBottomLowlight.vLocation.X;
				TopHighlightScale.X = ContentsScale.X;
				SkipMicroBarSCale = true;
			}
		}
	}
}

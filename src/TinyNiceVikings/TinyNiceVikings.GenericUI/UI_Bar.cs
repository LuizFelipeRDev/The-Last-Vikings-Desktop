using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class UI_Bar : GameObject
{
	private GameObject FrameOuter;

	private GameObject FrameInner;

	private Vector2 vscaleInner;

	private Vector2 vScaleOuter;

	public GameObject BarContents;

	private GameObject BarContentsTopHighLight;

	private GameObject BarContentsBottomLowlight;

	private Vector2 BarContentsVScale;

	private Vector2 BarContentsTopHighLightScale;

	private Vector2 BarContentsBottomLowlightScale;

	private bool WillDrawContents;

	private bool WillDrawRight;

	private Vector2 BarContentsBaseLowLightScaleOffset;

	private new bool UpdateColours;

	public bool Vertical;

	public bool IsReveresed;

	public float Fullness;

	public UI_Bar(float PixelSize, Vector2 SizeInPixels, Rectangle WhitePixelRect, Vector2 LocationOfCenterOfBar, bool IsVertical = false, bool FillsInReverse = false)
	{
		UpdateColours = false;
		IsReveresed = FillsInReverse;
		Vertical = IsVertical;
		vLocation = LocationOfCenterOfBar;
		scale = PixelSize;
		SetFrame(ref FrameOuter, LocationOfCenterOfBar, WhitePixelRect);
		SetFrame(ref FrameInner, LocationOfCenterOfBar, WhitePixelRect);
		vscaleInner = new Vector2(SizeInPixels.X - 2f, SizeInPixels.Y - 2f) * PixelSize;
		vScaleOuter = SizeInPixels * PixelSize;
		SetFrame(ref BarContents, LocationOfCenterOfBar, WhitePixelRect);
		if (FillsInReverse)
		{
			BarContents.DrawOrigin.X = 1f;
			BarContents.vLocation.X = (SizeInPixels.X - 2f) * PixelSize * 0.5f;
		}
		else
		{
			BarContents.DrawOrigin.X = 0f;
			BarContents.vLocation.X = 0f - (SizeInPixels.X - 2f) * PixelSize * 0.5f;
		}
		BarContentsVScale.Y = (SizeInPixels.Y - 2f) * PixelSize;
		SetFrame(ref BarContentsTopHighLight, LocationOfCenterOfBar, WhitePixelRect);
		if (FillsInReverse)
		{
			BarContentsTopHighLight.DrawOrigin.X = 1f;
			BarContentsTopHighLight.vLocation.X = SizeInPixels.X * PixelSize * 0.5f;
		}
		else
		{
			BarContentsTopHighLight.DrawOrigin.X = 0f;
			BarContentsTopHighLight.vLocation.X = 0f - SizeInPixels.X * PixelSize * 0.5f;
		}
		BarContentsTopHighLightScale.Y = SizeInPixels.Y * PixelSize;
		BarContentsBaseLowLightScaleOffset = new Vector2(0f, PixelSize * -0.5f);
		SetFrame(ref BarContentsBottomLowlight, LocationOfCenterOfBar, WhitePixelRect);
		if (FillsInReverse)
		{
			BarContentsBottomLowlight.DrawOrigin.X = 1f;
			BarContentsBottomLowlight.vLocation.X = SizeInPixels.X * PixelSize * 0.5f;
		}
		else
		{
			BarContentsBottomLowlight.DrawOrigin.X = 0f;
			BarContentsBottomLowlight.vLocation.X = 0f - SizeInPixels.X * PixelSize * 0.5f;
		}
		if (!IsVertical)
		{
			BarContentsBottomLowlight.vLocation.Y += PixelSize;
		}
		BarContentsBottomLowlightScale.Y = (SizeInPixels.Y - 1f) * PixelSize;
		if (IsVertical)
		{
			BarContentsBottomLowlight.vLocation = new Vector2(BarContentsBottomLowlight.vLocation.Y, 0f - BarContentsBottomLowlight.vLocation.X);
			BarContentsBottomLowlight.vLocation.X += PixelSize * 0.5f;
			BarContentsBottomLowlight.vLocation.Y += PixelSize * 0.5f;
			BarContentsBottomLowlight.DrawOrigin = new Vector2(BarContentsBottomLowlight.DrawOrigin.Y, 1f);
			BarContentsTopHighLight.vLocation = new Vector2(BarContentsTopHighLight.vLocation.Y, 0f - BarContentsTopHighLight.vLocation.X);
			BarContentsTopHighLight.DrawOrigin = new Vector2(BarContentsTopHighLight.DrawOrigin.Y, 1f);
			BarContents.vLocation = new Vector2(BarContents.vLocation.Y, 0f - BarContents.vLocation.X);
			BarContents.DrawOrigin = new Vector2(BarContents.DrawOrigin.Y, 1f);
		}
		SetFullness(0f);
	}

	public void FadeOut(float TimeToFadeOut, bool BGOnly = true)
	{
		UpdateColours = true;
		FrameOuter.SetAlpha(AlphaTargetOnly: true, TimeToFadeOut, 1f, 0f);
		FrameInner.SetAlpha(AlphaTargetOnly: true, TimeToFadeOut, 1f, 0f);
	}

	public void UpdateColoursForBar(float DeltaTime)
	{
		if (UpdateColours)
		{
			FrameOuter.UpdateColours(DeltaTime);
			FrameInner.UpdateColours(DeltaTime);
		}
	}

	public void SetUpColours(Vector3 _FrameOuter, Vector3 _FrameInner, Vector3 BarContent, Vector3 BarHighlight, Vector3 BarLowlight)
	{
		FrameOuter.SetAllColours(_FrameOuter.X, _FrameOuter.Y, _FrameOuter.Z);
		FrameInner.SetAllColours(_FrameInner.X, _FrameInner.Y, _FrameInner.Z);
		BarContents.SetAllColours(BarContent.X, BarContent.Y, BarContent.Z);
		BarContentsBottomLowlight.SetAllColours(BarLowlight.X, BarLowlight.Y, BarLowlight.Z);
		BarContentsTopHighLight.SetAllColours(BarHighlight.X, BarHighlight.Y, BarHighlight.Z);
	}

	private void SetFrame(ref GameObject framepiece, Vector2 Position, Rectangle WhitePixelRect)
	{
		framepiece = new GameObject();
		framepiece.DrawRect = WhitePixelRect;
		framepiece.SetDrawOriginToCentre();
	}

	public void SetFullness(float PercentageFull_ZeroToOne, bool SnapToPixelSize = true)
	{
		if (PercentageFull_ZeroToOne > 1f)
		{
			PercentageFull_ZeroToOne = 1f;
		}
		Fullness = PercentageFull_ZeroToOne;
		float num = vScaleOuter.X * Fullness;
		WillDrawRight = false;
		WillDrawContents = false;
		if (num > scale)
		{
			BarContentsBottomLowlightScale.X = scale;
			BarContentsTopHighLightScale.X = num;
		}
		else
		{
			BarContentsBottomLowlightScale.X = num;
			BarContentsTopHighLightScale.X = num;
			WillDrawRight = false;
			WillDrawContents = false;
		}
		if (num > scale * 2f)
		{
			WillDrawRight = true;
			WillDrawContents = true;
			BarContentsVScale.X = num - scale * 2f;
			BarContentsTopHighLightScale.X = num;
			BarContentsBottomLowlightScale.X = num - scale;
		}
	}

	public void DrawUI_Bar(SpriteBatch pointspritebatch, Vector2 Offset, Texture2D SpriteSheet, bool SkipDrawFrame = false, float AlphaMultForContents = 1f)
	{
		float num = BarContentsTopHighLight.fAlpha;
		if (AlphaMultForContents != 1f)
		{
			BarContentsTopHighLight.fAlpha = num * AlphaMultForContents;
			BarContents.fAlpha = num * AlphaMultForContents;
			BarContentsBottomLowlight.fAlpha = num * AlphaMultForContents;
		}
		if (Vertical)
		{
			if (!SkipDrawFrame)
			{
				FrameOuter.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, new Vector2(vScaleOuter.Y, vScaleOuter.X));
				FrameInner.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, new Vector2(vscaleInner.Y, vscaleInner.X));
			}
			if (Fullness > 0f)
			{
				BarContentsTopHighLight.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, new Vector2(BarContentsTopHighLightScale.Y, BarContentsTopHighLightScale.X));
				BarContentsBottomLowlight.Draw(pointspritebatch, SpriteSheet, Offset + vLocation + BarContentsBaseLowLightScaleOffset, new Vector2(BarContentsBottomLowlightScale.Y, BarContentsBottomLowlightScale.X));
				if (WillDrawContents)
				{
					BarContents.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, new Vector2(BarContentsVScale.Y, BarContentsVScale.X));
				}
			}
		}
		else
		{
			if (!SkipDrawFrame)
			{
				FrameOuter.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, vScaleOuter);
				FrameInner.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, vscaleInner);
			}
			if (Fullness > 0f)
			{
				BarContentsTopHighLight.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, BarContentsTopHighLightScale);
				BarContentsBottomLowlight.Draw(pointspritebatch, SpriteSheet, Offset + vLocation + BarContentsBaseLowLightScaleOffset, BarContentsBottomLowlightScale);
				if (WillDrawContents)
				{
					BarContents.Draw(pointspritebatch, SpriteSheet, Offset + vLocation, BarContentsVScale);
				}
			}
		}
		if (AlphaMultForContents != 1f)
		{
			BarContentsTopHighLight.fAlpha = num;
			BarContents.fAlpha = num;
			BarContentsBottomLowlight.fAlpha = num;
		}
	}
}

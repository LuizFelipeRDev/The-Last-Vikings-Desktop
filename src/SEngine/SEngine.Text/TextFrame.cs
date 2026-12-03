using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Rendering;

namespace SEngine.Text;

public class TextFrame : GameObject
{
	public float SpechBubbleExtraHeightForTag;

	private GameObject FFGradient;

	private static Rectangle BaseTopLeftCorner;

	private static Rectangle BaseTopRightCorner;

	private static Rectangle BaseTopBar;

	private static Rectangle BaseBottomBar;

	private static Rectangle BaseLeftBar;

	private static Rectangle BaseRightBar;

	private static Rectangle BaseBottomLeftCorner;

	private static Rectangle BaseBottomRightCorner;

	private static float TextFrameScale;

	private float TextFrame_Scale;

	private Rectangle TopLeftCorner;

	private Rectangle TopRightCorner;

	private Rectangle TopBar;

	private Rectangle BottomBar;

	private Rectangle LeftBar;

	private Rectangle RightBar;

	private Rectangle BottomLeftCorner;

	private Rectangle BottomRightCorner;

	private static Rectangle BaseGradientRect;

	public Vector2 WidthAndHeight;

	public Vector2 Pad;

	public Vector2 Pad_Base;

	private Rectangle SpeechPointerLeft;

	private Rectangle SpeechPointerRight;

	public float FrameEdgeWidth;

	public Vector2 CornerSize;

	private static float static_FrameEdgeWidth;

	private static Vector2 static_CornerSize;

	public bool IsSpeechBubble;

	public bool SpeechBubblePointsLeft;

	private Vector2 WidthAndHeight_Base;

	private float TextScale_Base;

	private float Scale_Base;

	public static void SetRectangles_MustBe16X16(Rectangle _TopLeftCorner, Rectangle _TopRightCorner, Rectangle _BottomLeftCorner, Rectangle _BottomRightCorner, Rectangle _TopBar, Rectangle _BottomBar, Rectangle _LeftBar, Rectangle _RightBar, Rectangle GradientRect, float _FrameWidth, Vector2 _CornerSize)
	{
		BaseTopLeftCorner = _TopLeftCorner;
		BaseTopRightCorner = _TopRightCorner;
		BaseBottomLeftCorner = _BottomLeftCorner;
		BaseBottomRightCorner = _BottomRightCorner;
		BaseTopBar = _TopBar;
		BaseBottomBar = _BottomBar;
		BaseLeftBar = _LeftBar;
		BaseRightBar = _RightBar;
		BaseGradientRect = GradientRect;
		static_FrameEdgeWidth = _FrameWidth;
		static_CornerSize = _CornerSize;
	}

	public void SetGradientColour(Color clr)
	{
		FFGradient.SetAllColours((float)(int)clr.R / 255f, (float)(int)clr.G / 255f, (float)(int)clr.B / 255f);
	}

	public void SetGradientColour(float red, float green, float blue)
	{
		FFGradient.SetAllColours(red, green, blue);
	}

	public void setNewRectangles(Rectangle _TopLeftCorner, Rectangle _TopRightCorner, Rectangle _BottomLeftCorner, Rectangle _BottomRightCorner, Rectangle _TopBar, Rectangle _BottomBar, Rectangle _LeftBar, Rectangle _RightBar, Rectangle GradientRect, Rectangle _SpeechPointerLeft, Rectangle _SpeechPointerRight, float _FrameWidth, Vector2 _CornerSize)
	{
		static_CornerSize = _CornerSize;
		TopLeftCorner = _TopLeftCorner;
		TopRightCorner = _TopRightCorner;
		BottomLeftCorner = _BottomLeftCorner;
		BottomRightCorner = _BottomRightCorner;
		TopBar = _TopBar;
		BottomBar = _BottomBar;
		LeftBar = _LeftBar;
		RightBar = _RightBar;
		FFGradient.DrawRect = GradientRect;
		SpeechPointerLeft = _SpeechPointerLeft;
		SpeechPointerRight = _SpeechPointerRight;
		FrameEdgeWidth = _FrameWidth;
		CornerSize = _CornerSize;
		SpechBubbleExtraHeightForTag = ((float)SpeechPointerLeft.Height - FrameEdgeWidth) * scale;
		SetPositionsOnRotate();
	}

	public TextFrame(Vector2 TopLeft, Vector2 _WidthandHeight, float TextScale, float FrameScale = 2f)
	{
		TopLeftCorner = BaseTopLeftCorner;
		TopRightCorner = BaseTopRightCorner;
		TopBar = BaseTopBar;
		BottomBar = BaseBottomBar;
		LeftBar = BaseLeftBar;
		RightBar = BaseRightBar;
		BottomLeftCorner = BaseBottomLeftCorner;
		BottomRightCorner = BaseBottomRightCorner;
		TextScale_Base = TextScale;
		Pad_Base = new Vector2(5f, 5f) * TextScale;
		Pad = new Vector2(5f, 5f * Sengine.ScreenRatioUpwardsMultiplier.Y) * TextScale;
		FFGradient = new GameObject();
		FFGradient.DrawRect = BaseGradientRect;
		FFGradient.DrawtoRectangle = true;
		vLocation = TopLeft;
		_WidthandHeight += Pad * 2f;
		scale = FrameScale;
		Scale_Base = FrameScale;
		WidthAndHeight = _WidthandHeight;
		WidthAndHeight_Base = WidthAndHeight;
	}

	private void SetScaleForBG()
	{
		float num = WidthAndHeight.X % ((float)TopLeftCorner.Width * scale);
		if (num != 0f)
		{
			int num2 = (int)(WidthAndHeight.X / ((float)TopLeftCorner.Width * scale));
			WidthAndHeight.X = (float)((num2 + 1) * TopLeftCorner.Width) * scale;
			vLocation.X -= ((float)TopLeftCorner.Width * scale - num) * 0.5f;
		}
		float num3 = WidthAndHeight.Y % ((float)TopLeftCorner.Height * scale);
		if (num3 != 0f)
		{
			int num4 = (int)(WidthAndHeight.Y / ((float)TopLeftCorner.Height * scale));
			WidthAndHeight.Y = (float)((num4 + 1) * TopLeftCorner.Height) * scale;
			vLocation.Y -= ((float)TopLeftCorner.Height * scale - num3) * 0.5f;
		}
	}

	public void SetPositionsOnRotate()
	{
		_ = static_CornerSize == Vector2.Zero;
		if (Orientation.IsLandscape)
		{
			scale = Scale_Base;
			WidthAndHeight = WidthAndHeight_Base;
			FrameEdgeWidth = static_FrameEdgeWidth;
			CornerSize = static_CornerSize;
		}
		else
		{
			scale = OrientationMath.GetScaleToMatchRotation(Scale_Base);
			WidthAndHeight = OrientationMath.GetVectorToRotation_RetainSize_Ex_768_1204IsFullScreenPortrait(WidthAndHeight_Base);
			WidthAndHeight.Y *= Sengine.DifferenceInXWidthWhenInPortrait_ReductionMultiplierEquivilant;
			WidthAndHeight.X *= Sengine.LesserAspectRatio * Sengine.DifferenceInXWidthWhenInPortrait_UpwardsMultiplierEquivilant;
			FrameEdgeWidth = OrientationMath.GetScaleToMatchRotation(static_FrameEdgeWidth);
			CornerSize = static_CornerSize;
			CornerSize.Y = OrientationMath.GetFloatToMatchLowerRotation(CornerSize.Y, IncludeRatioCalculations: true);
		}
	}

	public void DrawFF_Frame(SpriteBatch pointspritebatch, Texture2D HUDSheet, float VerticalScale, Vector2 Offset)
	{
		Vector2 vector = Offset + vLocation + CornerSize * scale * new Vector2(0f, VerticalScale);
		Vector2 vector2 = new Vector2(WidthAndHeight.X - CornerSize.X * scale, VerticalScale * (WidthAndHeight.Y - CornerSize.Y * 2f * scale) / (float)FFGradient.DrawRect.Height);
		_ = Orientation.IsLandscape;
		FFGradient.Draw(pointspritebatch, HUDSheet, vector + new Vector2(scale, 0f), vector2, 0f, FFGradient.DrawRect, fAlpha, GetColour());
		float verticalScaleMultiplierOverrideForTopAndBottom = 0f;
		if (VerticalScale != 0f)
		{
			verticalScaleMultiplierOverrideForTopAndBottom = VerticalScale * WidthAndHeight.Y;
			verticalScaleMultiplierOverrideForTopAndBottom = ((!(verticalScaleMultiplierOverrideForTopAndBottom > (float)TopLeftCorner.Height * scale)) ? (verticalScaleMultiplierOverrideForTopAndBottom / ((float)DrawRect.Height * scale)) : 1f);
		}
		if (TopBar.Width == 1)
		{
			DrawStretchedFrame(pointspritebatch, HUDSheet, Offset, VerticalScale);
		}
		else
		{
			DrawTiledFrame(VerticalScale, verticalScaleMultiplierOverrideForTopAndBottom, pointspritebatch, HUDSheet, Offset);
		}
	}

	private void DrawStretchedFrame(SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset, float VerticalScale)
	{
		float num = (float)TopLeftCorner.Width * scale;
		float num2 = Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (!Orientation.IsLandscape)
		{
			num2 = 1f;
		}
		float num3 = 1f;
		if (!Orientation.IsLandscape)
		{
			num3 = Sengine.Portrait_ScreenRatioUpwardsMultiplier.Y;
		}
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + (num - 1f), vLocation.Y), new Vector2(WidthAndHeight.X - num * 2f + 2f, scale * num2), 0f, DrawInToRectangle: true, TopBar, fAlpha, GetColour(), new Vector2(0f, 0f));
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + (num - 1f), vLocation.Y + WidthAndHeight.Y * VerticalScale), new Vector2(WidthAndHeight.X - num * 2f + 2f, scale * num2), 0f, DrawInToRectangle: true, BottomBar, fAlpha, GetColour(), new Vector2(0f, BottomBar.Height));
		if (num * 2f < WidthAndHeight.Y)
		{
			Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X, vLocation.Y + (num - 1f) * VerticalScale), new Vector2(scale * num3, (WidthAndHeight.Y - num * 2f + 2f) * VerticalScale), 0f, DrawInToRectangle: true, LeftBar, fAlpha, GetColour(), new Vector2(0f, 0f));
			Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + WidthAndHeight.X, vLocation.Y + (num - 1f) * VerticalScale), new Vector2(scale * num3, (WidthAndHeight.Y - num * 2f + 2f) * VerticalScale), 0f, DrawInToRectangle: true, RightBar, fAlpha, GetColour(), new Vector2(RightBar.Width, 0f));
		}
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + WidthAndHeight.X, vLocation.Y), new Vector2(scale * num3, scale * num2), 0f, DrawInToRectangle: true, TopRightCorner, fAlpha, GetColour(), new Vector2(TopRightCorner.Width, 0f));
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X, vLocation.Y + WidthAndHeight.Y * VerticalScale), new Vector2(scale * num3, scale * num2), 0f, DrawInToRectangle: true, BottomLeftCorner, fAlpha, GetColour(), new Vector2(0f, BottomLeftCorner.Height));
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + WidthAndHeight.X, vLocation.Y + WidthAndHeight.Y * VerticalScale), new Vector2(scale * num3, scale * num2), 0f, DrawInToRectangle: true, BottomRightCorner, fAlpha, GetColour(), new Vector2(BottomRightCorner.Width, BottomRightCorner.Height));
		Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X, vLocation.Y), new Vector2(scale * num3, scale * num2), 0f, DrawInToRectangle: true, TopLeftCorner, fAlpha, GetColour(), Vector2.Zero);
		if (IsSpeechBubble)
		{
			if (SpeechBubblePointsLeft)
			{
				Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + (float)BottomLeftCorner.Width * scale, vLocation.Y + WidthAndHeight.Y * VerticalScale), new Vector2(scale, scale * num2), 0f, DrawInToRectangle: true, SpeechPointerLeft, fAlpha, GetColour(), new Vector2(0f, 1f));
			}
			else
			{
				Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + WidthAndHeight.X - (float)(BottomRightCorner.Width + SpeechPointerRight.Width) * scale, vLocation.Y + WidthAndHeight.Y * VerticalScale), new Vector2(scale, scale * num2), 0f, DrawInToRectangle: true, SpeechPointerRight, fAlpha, GetColour(), new Vector2(0f, 1f));
			}
		}
	}

	private void DrawTiledFrame(float VerticalScale, float VerticalScaleMultiplierOverrideForTopAndBottom, SpriteBatch pointspritebatch, Texture2D HUDSheet, Vector2 Offset)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		int num4 = 0;
		for (; num2 < WidthAndHeight.Y * VerticalScale; num2 += (float)TopLeftCorner.Height * scale * VerticalScale)
		{
			num3 = 0;
			num = 0f;
			while (num < WidthAndHeight.X)
			{
				bool flag = false;
				Rectangle drawThisRectangle = LeftBar;
				bool flag2 = false;
				bool flag3 = false;
				if (num2 == 0f)
				{
					flag3 = true;
					drawThisRectangle = ((num + (float)TopLeftCorner.Width * scale >= WidthAndHeight.X) ? TopRightCorner : ((!(num > 0f)) ? TopLeftCorner : TopBar));
				}
				else if (num2 + (float)TopLeftCorner.Height * scale * VerticalScale >= WidthAndHeight.Y * VerticalScale)
				{
					flag2 = true;
					flag3 = true;
					drawThisRectangle = ((num + (float)TopLeftCorner.Width * scale >= WidthAndHeight.X) ? BottomRightCorner : ((!(num > 0f)) ? BottomLeftCorner : BottomBar));
				}
				else if (num == 0f)
				{
					drawThisRectangle = LeftBar;
				}
				else if (num + (float)TopLeftCorner.Width * scale >= WidthAndHeight.X)
				{
					drawThisRectangle = RightBar;
				}
				else
				{
					flag = true;
				}
				if (!flag)
				{
					float y = scale * VerticalScale;
					if (flag3)
					{
						y = VerticalScaleMultiplierOverrideForTopAndBottom * scale;
					}
					if (!flag2)
					{
						Draw(pointspritebatch, HUDSheet, Offset + new Vector2(vLocation.X + (float)(num3 * TopLeftCorner.Width) * scale, vLocation.Y + num2), new Vector2(scale, y), 0f, drawThisRectangle, fAlpha, GetColour());
					}
					else
					{
						Draw(ThisDrawOrigin: new Vector2(DrawOrigin.X, 16f), spritebatch: pointspritebatch, SpriteToDraw: HUDSheet, Location: Offset + new Vector2(vLocation.X + (float)(num3 * TopLeftCorner.Width) * scale, vLocation.Y + VerticalScale * WidthAndHeight.Y), Scale: new Vector2(scale, y), DrawRotation: 0f, DrawInToRectangle: true, DrawThisRectangle: drawThisRectangle, Alpha: fAlpha, MyColour: GetColour());
					}
				}
				num += (float)TopLeftCorner.Width * scale;
				num3++;
			}
			num4++;
		}
	}
}

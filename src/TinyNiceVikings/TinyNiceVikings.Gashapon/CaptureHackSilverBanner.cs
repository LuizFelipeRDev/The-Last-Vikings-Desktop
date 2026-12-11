using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Gashapon;

/// <summary>
/// Desktop offline extra: a dark strip under the three reward slots that shows the
/// HackSilver earned for capturing a city for the first time.
/// </summary>
internal class CaptureHackSilverBanner
{
	private const float BannerWidth = 190f;

	private const float BannerHeight = 30f;

	private const float DistanceBelowFrame = 158f;

	private const float IconOffsetX = -71f;

	private const float LabelOffsetX = 14f;

	private const float LabelScale = 2f;

	private const float MaxLabelWidth = 120f;

	private readonly GameObject backdrop;

	private readonly HackSilver hacksilver;

	private readonly GameObject label;

	private readonly string labelText;

	private readonly float labelScale;

	public CaptureHackSilverBanner(int hackSilver)
	{
		backdrop = new GameObject();
		backdrop.DrawRect = Game1.WHitePixelRect;
		backdrop.SetDrawOriginToCentre();
		backdrop.SetAllColours(0f, 0f, 0f);
		backdrop.SetAlpha(AlphaTargetOnly: false, 0f, 0.72f, 0.72f);
		hacksilver = new HackSilver(2.2f);
		hacksilver.vLocation = new Vector2(IconOffsetX, 0f);
		hacksilver.SetAlpha(0.95f);
		label = new GameObject();
		label.SetAllColours(ColourData.BrightGoldTextColour);
		label.SetAlpha(0.95f);
		labelText = "+" + hackSilver + " " + Localization.GetText(414);
		labelScale = LabelScale;
		Vector2 textSize = SpringFontUtil.MeasureString(labelText, AssetContainer.PixelFont);
		if (textSize.X * LabelScale > MaxLabelWidth)
		{
			labelScale = MaxLabelWidth / textSize.X;
		}
	}

	public void Update(float DeltaTime)
	{
		hacksilver.UpdateHackSilver(DeltaTime);
	}

	public void Draw(SpriteBatch pointspritebatch, Vector2 FrameCentre)
	{
		Vector2 bannerCentre = FrameCentre + new Vector2(0f, DistanceBelowFrame);
		backdrop.Draw(pointspritebatch, AssetContainer.SpriteSheet, bannerCentre, new Vector2(BannerWidth, BannerHeight));
		hacksilver.DrawHackSilver(pointspritebatch, bannerCentre);
		TextFunctions.DrawJustifiedText(labelText, labelScale, bannerCentre + new Vector2(LabelOffsetX, 1f), label.GetColour(), label.fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;

namespace TinyNiceVikings.IntroCutScene;

internal class ShotSubTitles
{
	public ParagraphTeletext paragraph;

	private Vector2 TextLoc;

	public ShotSubTitles(CurrentShot currentshot)
	{
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		string paragraphString = " ";
		if (currentshot == CurrentShot.One)
		{
			paragraphString = Localization.GetText(733);
		}
		if (currentshot == CurrentShot.Two)
		{
			paragraphString = Localization.GetText(734);
		}
		switch (currentshot)
		{
		case CurrentShot.Three:
			paragraphString = Localization.GetText(735);
			break;
		case CurrentShot.Four:
			paragraphString = Localization.GetText(736);
			break;
		}
		float num = 3f;
		TextLoc = new Vector2(512f, 570f + 110f * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y);
		string text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, num * Sengine.UltraWideSreenDownardsMultiplier, paragraphString, text, drawWithFrame: false);
		float num2 = TextLoc.Y + paragraph.GetHeightOfParagraph() - 768f;
		if (num2 > 10f)
		{
			paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, num * Sengine.UltraWideSreenDownardsMultiplier, paragraphString, text + "XXXXXXX", drawWithFrame: false);
		}
		paragraph.AutoCompleteParagraph();
	}

	public void UpdateShotSubTitles()
	{
	}

	public void DrawShotSubTitles(SpriteBatch pointspritebatch)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, TextLoc, CenterJustify: true);
	}
}

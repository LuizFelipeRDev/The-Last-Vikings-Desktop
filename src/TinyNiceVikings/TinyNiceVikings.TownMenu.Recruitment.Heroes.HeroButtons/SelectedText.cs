using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroButtons;

internal class SelectedText
{
	private ParagraphTeletext TextField;

	public SelectedText()
	{
		float newTextSize = GameFlags.GetNewTextSize();
		TextField = new ParagraphTeletext(DrawWithaFrame: false);
		TextField.SetUpParagraph(new Vector2(10f, 0f), 0f, AssetContainer.RevisedPixelFont, newTextSize, Localization.GetText(2744), "XXXXXXXXXXXXXXXX", drawWithFrame: false);
		TextField.linemaker.OverwriteLineSpace(8f);
		TextField.linemaker.SetAllColours(ColourData.GreyBrownTextColour * 0.5f);
		TextField.AutoCompleteParagraph();
	}

	public float GetHeight()
	{
		return TextField.linemaker.calculatTotalHeight();
	}

	public void DrawSelectedText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextField.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset);
	}
}

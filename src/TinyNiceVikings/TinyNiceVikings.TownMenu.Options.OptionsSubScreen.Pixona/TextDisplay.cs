using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

internal class TextDisplay
{
	public ParagraphTeletext paragraph;

	private Vector2 VerticalOffset;

	public TextDisplay(string StringToDraw)
	{
		VerticalOffset = new Vector2(0f, -160f);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(new Vector2(0f, 0f), 0f, AssetContainer.RevisedPixelFont, 4f, StringToDraw, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.linemaker.scale = 4f;
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void AutoCompleteParagraph()
	{
		if (!paragraph.ParagraphIsComplete)
		{
			paragraph.linemaker.UpdateLineMaker(10f);
		}
	}

	public void UpdateTextDisplay(float DeltaTime)
	{
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawTextDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + VerticalOffset, CenterJustify: true);
	}
}

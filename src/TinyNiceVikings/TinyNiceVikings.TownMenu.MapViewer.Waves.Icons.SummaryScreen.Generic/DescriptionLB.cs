using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class DescriptionLB
{
	public ParagraphTeletext paragraph;

	public Vector2 Pos;

	public DescriptionLB(string TextToWrite)
	{
		Pos = new Vector2(0f, 200f);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, TextToWrite, "XXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
	}

	public void Darken()
	{
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour * 0.5f);
	}

	public void UpdateDescription(float DeltaTime)
	{
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawDescription(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + Pos, CenterJustify: true);
	}
}

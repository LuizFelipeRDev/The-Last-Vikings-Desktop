using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconPopUpDescription
{
	public ParagraphTeletext paragraph;

	public IconPopUpDescription(string StringToWrite, Vector2 TopLeft)
	{
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(TopLeft, 0f, AssetContainer.GameFont, 3f, StringToWrite, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void UpdateIconPopUpDescription()
	{
	}

	public void DRawIconPopUpDescription(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.PixelFont, pointspritebatch, Offset, CenterJustify: true);
	}
}

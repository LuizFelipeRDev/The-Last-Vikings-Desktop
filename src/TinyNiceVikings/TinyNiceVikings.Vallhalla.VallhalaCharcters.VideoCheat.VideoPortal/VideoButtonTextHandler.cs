using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

internal class VideoButtonTextHandler
{
	private ParagraphTeletext paragraph;

	public VideoButtonTextHandler()
	{
		string text = Localization.GetText(2255);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(new Vector2(0f, 0f), 0f, AssetContainer.PixelFont, 3f, text, "XXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void UpdateVideoButtonTextHandler(float DeltaTime)
	{
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawVideoButtonTextHandler(Vector2 LocationOfPortal, SpriteBatch pointspritebatch)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.PixelFont, pointspritebatch, LocationOfPortal, CenterJustify: true);
	}
}

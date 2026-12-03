using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Adverrtising.StaminaRewardScreen;

internal class StaminaDescrioptionPargaraph
{
	public ParagraphTeletext paragraph;

	public Vector2 Pos;

	public StaminaDescrioptionPargaraph(int StaminaGiven, int AmmountToGoveWithoutCap)
	{
		string text = Localization.GetText(52);
		string text2 = Localization.GetText(53);
		string text3 = Localization.GetText(54);
		string paragraphString = ((StaminaGiven != AmmountToGoveWithoutCap) ? (text + text3 + StaminaGiven + text2) : (text + StaminaGiven + text2));
		Pos = new Vector2(512f, 200f);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextScaleFour, paragraphString, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdateStaminaDescrioptionPargaraph(float DeltaTime)
	{
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawStaminaDescrioptionPargaraph(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + Pos, CenterJustify: true);
	}
}

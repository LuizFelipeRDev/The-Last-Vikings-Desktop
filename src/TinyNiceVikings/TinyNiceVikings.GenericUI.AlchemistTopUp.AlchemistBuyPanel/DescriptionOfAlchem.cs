using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistBuyPanel;

internal class DescriptionOfAlchem
{
	private ParagraphTeletext paragraph;

	public DescriptionOfAlchem(bool CanAfford)
	{
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		string text = " ";
		text = ((AlchemistTopUpButton.acdc.spendloc == LocationOfSpend.BoatSeat) ? ((!CanAfford) ? Localization.GetText(451) : string.Format(Localization.GetText(449), AlchemistTopUpButton.acdc.GetHCS())) : ((AlchemistTopUpButton.acdc.spendloc == LocationOfSpend.NewBoat) ? ((!CanAfford) ? Localization.GetText(454) : string.Format(Localization.GetText(452), AlchemistTopUpButton.acdc.GetHCS())) : ((!CanAfford) ? Localization.GetText(457) : string.Format(Localization.GetText(455), AlchemistTopUpButton.acdc.GetHCS()))));
		paragraph.SetUpParagraph(new Vector2(0f, 80f), 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextScaleFour, text, "XXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
	}

	public void UpdateDescriptionOfAlchem()
	{
	}

	public void DrawDescriptionOfAlchem(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
	}
}

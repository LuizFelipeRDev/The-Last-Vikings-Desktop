using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class IAPInfo
{
	public ParagraphTeletext paragraph_IAPDescription;

	public ParagraphTeletext paragraph_IAPDescription_HEADING;

	public IAPInfo(HEROTYPE herotype, Player player, int Rank)
	{
		string text = "";
		if (Rank > 0)
		{
			text = string.Format(Localization.GetText(2161), Rank);
		}
		text += Localization.GetText(2162);
		if (player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			text = Localization.GetText(2163);
		}
		paragraph_IAPDescription = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph_IAPDescription.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, text, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph_IAPDescription.AutoCompleteParagraph();
		paragraph_IAPDescription.linemaker.SetAllColours(ColourData.DarkerGoldTextColour);
		paragraph_IAPDescription.linemaker.scale = AssetContainer.TextBoxTextSize;
		paragraph_IAPDescription_HEADING = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph_IAPDescription_HEADING.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, Localization.GetText(2164), "XXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph_IAPDescription_HEADING.AutoCompleteParagraph();
		paragraph_IAPDescription_HEADING.linemaker.SetAllColours(ColourData.GoldTextColour);
		paragraph_IAPDescription_HEADING.linemaker.scale = AssetContainer.TextScaleFour;
	}

	public void DrawIAPInfo(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += 512f;
		Offset.Y += 550f;
		paragraph_IAPDescription_HEADING.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
		Offset.Y += 40f;
		paragraph_IAPDescription.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
	}
}

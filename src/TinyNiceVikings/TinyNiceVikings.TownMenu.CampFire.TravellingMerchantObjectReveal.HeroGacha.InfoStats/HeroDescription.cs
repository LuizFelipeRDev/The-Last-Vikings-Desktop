using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class HeroDescription
{
	public ParagraphTeletext paragraphHeading;

	public ParagraphTeletext paragraph;

	public HeroDescription(HEROTYPE herotype, Player player)
	{
		HeroInfoPack heroInfo = HeroData.GetHeroInfo(herotype);
		string text = "";
		for (int i = 0; i < heroInfo.heroskills.Count; i++)
		{
			text += HeroSpecials_Descriptions.GetHEROSKILLToHeading(heroInfo.heroskills[i].heroskill);
			text += "~";
		}
		if (heroInfo.heroskills.Count == 0)
		{
			text += HeroSpecials_Descriptions.GetHEROSKILLToHeading(HEROSKILL.None);
		}
		text = text.ToUpper();
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, text, "XXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.DarkerGoldTextColour);
		paragraph.linemaker.scale = AssetContainer.TextScaleFour;
		paragraphHeading = new ParagraphTeletext(DrawWithaFrame: false);
		paragraphHeading.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, Localization.GetText(2761) + ":~", "XXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraphHeading.AutoCompleteParagraph();
		paragraphHeading.linemaker.SetAllColours(ColourData.GoldTextColour);
		paragraphHeading.linemaker.scale = AssetContainer.TextScaleFour;
	}

	public void UpdateHeroDescription()
	{
	}

	public void DrawHeroDescription(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X += 670f;
		Offset.Y += 220f + 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		paragraphHeading.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
		Offset.Y += 40f;
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
	}
}

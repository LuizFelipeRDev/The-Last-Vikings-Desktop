using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.LB_PowerUnlocked;

internal class ParagraphForNewSkill
{
	private ParagraphTeletext paragraph;

	public ParagraphForNewSkill(HeroSkillPrimaryType skill)
	{
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		string paragraphString = " ";
		switch (skill)
		{
		case HeroSkillPrimaryType.Critical:
			paragraphString = Localization.GetText(1533);
			break;
		case HeroSkillPrimaryType.Evade:
			paragraphString = Localization.GetText(1534);
			break;
		case HeroSkillPrimaryType.SpeedUpBar:
			paragraphString = Localization.GetText(1535);
			break;
		}
		paragraph.SetUpParagraph(new Vector2(0f, 80f), 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextScaleFour, paragraphString, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
	}

	public void DrawParagraphForNewSkill(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset.X = 512f;
		Offset.Y += 200f;
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset, CenterJustify: true);
	}
}

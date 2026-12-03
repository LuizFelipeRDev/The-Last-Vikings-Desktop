using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView.HeroTextBits;

internal class HeroSpecials
{
	private ParagraphTeletext HeroDescription;

	public float Height;

	private bool Active;

	public HeroSpecials(HEROTYPE herotype, Player player, float BaseY)
	{
		float newTextSize = GameFlags.GetNewTextSize();
		string paragraphString = "";
		Vector2 topLeft = new Vector2(10f, 0f);
		if (herotype == HEROTYPE.None)
		{
			Height = 0f;
			Active = false;
		}
		else
		{
			Active = true;
			if (player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound && player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.FoundWaitingForTransfer)
			{
				string heroSpecialsDescription = HeroSpecials_Descriptions.GetHeroSpecialsDescription(HeroData.GetHeroInfo(herotype), player, (int)herotype);
				paragraphString = ((player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.FoundAndDead && player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.WaitingForReincarnationAfterRefinding) ? heroSpecialsDescription : heroSpecialsDescription);
			}
			else
			{
				paragraphString = "??";
			}
		}
		if (Active)
		{
			HeroDescription = new ParagraphTeletext(DrawWithaFrame: false);
			string text = "XXXXXXXXXXXXX";
			Vector2 vector = SpringFontUtil.MeasureString(text, AssetContainer.RevisedPixelFont);
			vector *= newTextSize;
			if (vector.X > 60f)
			{
				text = "XXXXXXXXXXX";
			}
			HeroDescription.SetUpParagraph(topLeft, 0f, AssetContainer.RevisedPixelFont, newTextSize, paragraphString, text, drawWithFrame: false);
			HeroDescription.linemaker.SetAllColours(ColourData.GreyBrownTextColour * 0.5f);
			HeroDescription.linemaker.OverwriteLineSpace(8f);
			Height = (float)HeroDescription.Numberoflines * vector.Y + 5f;
		}
	}

	public void UpdateHeroSpecials(float DeltaTime)
	{
		if (Active)
		{
			HeroDescription.UpdateParagraphTeleText(DeltaTime * 3f);
		}
	}

	public Vector2 GetHeight()
	{
		if (HeroDescription != null)
		{
			return new Vector2(0f, HeroDescription.GetHeightOfParagraph());
		}
		return Vector2.Zero;
	}

	public void DrawHeroSpecials(Vector2 Offset, SpriteBatch pointsoritebatch)
	{
		if (Active)
		{
			HeroDescription.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointsoritebatch, Offset);
		}
	}
}

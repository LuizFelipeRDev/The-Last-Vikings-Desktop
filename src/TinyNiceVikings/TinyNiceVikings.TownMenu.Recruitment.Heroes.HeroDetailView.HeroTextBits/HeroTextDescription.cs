using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView.HeroTextBits;

internal class HeroTextDescription
{
	private ParagraphTeletext HeroDescription;

	public float Height;

	public HeroTextDescription(HEROTYPE herotype, Player player, float BaseY)
	{
		string text = "";
		float newTextSize = GameFlags.GetNewTextSize();
		Vector2 topLeft = new Vector2(10f, BaseY - 400f * Sengine.ScreenRatioUpwardsMultiplier.Y)
		{
			Y = 0f
		};
		text = ((herotype == HEROTYPE.None) ? Localization.GetText(1578) : ((player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() == HeroCollectedState.Found_And_Alive) ? HeroDescriptions.GetHeroDescriotion(herotype) : ((player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.FoundAndDead && player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.WaitingForReincarnationAfterRefinding) ? DeadHeroData.GetUndiscoveredHeroString(herotype) : DeadHeroData.GetDeatHearoString(herotype))));
		string text2 = "XXXXXXXXXXXX";
		Vector2 vector = SpringFontUtil.MeasureString(text2, AssetContainer.RevisedPixelFont);
		vector *= newTextSize;
		if (vector.X > 60f)
		{
			text2 = "XXXXXXXXXXX";
		}
		HeroDescription = new ParagraphTeletext(DrawWithaFrame: false);
		HeroDescription.SetUpParagraph(topLeft, 0f, AssetContainer.RevisedPixelFont, newTextSize, text, text2, drawWithFrame: false);
		HeroDescription.linemaker.SetAllColours(ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
		Height = (float)HeroDescription.Numberoflines * (vector.Y + 8f) + 5f;
		Height += topLeft.Y;
		HeroDescription.linemaker.OverwriteLineSpace(8f);
	}

	public void UpdateHeroTextDescription(float DeltaTime)
	{
		HeroDescription.UpdateParagraphTeleText(DeltaTime * 3f);
	}

	public Vector2 GetHeight()
	{
		if (HeroDescription != null)
		{
			return new Vector2(0f, HeroDescription.GetHeightOfParagraph());
		}
		return Vector2.Zero;
	}

	public void DrawHeroTextDescription(Vector2 Offset, SpriteBatch pointsoritebatch)
	{
		HeroDescription.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointsoritebatch, Offset);
	}
}

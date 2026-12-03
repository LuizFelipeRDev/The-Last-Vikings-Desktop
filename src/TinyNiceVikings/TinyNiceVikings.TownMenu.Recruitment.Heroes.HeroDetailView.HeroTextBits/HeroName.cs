using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView.HeroTextBits;

internal class HeroName
{
	private ParagraphTeletext HeroDescription;

	public float Height;

	private bool Active;

	public HeroName(HEROTYPE herotype, Player player, float BaseY)
	{
		float newTextSize = GameFlags.GetNewTextSize();
		string paragraphString = "";
		Vector2 vector = new Vector2(10f, BaseY - 400f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
		if (herotype == HEROTYPE.None)
		{
			Height = 0f;
			Active = false;
		}
		else
		{
			Active = true;
			paragraphString = ((player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.Found_And_Alive && player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.FoundAndDead && player.herostatusinfo.herostatuses[(int)herotype].Getherocollectedstatus() != HeroCollectedState.WaitingForReincarnationAfterRefinding) ? "????" : HeroNames.GetHeroTypeToString(herotype));
		}
		if (Active)
		{
			string text = "XXXXXXXXXXXX";
			Vector2 vector2 = SpringFontUtil.MeasureString(text, AssetContainer.RevisedPixelFont);
			vector2 *= AssetContainer.TextBoxTextSize;
			if (vector2.X > 60f)
			{
				text = "XXXXXXXXXXX";
			}
			HeroDescription = new ParagraphTeletext(DrawWithaFrame: false);
			HeroDescription.SetUpParagraph(new Vector2(vector.X, 0f), 0f, AssetContainer.PixelFont, newTextSize, paragraphString, text, drawWithFrame: false);
			HeroDescription.linemaker.SetAllColours(ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
			HeroDescription.linemaker.OverwriteLineSpace(8f);
			Height = (float)HeroDescription.Numberoflines * vector2.Y + 5f;
		}
	}

	public void UpdateHeroNames(float DeltaTime)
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

	public void DrawHeroName(Vector2 Offset, SpriteBatch pointsoritebatch, Vector2 DragOffset, Vector2 ExtraHeightOffset)
	{
		if (Active)
		{
			HeroDescription.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointsoritebatch, DragOffset + new Vector2(Offset.X, 0f) + ExtraHeightOffset);
		}
	}
}

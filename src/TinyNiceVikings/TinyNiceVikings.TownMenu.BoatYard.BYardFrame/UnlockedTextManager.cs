using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame;

internal class UnlockedTextManager
{
	public ParagraphTeletext paragraph;

	public UnlockedTextManager(Player player, bool IsForAllBoatsUnlocked = false)
	{
		Vector2 vector = new Vector2(512f, 200f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		string paragraphString = Localization.GetText(2176);
		if (IsForAllBoatsUnlocked)
		{
			paragraphString = ((Game1.Rnd.Next(0, 5) != 0) ? Localization.GetText(2178) : Localization.GetText(2177));
		}
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, paragraphString, "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
	}

	public void DrawParagraphTeletext(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + new Vector2(512f, 200f), CenterJustify: true);
	}
}

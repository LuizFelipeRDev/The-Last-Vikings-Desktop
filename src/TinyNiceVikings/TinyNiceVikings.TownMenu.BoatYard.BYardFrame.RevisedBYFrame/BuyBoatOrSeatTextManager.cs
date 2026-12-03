using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using SEngine.Text;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

internal class BuyBoatOrSeatTextManager
{
	public ParagraphTeletext paragraph;

	private Vector2 Pos;

	private GameObject BackFrame;

	public BuyBoatOrSeatTextManager(Player player, SetOrBoatChecker seatorboatcost, Vector2 FrameTop)
	{
		Pos = new Vector2(382f, FrameTop.Y + 205f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		Pos.Y += 31f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		string text = Localization.GetText(2174);
		if (!seatorboatcost.CurrentBoatAtMaxSeats)
		{
			text = Localization.GetText(2175);
		}
		paragraph.SetUpParagraph(Vector2.Zero, 0f, AssetContainer.RevisedPixelFont, AssetContainer.TextBoxTextSize, text, "XXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
		paragraph.AutoCompleteParagraph();
		paragraph.linemaker.SetAllColours(ColourData.GoldTextColour);
		BackFrame = new GameObject();
		BackFrame.DrawRect = Game1.WHitePixelRect;
		BackFrame.SetAllColours(0.23529412f, 0.19215687f, 14f / 85f);
		BackFrame.SetDrawOriginToCentre();
		BackFrame.vLocation = Pos;
		BackFrame.vLocation.Y += 25f;
	}

	public void DrawBuyBoatOrSeatTextManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		BackFrame.Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, new Vector2(350f, 100f));
		paragraph.DrawParagraphTeletext(AssetContainer.RevisedPixelFont, pointspritebatch, Offset + Pos, CenterJustify: true);
	}
}

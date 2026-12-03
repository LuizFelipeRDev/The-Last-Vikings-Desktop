using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.CloudSave.SaveComparison.PlayerInfoPieces;

internal class DaysCheckedIn : GameObject
{
	private string Text;

	private string TextTwo;

	private string TextThree;

	private string Heading;

	public DaysCheckedIn(Player player, bool IsLeft_LocalSave)
	{
		Heading = Localization.GetText(1737);
		if (IsLeft_LocalSave)
		{
			Heading = Localization.GetText(1738);
		}
		Text = Localization.GetText(1739) + player.checkInSystem.TotalUniqueDaysCheckedIn;
		TextTwo = Localization.GetText(1740) + player.stats.TotalRaidsAttempted;
		TextThree = Localization.GetText(1741) + player.stats.LandBattlesWon;
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextBoxTextSize;
		vLocation.X = 45f;
	}

	public void DrawDaysCheckedIn(ref Vector2 Offset, SpriteBatch pointspritebatch)
	{
		float num = 30f;
		Offset.Y += 15f;
		TextFunctions.DrawTextWithDropShadow(Heading, AssetContainer.TextScaleFour, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += 45f;
		TextFunctions.DrawTextWithDropShadow(Text, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += num;
		TextFunctions.DrawTextWithDropShadow(TextTwo, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += num;
		TextFunctions.DrawTextWithDropShadow(TextThree, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		Offset.Y += num;
	}
}

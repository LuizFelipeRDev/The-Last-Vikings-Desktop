using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class YourCode
{
	private string YourCodeAsAString;

	private Vector2 YourCodeBGSCale;

	private GameObject YourCodeBG;

	private GameObject YourCoideTextObj;

	public YourCode(Player player)
	{
		bool HasThisID = false;
		YourCodeAsAString = Localization.GetText(1663) + player.socialData.GetThisUID(SocialType.FriendCode, out HasThisID);
		if (!HasThisID)
		{
			YourCodeAsAString = Localization.GetText(1664);
		}
		Vector2 vector = SpringFontUtil.MeasureString(YourCodeAsAString, AssetContainer.RevisedPixelFont);
		vector *= AssetContainer.TextScaleFour;
		YourCodeBG = new GameObject();
		YourCodeBG.DrawRect = Game1.WHitePixelRect;
		YourCodeBG.SetAllColours(0f, 0f, 0f);
		YourCodeBG.SetDrawOriginToCentre();
		YourCodeBG.SetAlpha(0.8f);
		YourCodeBGSCale = new Vector2(vector.X + 40f, vector.Y + 10f);
		YourCodeBG.vLocation = new Vector2(512f, 140f);
		YourCoideTextObj = new GameObject();
		YourCoideTextObj.SetAllColours(ColourData.GoldTextColour);
		YourCoideTextObj.vLocation.Y += 3f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		YourCoideTextObj.scale = AssetContainer.TextScaleFour;
	}

	public void UpdateYourCode()
	{
	}

	public void DrawYourCode(SpriteBatch pointspritebatch, Vector2 LateralOffset)
	{
		YourCodeBG.Draw(pointspritebatch, AssetContainer.SpriteSheet, LateralOffset, YourCodeBGSCale);
		TextFunctions.DrawJustifiedText(YourCodeAsAString, YourCoideTextObj.scale, YourCoideTextObj.vLocation + YourCodeBG.vLocation + LateralOffset, YourCoideTextObj.GetColour(), YourCoideTextObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

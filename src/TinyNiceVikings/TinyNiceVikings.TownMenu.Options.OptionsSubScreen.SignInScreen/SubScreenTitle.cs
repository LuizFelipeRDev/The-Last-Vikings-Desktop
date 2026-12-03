using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

internal class SubScreenTitle : GameObject
{
	private string Text;

	public SubScreenTitle(SignInSCreenState signinscreenstate)
	{
		scale = AssetContainer.TextScaleFour;
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(20f, 40f);
		Text = " ";
		switch (signinscreenstate)
		{
		case SignInSCreenState.FaceBook:
			Text = Localization.GetText(1628);
			break;
		case SignInSCreenState.FriendCode:
			Text = Localization.GetText(1629);
			break;
		case SignInSCreenState.GPGS_GAmeCentre:
			Text = Localization.GetText(1630);
			break;
		case SignInSCreenState.ManageFriends:
			Text = Localization.GetText(1631);
			break;
		case SignInSCreenState.EditName:
			Text = Localization.GetText(1640);
			break;
		case SignInSCreenState.ManageData:
			Text = Localization.GetText(1633);
			break;
		case SignInSCreenState.Leaderboards:
		case SignInSCreenState.Achievements:
			break;
		}
	}

	public void UpdateSubScreenTitle()
	{
	}

	public void DrawSubScreenTitle(Vector2 LateralOffset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawTextWithDropShadow(Text, scale, vLocation + LateralOffset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}

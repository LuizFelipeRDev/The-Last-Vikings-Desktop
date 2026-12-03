using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.SubScreenIcons;

internal class SubScreenIconText : GameObject
{
	private string SignInStatus;

	public SubScreenIconText(bool IsSignedIn, SignInSCreenState signintype)
	{
		if (IsSignedIn)
		{
			SetAllColours(ColourData.GoldTextColour);
		}
		else
		{
			SetAllColours(ColourData.MainRed);
		}
		switch (signintype)
		{
		case SignInSCreenState.FaceBook:
			if (IsSignedIn)
			{
				SignInStatus = Localization.GetText(1636);
			}
			else
			{
				SignInStatus = Localization.GetText(1637);
			}
			break;
		case SignInSCreenState.GPGS_GAmeCentre:
			if (IsSignedIn)
			{
				SignInStatus = Localization.GetText(1636);
			}
			else
			{
				SignInStatus = Localization.GetText(1637);
			}
			break;
		case SignInSCreenState.FriendCode:
			SignInStatus = Localization.GetText(1638);
			break;
		case SignInSCreenState.ManageFriends:
			SignInStatus = Localization.GetText(1639);
			break;
		case SignInSCreenState.EditName:
			SignInStatus = Localization.GetText(1640);
			break;
		case SignInSCreenState.Leaderboards:
			SignInStatus = Localization.GetText(1641);
			break;
		case SignInSCreenState.ManageData:
			SignInStatus = Localization.GetText(1633);
			break;
		}
		SignInStatus = SignInStatus.ToUpper();
		vLocation.Y = -60f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		scale = AssetContainer.TextScaleTwo;
	}

	public void UpdateSubScreenIconText()
	{
	}

	public void DrawSubScreenIconText(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(SignInStatus, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using SpringSocial;
using TinyNiceVikings.Game.GameUI.Distance;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.SubScreenIcons;

internal class SocialButton : GameObject
{
	public SignInSCreenState SignInSCreenType;

	private FaceBookIcon facebokicon;

	private SubScreenIconText subscreentext;

	private FriendCodeIcon friendcodeicon;

	private ViewFriendsIcon allFriendsicon;

	private PixonaIcon ChangeNameButton;

	private GameCentre_GPGSIcon gcIcon;

	private EventDataIcon eventdataicon;

	private bool IsSuperBlocked_NoDrawNoClick;

	private bool TempBlock;

	private bool GCIsignedIn;

	public SocialButton(int Index, SignInSCreenState signintype, Player player, bool TempOverrideForHasThisID = false)
	{
		float num = 0.3f;
		SignInSCreenType = signintype;
		bool HasThisID = false;
		float num2 = 200f;
		float num3 = 512f - num2 * 1.5f;
		vLocation.Y = 250f * Sengine.ScreenRationReductionMultiplier.Y;
		switch (signintype)
		{
		case SignInSCreenState.FaceBook:
			vLocation.X = num3;
			facebokicon = new FaceBookIcon(IsBig: true);
			facebokicon.vLocation = vLocation;
			facebokicon.scale = 3f;
			player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
			if (!HasThisID)
			{
				facebokicon.SetAllColours(num, num, num);
			}
			break;
		case SignInSCreenState.GPGS_GAmeCentre:
		{
			vLocation.X = num3 + num2;
			gcIcon = new GameCentre_GPGSIcon();
			gcIcon.scale = 3f;
			SocialType socialManager_SocialType_DeprecateToSocialType = SocialPair.GetSocialManager_SocialType_DeprecateToSocialType(SocialManager_SocialType_Deprecate.GooglePlayServices);
			player.socialData.GetThisUID(socialManager_SocialType_DeprecateToSocialType, out HasThisID);
			if (!HasThisID && !TempOverrideForHasThisID)
			{
				gcIcon.SetAllColours(num, num, num);
			}
			if (SpringCenterManager.Instance().IsSignedIn())
			{
				HasThisID = true;
				GCIsignedIn = true;
			}
			GCIsignedIn = false;
			break;
		}
		case SignInSCreenState.FriendCode:
			if (!player.socialData.HasPixonaID)
			{
				IsSuperBlocked_NoDrawNoClick = true;
			}
			vLocation.X = num3 + num2 * 2f;
			if (player.socialData.HasPixonaID)
			{
				HasThisID = true;
			}
			friendcodeicon = new FriendCodeIcon();
			if (!HasThisID)
			{
				friendcodeicon.SetAllColours(num, num, num);
			}
			break;
		case SignInSCreenState.ManageFriends:
			if (!player.socialData.HasPixonaID)
			{
				IsSuperBlocked_NoDrawNoClick = true;
			}
			vLocation.X = num3 + num2 * 3f;
			if (player.friendslist.friends.Count > 0)
			{
				HasThisID = true;
			}
			allFriendsicon = new ViewFriendsIcon();
			if (!HasThisID)
			{
				allFriendsicon.SetAllColours(num, num, num);
			}
			break;
		case SignInSCreenState.EditName:
			if (!player.socialData.HasPixonaID)
			{
				IsSuperBlocked_NoDrawNoClick = true;
			}
			vLocation.X = num3 + num2 * 3f;
			vLocation.Y = 400f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			ChangeNameButton = new PixonaIcon(IsBig: true);
			if (player.socialData.HasPixonaID)
			{
				HasThisID = true;
				break;
			}
			HasThisID = false;
			ChangeNameButton.SetAllColours(num, num, num);
			break;
		case SignInSCreenState.ManageData:
			eventdataicon = new EventDataIcon();
			vLocation.X = num3 + num2 * 2f;
			vLocation.Y = 400f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			break;
		}
		DrawRect = Game1.WHitePixelRect;
		scale = 100f;
		SetDrawOriginToCentre();
		subscreentext = new SubScreenIconText(HasThisID, signintype);
	}

	public bool UpdateSocialButton(Player player, Vector2 Offset, bool TempBlock)
	{
		bool result = false;
		if (!IsSuperBlocked_NoDrawNoClick && Offset == Vector2.Zero && player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			result = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, scale, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
		}
		if (SignInSCreenType == SignInSCreenState.GPGS_GAmeCentre && !GCIsignedIn && SpringCenterManager.Instance().IsSignedIn() && gcIcon != null)
		{
			gcIcon.SetAllColours(1f, 1f, 1f);
			GCIsignedIn = true;
			subscreentext = new SubScreenIconText(IsSignedIn: true, SignInSCreenType);
		}
		return result;
	}

	public void DrawSocialButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!IsSuperBlocked_NoDrawNoClick)
		{
			if (facebokicon != null)
			{
				facebokicon.DrawFacebookIcon(pointspritebatch, Offset);
			}
			else if (friendcodeicon != null)
			{
				friendcodeicon.DrawFriendCodeIcon(pointspritebatch, vLocation + Offset);
			}
			else if (allFriendsicon != null)
			{
				allFriendsicon.DrawViewFriendsIcon(pointspritebatch, vLocation + Offset);
			}
			else if (gcIcon != null)
			{
				gcIcon.DrawGameCentre_GPGSIcon(pointspritebatch, vLocation + Offset);
			}
			else if (ChangeNameButton != null)
			{
				ChangeNameButton.Draw(pointspritebatch, AssetContainer.UISheet, vLocation + Offset);
			}
			else if (eventdataicon != null)
			{
				eventdataicon.Draw(pointspritebatch, AssetContainer.UISheet, vLocation + Offset);
			}
			else
			{
				Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset);
			}
			subscreentext.DrawSubScreenIconText(pointspritebatch, Offset + vLocation);
		}
	}
}

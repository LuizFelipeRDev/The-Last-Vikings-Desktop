using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using TinyNiceVikings.TownMenu.HeadingsManager;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.EventData;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.DisplayName;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FacBk;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.SubScreenIcons;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.ViewFriends;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

internal class SignInScreenManager
{
	private bool Exiting;

	private SignInButtonManager siginbuttonmanager;

	private LerpHandler_Float MainLerper;

	private Vector2 MainLerp;

	private FriendCodeManager friendcodemanager;

	private GPGS_GCManager gpgsmanager;

	private faceBookManager facebookmanager;

	private ViewFriendsManager viewfriendsmanager;

	private DisplayNameManager displaynamemanager;

	private EventDataManager eventdatamanager;

	private LerpHandler_Float LateralLerper;

	private Vector2 LateralOffset;

	private SignInSCreenState signinscreenstate;

	private SubScreenIconManager subscreeniconbuttns;

	private LerpHandler_Float verticallerper;

	public SignInScreenManager(Player player)
	{
		ScreenHeadingManager.ForceOffScreen = true;
		Exiting = false;
		siginbuttonmanager = new SignInButtonManager();
		MainLerper = new LerpHandler_Float();
		MainLerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		MenuCameraManager.SetCameraForCredits();
		LateralLerper = new LerpHandler_Float();
		subscreeniconbuttns = new SubScreenIconManager(player);
		signinscreenstate = SignInSCreenState.MainScreen;
		verticallerper = new LerpHandler_Float();
		verticallerper.SetLerp(SetStartingSize: true, -700f, 0f, 1f);
		bool HasThisID = false;
		player.socialData.GetThisUID(SocialType.FriendCode, out HasThisID);
		if (!HasThisID && player.socialData.HasPixonaID)
		{
			player.socialData.NeedsToGetFriendCode = true;
		}
	}

	public bool UpdateSignInScreenManager(float DeltaTime, Player player, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		MainLerper.UpdateLerpHandler(DeltaTime);
		MainLerp = new Vector2(MainLerper.Value, 0f);
		LateralLerper.UpdateLerpHandler(DeltaTime);
		LateralOffset = new Vector2(LateralLerper.Value, 0f);
		verticallerper.UpdateLerpHandler(DeltaTime);
		SignInSCreenState signInSCreenState = subscreeniconbuttns.UpdateSubScreenIconManager(player, DeltaTime, MainLerp + LateralOffset);
		if (signInSCreenState != SignInSCreenState.None)
		{
			signinscreenstate = signInSCreenState;
			switch (signInSCreenState)
			{
			case SignInSCreenState.FriendCode:
				friendcodemanager = new FriendCodeManager(player);
				break;
			case SignInSCreenState.FaceBook:
				facebookmanager = new faceBookManager(player);
				break;
			case SignInSCreenState.GPGS_GAmeCentre:
			{
				bool flag = false;
				if (SpringCenterManager.Instance().IsSignedIn() || flag)
				{
					gpgsmanager = new GPGS_GCManager(player);
					break;
				}
				signInSCreenState = (signinscreenstate = SignInSCreenState.None);
				SpringCenterManager.Instance().SignIn();
				player.InitializeSignInToLocalGameCenter();
				break;
			}
			case SignInSCreenState.ManageFriends:
				viewfriendsmanager = new ViewFriendsManager(player);
				break;
			case SignInSCreenState.EditName:
				displaynamemanager = new DisplayNameManager(player);
				break;
			case SignInSCreenState.ManageData:
				eventdatamanager = new EventDataManager();
				break;
			}
			if (signInSCreenState != SignInSCreenState.None)
			{
				LateralLerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			}
		}
		bool flag2 = false;
		if (signinscreenstate == SignInSCreenState.FriendCode)
		{
			flag2 = friendcodemanager.UpdateFriendCodeManager(LateralOffset + MainLerp + new Vector2(1024f, 0f), player, DeltaTime);
		}
		else if (signinscreenstate == SignInSCreenState.FaceBook)
		{
			flag2 = facebookmanager.UpdatefaceBookManager(DeltaTime, player, LateralOffset + MainLerp + new Vector2(1024f, 0f));
		}
		else if (signinscreenstate == SignInSCreenState.GPGS_GAmeCentre)
		{
			flag2 = gpgsmanager.Updatefacegogs_gcManager(DeltaTime, player, LateralOffset + MainLerp + new Vector2(1024f, 0f));
		}
		else if (signinscreenstate == SignInSCreenState.ManageFriends)
		{
			flag2 = viewfriendsmanager.UpdateViewFriendsManager(DeltaTime, player, LateralOffset + MainLerp + new Vector2(1024f, 0f));
		}
		else if (signinscreenstate == SignInSCreenState.EditName)
		{
			flag2 = displaynamemanager.UpdateDisplayNameManager(DeltaTime, player, LateralOffset + MainLerp + new Vector2(1024f, 0f));
		}
		else if (signinscreenstate == SignInSCreenState.ManageData)
		{
			flag2 = eventdatamanager.UpdateEventDataManager(LateralOffset + MainLerp + new Vector2(1024f, 0f), DeltaTime, player);
		}
		else
		{
			StartedExit = siginbuttonmanager.UpdateSignInButtonManager(DeltaTime, player, Exiting);
			if (StartedExit && !Exiting)
			{
				Exiting = true;
				MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
				MainLerper.SetLerp(SetStartingSize: false, 0f, -1224f, 3f);
				verticallerper.SetLerp(SetStartingSize: false, 0f, -700f, 3f);
			}
			if (Exiting && MainLerper.Value < -1024f)
			{
				ScreenHeadingManager.ForceOnScreen = true;
				result = true;
				if (DisplayNameManager.NameWasChanged)
				{
					player.socialData.NeedToRegisterNewDisplayNameWithServer = true;
					DisplayNameManager.NameWasChanged = false;
				}
			}
		}
		if (flag2)
		{
			LateralLerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f, ForceResetSpeed: true);
			subscreeniconbuttns = new SubScreenIconManager(player);
		}
		if (signinscreenstate != SignInSCreenState.None && LateralLerper.TargetValue == 0f && LateralLerper.Value == 0f)
		{
			signinscreenstate = SignInSCreenState.None;
		}
		return result;
	}

	public void DrawSignInScreenManager(SpriteBatch pointspritebatch)
	{
		siginbuttonmanager.DrawSignInButtonManager(pointspritebatch, LateralOffset);
		subscreeniconbuttns.DrawSubScreenIconManager(pointspritebatch, LateralOffset + new Vector2(0f, verticallerper.Value));
		if (signinscreenstate == SignInSCreenState.FriendCode)
		{
			friendcodemanager.DrawFriendCodeManager(LateralOffset + new Vector2(1024f, 0f), pointspritebatch);
		}
		else if (signinscreenstate == SignInSCreenState.FaceBook)
		{
			facebookmanager.DrawfaceBookManager(pointspritebatch, LateralOffset + new Vector2(1024f, 0f));
		}
		else if (signinscreenstate == SignInSCreenState.GPGS_GAmeCentre)
		{
			gpgsmanager.Drawgogs_gcManager(LateralOffset + new Vector2(1024f, 0f), pointspritebatch);
		}
		else if (signinscreenstate == SignInSCreenState.ManageFriends)
		{
			viewfriendsmanager.DrawViewFriendsManager(LateralOffset + new Vector2(1024f, 0f), pointspritebatch);
		}
		else if (signinscreenstate == SignInSCreenState.EditName)
		{
			displaynamemanager.DrawDisplayNameManager(LateralOffset + new Vector2(1024f, 0f), pointspritebatch);
		}
		else if (signinscreenstate == SignInSCreenState.ManageData)
		{
			eventdatamanager.DrawEventDataManager(pointspritebatch, LateralOffset + new Vector2(1024f, 0f));
		}
	}
}

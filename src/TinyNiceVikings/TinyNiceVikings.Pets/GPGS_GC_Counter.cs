using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.CloudSave;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

namespace TinyNiceVikings.Pets;

internal class GPGS_GC_Counter : GameObject
{
	private static float Defaukt = 2f;

	private float Timer;

	private int IncCntr;

	private bool WaitingForGPGS_GCResult;

	internal static bool TryingToLogInToPixona = false;

	private PixonaLogInManager pixonasignin;

	public bool IsBusy_BlockOtherSTuff;

	private string Text;

	private SILENT_Sign_InState silentsigninstate;

	private float DisplayTimeOutTimer;

	private float MainTimeOutCounter;

	private string VUID;

	private string PixUID;

	private string GameCentreUID;

	private float GhostSuccessTimer;

	public GPGS_GC_Counter()
	{
		vLocation = new Vector2(5f, 768f - 40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Text = " ";
		silentsigninstate = SILENT_Sign_InState.None;
		VUID = " ";
		PixUID = "pix";
	}

	public void StartSignIn(Player player)
	{
		if (silentsigninstate == SILENT_Sign_InState.None || silentsigninstate == SILENT_Sign_InState.GPGS_GC_Cancelled || silentsigninstate == SILENT_Sign_InState.WaitingForGPGS_GC)
		{
			MainTimeOutCounter = 0f;
			TryingToLogInToPixona = false;
			bool flag = true;
			if (player.socialData.CheckHasAThisccountBeenRegisteredWithServer(SocialData.GetSprineCenterSocialTypeForThisPlatform(), out var _) && player.socialData.HasPixonaID)
			{
				WaitingForGPGS_GCResult = false;
				IsBusy_BlockOtherSTuff = false;
				flag = false;
			}
			if (flag)
			{
				silentsigninstate = SILENT_Sign_InState.WaitingForGPGS_GC;
				IncCntr = 5;
				WaitingForGPGS_GCResult = true;
				IsBusy_BlockOtherSTuff = true;
				Timer = 1f;
				Text = Localization.GetText(1288) + SocialDataBase.GetSocialTypeTpString(SocialData.GetSprineCenterSocialTypeForThisPlatform());
			}
		}
	}

	public void UpdateGPGS_GC_Counter(float DeltaTime, Player player)
	{
		if (silentsigninstate != SILENT_Sign_InState.None)
		{
			if (WaitingForGPGS_GCResult && !TryingToLogInToPixona)
			{
				Timer -= DeltaTime;
				if (Timer < 0f)
				{
					Timer = 1f;
					if (IncCntr > 0)
					{
						IncCntr--;
						Timer = 1f;
						if (SpringCenterManager.Instance().IsSignedIn())
						{
							if (!player.socialData.HasLocalSpringCenter)
							{
								player.socialData.SignInWithNewOrExistingID(SpringCenterManager.Instance().GetPlayerName(), SocialData.GetSprineCenterSocialTypeForThisPlatform(), SpringCenterManager.Instance().GetPlayerID());
							}
							if (player.socialData.HasLocalSpringCenter)
							{
								if (player.socialData.HasPixonaID)
								{
									WaitingForGPGS_GCResult = false;
									silentsigninstate = SILENT_Sign_InState.GPGSSuccess_PixonaAlreadyExists;
									Text = SocialDataBase.GetSocialTypeTpString(SocialData.GetSprineCenterSocialTypeForThisPlatform()) + " SUCCESS";
									DisplayTimeOutTimer = Defaukt;
									player.socialData.SignInWithNewOrExistingID(SpringCenterManager.Instance().GetPlayerName(), SocialData.GetSprineCenterSocialTypeForThisPlatform(), SpringCenterManager.Instance().GetPlayerID());
									player.socialData.CheckHasAccountToRegisterWithServer();
								}
								else
								{
									TryingToLogInToPixona = true;
									silentsigninstate = SILENT_Sign_InState.SigningInToPixona;
									Text = Localization.GetText(1289);
									pixonasignin = new PixonaLogInManager(player, SocialData.GetSprineCenterSocialTypeForThisPlatform());
								}
							}
						}
					}
					else
					{
						silentsigninstate = SILENT_Sign_InState.GPGS_GC_Cancelled;
						DisplayTimeOutTimer = Defaukt;
						Text = SocialDataBase.GetSocialTypeTpString(SocialData.GetSprineCenterSocialTypeForThisPlatform()) + " CANCELLED";
						WaitingForGPGS_GCResult = false;
					}
				}
			}
			if (TryingToLogInToPixona && pixonasignin.errortype != ServerRequestErrorType.Unnasigned_None)
			{
				if (pixonasignin.errortype == ServerRequestErrorType.NoError_EverythingIsGreat)
				{
					TryingToLogInToPixona = false;
					WaitingForGPGS_GCResult = false;
					pixonasignin.SetPlayer(player);
					silentsigninstate = SILENT_Sign_InState.PixonaSuccess;
					Text = Localization.GetText(1291);
					DisplayTimeOutTimer = Defaukt;
					bool HasThisID = false;
					player.socialData.RegisterSubAccountWithServer(SocialData.GetSprineCenterSocialTypeForThisPlatform());
					VUID = "VID " + player.socialData.GetThisUID(SocialType.Vikings_UID, out HasThisID);
					PixUID = " PIX: " + player.socialData.GetThisUID(SocialType.Pixona, out HasThisID);
					player.socialData.CheckHasAccountToRegisterWithServer();
				}
				else
				{
					TryingToLogInToPixona = false;
					WaitingForGPGS_GCResult = false;
					silentsigninstate = SILENT_Sign_InState.PixonaFail;
					Text = Localization.GetText(1292);
					DisplayTimeOutTimer = Defaukt;
				}
			}
			if (silentsigninstate == SILENT_Sign_InState.GPGS_GC_Cancelled || silentsigninstate == SILENT_Sign_InState.PixonaFail || silentsigninstate == SILENT_Sign_InState.UnknownTimeOut || silentsigninstate == SILENT_Sign_InState.PixonaSuccess || silentsigninstate == SILENT_Sign_InState.GPGSSuccess_PixonaAlreadyExists)
			{
				DisplayTimeOutTimer -= DeltaTime;
				if (DisplayTimeOutTimer < 0f)
				{
					silentsigninstate = SILENT_Sign_InState.None;
					IsBusy_BlockOtherSTuff = false;
				}
			}
			else
			{
				MainTimeOutCounter += DeltaTime;
				if (MainTimeOutCounter > 10f && silentsigninstate != SILENT_Sign_InState.UnknownTimeOut)
				{
					silentsigninstate = SILENT_Sign_InState.UnknownTimeOut;
					Text = Localization.GetText(1293);
					DisplayTimeOutTimer = Defaukt;
				}
			}
		}
		if (!SocialRequestManager.GhostingSuccess)
		{
			GhostSuccessTimer = 3f;
			return;
		}
		GhostSuccessTimer -= DeltaTime;
		if (GhostSuccessTimer < 0f)
		{
			SocialRequestManager.GhostingSuccess = false;
		}
	}

	public void DrawSignIn(SpriteBatch pointspritebatch)
	{
		if (silentsigninstate != SILENT_Sign_InState.None)
		{
			TextFunctions.DrawTextWithDropShadow(Text, AssetContainer.TextScaleTwo, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else if (SocialRequestManager.GhostingSuccess)
		{
			TextFunctions.DrawTextWithDropShadow(Localization.GetText(1294), AssetContainer.TextScaleTwo, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else if (SocialRequestManager.GHOSTPIXONIDNOW)
		{
			TextFunctions.DrawTextWithDropShadow(Localization.GetText(1295), AssetContainer.TextScaleTwo, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else if (SocialRequestManager.HasStartedGhosting)
		{
			TextFunctions.DrawTextWithDropShadow(Localization.GetText(1296), AssetContainer.TextScaleTwo, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
		else if (CloudSaveNetworkManager.ForceCloudSave)
		{
			TextFunctions.DrawTextWithDropShadow(Localization.GetText(1297), AssetContainer.TextScaleTwo, vLocation, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}

using Spring.Comms;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

internal class FacebookWaitingManager
{
	private bool WaitingForSignInResult;

	private float TimeOut;

	private FaceBookStatus facebookstatuswaitingforresult;

	public FacebookWaitingManager(Player player)
	{
		facebookstatuswaitingforresult = FaceBookStatus.None;
		SignIn();
		VikingFacebookHandler.TryToSignInToFaceBook(player);
	}

	public void UpdateFacebookWaitingManager(float DeltaTime, out bool SignInFailed, out bool SignInWasVictory, out bool SignInConflict, Player player)
	{
		SignInFailed = false;
		SignInWasVictory = false;
		SignInConflict = false;
		if (!WaitingForSignInResult || facebookstatuswaitingforresult != FaceBookStatus.WaitingForSginInResponse)
		{
			return;
		}
		if (VikingFacebookHandler.facebookstatus == FaceBookStatus.CancelledOrFailedToSignIn || VikingFacebookHandler.facebookstatus == FaceBookStatus.FailedToGetDetailsFromFacebook)
		{
			SignInFailed = true;
			WaitingForSignInResult = false;
			VikingFacebookHandler.facebookstatus = FaceBookStatus.None;
		}
		else if (VikingFacebookHandler.facebookstatus == FaceBookStatus.GotDetailsFromFacebook)
		{
			SignInWasVictory = true;
			WaitingForSignInResult = false;
			VikingFacebookHandler.facebookstatus = FaceBookStatus.None;
			bool HasThisID;
			string thisUID = player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
			if (HasThisID && thisUID != VikingFacebookHandler.Player_UID)
			{
				SignInConflict = true;
				return;
			}
			player.annalyicsSaveFlags.SignedInToFaceBook();
			player.socialData.SignInWithNewOrExistingID(VikingFacebookHandler.UserDisplayName, SocialType.Facebook, VikingFacebookHandler.Player_UID);
			player.SaveThisPlayer();
		}
	}

	public void SignIn()
	{
		WaitingForSignInResult = true;
		facebookstatuswaitingforresult = FaceBookStatus.WaitingForSginInResponse;
	}
}

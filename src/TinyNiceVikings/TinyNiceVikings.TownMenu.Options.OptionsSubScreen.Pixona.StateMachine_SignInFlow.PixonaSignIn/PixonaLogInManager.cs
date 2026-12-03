using Spring.Comms;
using TinyNiceVikings.Network;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

internal class PixonaLogInManager
{
	public bool IsWaitingForID;

	private string PixonaUID;

	private string PixonaAccessToken;

	public ServerRequestErrorType errortype;

	private string FaceBookAccessToken;

	public PixonaLogInManager(Player inPlayer, SocialType SocialtypeToSignInWith)
	{
		string text = "";
		if (SocialtypeToSignInWith == SocialType.Facebook)
		{
			FaceBookAccessToken = inPlayer.livestats.GetFaceBookAccessToken();
			DoSecondaryLogin doSecondaryLogin = new DoSecondaryLogin(this, inPlayer, FaceBookAccessToken, SocialtypeToSignInWith);
		}
		else
		{
			DoSecondaryLogin doSecondaryLogin2 = new DoSecondaryLogin(this, inPlayer, "0", SocialtypeToSignInWith);
		}
		IsWaitingForID = true;
		errortype = ServerRequestErrorType.Unnasigned_None;
	}

	public void PixonaSigninResponse(string _PixonaUID, string _PixonaToken, ServerRequestErrorType servererrpr)
	{
		IsWaitingForID = false;
		PixonaUID = _PixonaUID;
		PixonaAccessToken = _PixonaToken;
		errortype = servererrpr;
	}

	public void SetPlayer(Player player)
	{
		player.socialData.SignInWithNewOrExistingID(player.socialData.GetMainDisplayName(), SocialType.Pixona, PixonaUID);
		player.SaveThisPlayer();
	}
}

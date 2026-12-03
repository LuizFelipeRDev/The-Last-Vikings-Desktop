using Spring.Comms;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Social;

namespace TinyNiceVikings.Network.SignInContainer;

internal class SinginManager
{
	private bool TryingToSignIn;

	public void UpdaateSinginManager(SocialData socialData)
	{
		if (socialData.NeedsToRegisterWithServer)
		{
			Social_ID_Pair bestSocialID = socialData.GetBestSocialID();
			bool flag = false;
			if (bestSocialID.socialsignintype == SocialType.Pixona)
			{
				string social_UID = bestSocialID.Social_UID;
				flag = true;
			}
		}
	}

	public void ServerRespondedToSignInRequest(SocialType socialtypereturned, Player player)
	{
		bool flag = false;
		if (flag && socialtypereturned != SocialType.Vikings_UID)
		{
			MessageGenerator.SetUpNewSignInFailedMessage("ORIGINAL SIGN IN UID GOES HERE", SocialType.Facebook);
			Game1.screenfade.BeginFade(FadeToBlack: true);
			MessageGenerator.SetUpNewSignInFailedMessage("NAME", socialtypereturned);
		}
		else if (!flag || socialtypereturned != SocialType.Vikings_UID)
		{
			player.socialData.ConfirmAddingThisAliasToServer(socialtypereturned);
		}
	}
}

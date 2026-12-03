using System.Collections.Generic;
using Spring.Comms;

namespace SpringSocial;

public class SocialSignIn
{
	public bool SigningInTofacebook_TempVariable;

	public bool SigningInToGameCenter_TempVariable;

	public bool SigningInToGooglePlayCenter_TempVariable;

	public SocialSignIn()
	{
		SigningInToGameCenter_TempVariable = false;
		SigningInTofacebook_TempVariable = false;
		SigningInToGooglePlayCenter_TempVariable = false;
	}

	public void UpatdeSocialSignIn(UserData User, ref SocialSignInStateAndeErrors signinstate, out List<SocialType> SetTheseSocialsToUpdate, ref bool HasSubAccountToRegisterOnServer)
	{
		SetTheseSocialsToUpdate = null;
		HasSubAccountToRegisterOnServer = false;
	}
}

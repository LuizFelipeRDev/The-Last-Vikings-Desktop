using Spring.Comms;

namespace TinyNiceVikings.Network.SignInContainer;

internal class RegisterAccountRequest
{
	public SocialType socialtypeToAdd;

	public string ExistingPixonaID;

	public string SubAccountUID;

	public string AccessToken;
}

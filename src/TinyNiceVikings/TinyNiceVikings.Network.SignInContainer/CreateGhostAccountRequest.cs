using System.Collections.Generic;
using Spring.Comms;

namespace TinyNiceVikings.Network.SignInContainer;

internal class CreateGhostAccountRequest
{
	public string GhostedPixonaUID;

	public string ExistingPixonaID_ToBeRetained;

	public List<SocialType> socailsToConvert;

	public List<string> socail_UIDs_ToConvert;

	public List<string> AcsTkn;

	public CreateGhostAccountRequest()
	{
		socailsToConvert = new List<SocialType>();
		socail_UIDs_ToConvert = new List<string>();
		AcsTkn = new List<string>();
	}
}

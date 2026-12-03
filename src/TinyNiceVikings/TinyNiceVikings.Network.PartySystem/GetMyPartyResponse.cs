using System.Collections.Generic;

namespace TinyNiceVikings.Network.PartySystem;

internal class GetMyPartyResponse
{
	public string PartyUID;

	public string PartyDisplayName;

	public string UIDOfPartyLeader;

	public List<string> UID_OfPartyMemebers;

	public ServerRequestErrorType error;
}

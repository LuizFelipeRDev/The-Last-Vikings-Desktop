namespace TinyNiceVikings.Network.PartySystem;

internal class CreateNewPartyRequest
{
	public string PartyUID;

	public string PartyDisplayName;

	public string PartyLeaderUID;

	public CreateNewPartyRequest(string _PartyUID, string _PartyDisplayName, string _PartyLeaderUID)
	{
		PartyUID = _PartyUID;
		PartyDisplayName = _PartyDisplayName;
		PartyLeaderUID = _PartyLeaderUID;
	}
}

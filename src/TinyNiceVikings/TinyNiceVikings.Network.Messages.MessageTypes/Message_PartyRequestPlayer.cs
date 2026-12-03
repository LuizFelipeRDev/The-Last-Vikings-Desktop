namespace TinyNiceVikings.Network.Messages.MessageTypes;

internal class Message_PartyRequestPlayer : MessageBase
{
	public string PartyUID;

	public string DisplayNameOfPlayerMakingRequest;

	public string VikingUIDOfPartyLeader;
}

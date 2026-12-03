namespace TinyNiceVikings.Network.Messages;

internal class SendMessageRequest
{
	public string VikingsUIDToSendTo;

	public SendMessageRequest(string _VikingsUIDToSendTo)
	{
		VikingsUIDToSendTo = _VikingsUIDToSendTo;
	}
}

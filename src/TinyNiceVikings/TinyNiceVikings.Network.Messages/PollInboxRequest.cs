namespace TinyNiceVikings.Network.Messages;

internal class PollInboxRequest
{
	public string VikingsUID;

	public PollInboxRequest(string _VikingsUID)
	{
		VikingsUID = _VikingsUID;
	}
}

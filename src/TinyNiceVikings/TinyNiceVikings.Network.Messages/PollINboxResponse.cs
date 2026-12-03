using System.Collections.Generic;

namespace TinyNiceVikings.Network.Messages;

internal class PollINboxResponse
{
	public ServerRequestErrorType error;

	public List<MessageBase> messages;

	public PollINboxResponse(ServerRequestErrorType _error, List<MessageBase> _messages)
	{
		error = _error;
		messages = _messages;
	}
}

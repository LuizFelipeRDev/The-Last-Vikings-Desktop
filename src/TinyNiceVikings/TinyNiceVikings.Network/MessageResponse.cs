using System.Collections.Generic;

namespace TinyNiceVikings.Network;

internal class MessageResponse
{
	public List<MessageBase> messages;

	public ServerRequestErrorType errortype;

	public MessageResponse(List<MessageBase> _messages, ServerRequestErrorType _errortype)
	{
		messages = _messages;
		errortype = _errortype;
	}
}

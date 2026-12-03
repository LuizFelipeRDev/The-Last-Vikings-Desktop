namespace TinyNiceVikings.Network.Messages;

internal class SendMessageResponse
{
	public ServerRequestErrorType errortype;

	public SendMessageResponse(ServerRequestErrorType _errortype)
	{
		errortype = _errortype;
	}
}

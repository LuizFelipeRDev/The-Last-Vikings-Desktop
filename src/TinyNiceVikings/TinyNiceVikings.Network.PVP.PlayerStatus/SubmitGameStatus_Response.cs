namespace TinyNiceVikings.Network.PVP.PlayerStatus;

internal class SubmitGameStatus_Response
{
	public ServerRequestErrorType error;

	public SubmitGameStatus_Response(ServerRequestErrorType _error)
	{
		error = _error;
	}
}

namespace TinyNiceVikings.Network.PVP;

internal class UploadCurrentRelicStatusResponse
{
	public ServerRequestErrorType error;

	public UploadCurrentRelicStatusResponse(ServerRequestErrorType _error)
	{
		error = _error;
	}
}

namespace TinyNiceVikings.Network.CloudSave;

internal class SaveToCloudResponse
{
	public ServerRequestErrorType error;

	public SaveToCloudResponse(ServerRequestErrorType _error)
	{
		error = _error;
	}
}

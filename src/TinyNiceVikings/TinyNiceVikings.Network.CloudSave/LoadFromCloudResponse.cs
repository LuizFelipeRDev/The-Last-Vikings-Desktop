namespace TinyNiceVikings.Network.CloudSave;

internal class LoadFromCloudResponse
{
	public ServerRequestErrorType error;

	public string CloudSaveDataString;

	public LoadFromCloudResponse(ServerRequestErrorType _error, string cloudsavedata)
	{
		CloudSaveDataString = cloudsavedata;
		error = _error;
	}
}

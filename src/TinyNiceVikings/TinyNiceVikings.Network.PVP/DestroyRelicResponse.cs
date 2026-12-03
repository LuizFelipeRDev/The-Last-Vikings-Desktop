namespace TinyNiceVikings.Network.PVP;

internal class DestroyRelicResponse
{
	public ServerRequestErrorType errortype;

	public DestroyRelicResponse()
	{
		errortype = ServerRequestErrorType.NoError_EverythingIsGreat;
	}
}

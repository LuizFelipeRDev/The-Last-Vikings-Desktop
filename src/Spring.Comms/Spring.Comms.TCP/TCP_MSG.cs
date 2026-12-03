namespace Spring.Comms.TCP;

internal class TCP_MSG
{
	public string Data;

	public bool RecievedData;

	public TCPRequest OwnerTCPRequest;

	public TCP_MSG()
	{
		Data = "";
		OwnerTCPRequest = null;
		RecievedData = false;
	}
}

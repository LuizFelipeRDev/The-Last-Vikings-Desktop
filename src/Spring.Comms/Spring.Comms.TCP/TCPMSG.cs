namespace Spring.Comms.TCP;

public struct TCPMSG
{
	public byte[] Buffer;

	public int Size;

	public int Offset;

	public int TimeOut;

	public int PacketNumber;

	public TCPMSG(byte[] buffer, int offset, int size, int timeout, int packetNumber)
	{
		Buffer = buffer;
		Size = size;
		Offset = offset;
		TimeOut = timeout;
		PacketNumber = packetNumber;
	}
}

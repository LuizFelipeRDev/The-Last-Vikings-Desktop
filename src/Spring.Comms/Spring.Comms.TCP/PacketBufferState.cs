namespace Spring.Comms.TCP;

public enum PacketBufferState
{
	NO_HEADER,
	WAITING_HEADER,
	BODY,
	DONE
}

namespace Spring.Comms.Interface;

public interface SpringPixRequestInteface
{
	void RequestSent(PixRequest inRID);

	void RequestFailed(PixRequest inRID);

	void RequestAccepted(PixRequest inRID);

	void RequestDeclined(PixRequest inRID);
}

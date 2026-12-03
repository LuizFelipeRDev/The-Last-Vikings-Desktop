namespace Spring.Comms;

public class ClientResponseHandler<T>
{
	public virtual void HandleResponse(T inResponse)
	{
	}

	public virtual void HandleFailedResponse(ErrorDataPacket inFailedResponse)
	{
	}
}

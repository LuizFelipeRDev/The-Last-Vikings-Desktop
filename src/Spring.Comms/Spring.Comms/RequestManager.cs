using System.Threading.Tasks;
using Spring.Comms.TCP;

namespace Spring.Comms;

internal class RequestManager
{
	private SpringCommManager SpringCommManager;

	private TCPManager tcpManager;

	public RequestManager(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
		tcpManager = new TCPManager(SpringCommManager);
	}

	public bool StartConnection(string inIP, int inPort)
	{
		return tcpManager.StartConnection(inIP, inPort);
	}

	public void ForceDisconnect()
	{
		tcpManager.ForceDisconnect();
	}

	public void SendRequest<T>(DataPacketClient inReq, ClientResponseHandler<T> inHandler, bool inPump = true)
	{
		Task task = new Task(delegate
		{
			RequestObjectHandler requestObjectHandler = new RequestObjectHandler(SpringCommManager, tcpManager, inPump);
			requestObjectHandler.FireRequest(inReq, inHandler);
		});
		task.Start();
	}

	public void SendRequest<T>(DataPacketClient inReq, RequestProcessed funcToCall, bool inPump = true)
	{
		Task task = new Task(delegate
		{
			RequestObjectHandler requestObjectHandler = new RequestObjectHandler(SpringCommManager, tcpManager, inPump);
			requestObjectHandler.FireRequest<T>(inReq, funcToCall);
		});
		task.Start();
	}

	public void SendRequest<T>(DataPacket inReq, ClientResponseHandler<T> inHandler, bool inPump = true)
	{
		Task task = new Task(delegate
		{
			RequestObjectHandler requestObjectHandler = new RequestObjectHandler(SpringCommManager, tcpManager, inPump);
			requestObjectHandler.FireRequest(inReq, inHandler);
		});
		task.Start();
	}

	public void SendRequest<T>(DataPacket inReq, RequestProcessed funcToCall, bool inPump = true)
	{
		Task task = new Task(delegate
		{
			RequestObjectHandler requestObjectHandler = new RequestObjectHandler(SpringCommManager, tcpManager, inPump);
			requestObjectHandler.FireRequest<T>(inReq, funcToCall);
		});
		task.Start();
	}
}

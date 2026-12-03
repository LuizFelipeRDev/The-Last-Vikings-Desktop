using System.Collections.Generic;

namespace Spring.Comms.Core;

public class RequestPumpManager
{
	public object QueueLock = new object();

	public bool ProcessingLock;

	public Queue<RequestProcessorAndObjectPair> RecievedProcessors = new Queue<RequestProcessorAndObjectPair>();

	public Queue<RequestProcessorAndObjectPair> ProcessingProcessors = new Queue<RequestProcessorAndObjectPair>();

	public void AddEventToCall(RequestProcessed requestToProcessor, object toPassBack)
	{
		while (ProcessingLock)
		{
		}
		lock (QueueLock)
		{
			RecievedProcessors.Enqueue(new RequestProcessorAndObjectPair
			{
				Request = requestToProcessor,
				ObjectData = toPassBack
			});
		}
	}

	public void ProcessPump()
	{
		ProcessingLock = true;
		lock (QueueLock)
		{
			while (RecievedProcessors.Count != 0)
			{
				ProcessingProcessors.Enqueue(RecievedProcessors.Dequeue());
			}
		}
		ProcessingLock = false;
		while (ProcessingProcessors.Count != 0)
		{
			RequestProcessorAndObjectPair requestProcessorAndObjectPair = ProcessingProcessors.Dequeue();
			requestProcessorAndObjectPair.Request(requestProcessorAndObjectPair.ObjectData);
		}
	}
}

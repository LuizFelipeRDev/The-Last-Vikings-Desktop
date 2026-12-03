using System;

namespace Spring.Comms.Core.PushProcessors;

public class BasePushProcessor
{
	public Type DataSerialzeType;

	public virtual void OnHandlePush(object inResponse)
	{
	}
}

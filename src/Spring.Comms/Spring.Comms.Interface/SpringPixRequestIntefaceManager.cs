using System.Collections.Generic;
using System.Net;

namespace Spring.Comms.Interface;

internal class SpringPixRequestIntefaceManager
{
	private static SpringPixRequestIntefaceManager localSingleton;

	public List<SpringPixRequestInteface> PixReqList = new List<SpringPixRequestInteface>();

	public static SpringPixRequestIntefaceManager Singleton
	{
		get
		{
			if (localSingleton == null)
			{
				localSingleton = new SpringPixRequestIntefaceManager();
			}
			return localSingleton;
		}
	}

	private SpringPixRequestIntefaceManager()
	{
		ServicePointManager.Expect100Continue = false;
	}

	public void AddInterface(SpringPixRequestInteface inCEvent)
	{
		PixReqList.Add(inCEvent);
	}
}

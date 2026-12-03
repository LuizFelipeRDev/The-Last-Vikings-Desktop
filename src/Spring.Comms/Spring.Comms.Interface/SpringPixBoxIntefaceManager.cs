using System.Collections.Generic;
using System.Net;

namespace Spring.Comms.Interface;

internal class SpringPixBoxIntefaceManager
{
	private static SpringPixBoxIntefaceManager localSingleton;

	public List<SpringPixBoxInteface> PixBoxList = new List<SpringPixBoxInteface>();

	public static SpringPixBoxIntefaceManager Singleton
	{
		get
		{
			if (localSingleton == null)
			{
				localSingleton = new SpringPixBoxIntefaceManager();
			}
			return localSingleton;
		}
	}

	private SpringPixBoxIntefaceManager()
	{
		ServicePointManager.Expect100Continue = false;
	}

	public void AddInterface(SpringPixBoxInteface inCEvent)
	{
		PixBoxList.Add(inCEvent);
	}
}

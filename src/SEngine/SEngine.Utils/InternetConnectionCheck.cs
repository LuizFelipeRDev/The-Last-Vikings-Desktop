using System.Net.NetworkInformation;

namespace SEngine.Utils;

public class InternetConnectionCheck
{
	public static void Init(object context = null)
	{
		// Desktop: nothing to initialize, connectivity is queried on demand.
	}

	public static bool IsConnectedToInternet()
	{
		try
		{
			return NetworkInterface.GetIsNetworkAvailable();
		}
		catch
		{
			return false;
		}
	}
}

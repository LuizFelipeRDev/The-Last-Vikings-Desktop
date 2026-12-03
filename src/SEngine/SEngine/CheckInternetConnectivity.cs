using System;
using System.Net;
using System.Net.Cache;
using System.Net.NetworkInformation;
using System.Threading;

namespace SEngine;

public class CheckInternetConnectivity
{
	private MyDelegates.CheckInternetConnectivityCallback m_onCheckInternetConnectivityComplete;

	private volatile bool m_internetAvailable;

	public bool HasInternetConnection => m_internetAvailable;

	public CheckInternetConnectivity(MyDelegates.CheckInternetConnectivityCallback _onCheckInternetConnectivityComplete, string PlayerGUID)
	{
		m_onCheckInternetConnectivityComplete = _onCheckInternetConnectivityComplete;
		ThreadPool.QueueUserWorkItem(Check);
	}

	private void Check(object state)
	{
		if (NetworkInterface.GetIsNetworkAvailable())
		{
			using (WebClient webClient = new WebClient())
			{
				webClient.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
				webClient.Proxy = null;
				webClient.OpenReadCompleted += webClient_OpenReadCompleted;
				webClient.OpenReadAsync(new Uri("http://google.com/"));
				return;
			}
		}
		m_onCheckInternetConnectivityComplete("no network connection available");
	}

	private void webClient_OpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
	{
		if (e.Error == null)
		{
			m_internetAvailable = true;
			m_onCheckInternetConnectivityComplete(string.Empty);
		}
		else
		{
			m_onCheckInternetConnectivityComplete(e.Error.ToString());
		}
	}
}

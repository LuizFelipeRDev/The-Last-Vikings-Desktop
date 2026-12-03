using System;

namespace SEngine;

public static class MyDelegates
{
	public delegate void CheckInternetConnectivityCallback(string _errorStr);

	public delegate void WWWDateTimeCallback(string _errorStr, DateTime _dateTime);

	public delegate void WWWPostCallback(string _errorStr, string _resultStr);

	public delegate void WWWDownloadCallback(string _errorStr, byte[] _bytes);
}

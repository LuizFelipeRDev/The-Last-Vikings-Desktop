using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TinyNiceVikings.CloudSerilazation;

namespace TinyNiceVikings.PVP_NetoworkEvents;

internal class PVPNetworkBus
{
	private static bool RetrievingDataForOpponent;

	private static bool startedDataRetrievalFromDynamoDB;

	private static bool interruptDataRetrieval;

	internal static void UpdloadNewPlayerData(Player player)
	{
		string text = Serializer.SerializeDataForPVP(player);
	}

	private static void StartThreadSleepWithCallback(int milliseconds, Action callback)
	{
		Task task = new Task(delegate
		{
			Thread.Sleep(milliseconds);
		});
		task.ContinueWith(delegate
		{
			callback?.Invoke();
		});
		task.Start();
	}

	internal static void GetOpponentDataFromServer(string UID)
	{
		if (RetrievingDataForOpponent)
		{
			return;
		}
		RetrievingDataForOpponent = true;
		startedDataRetrievalFromDynamoDB = true;
		StartThreadSleepWithCallback(8000, delegate
		{
			if (startedDataRetrievalFromDynamoDB)
			{
				CallBack_ErrorRetrievingOpponent_TimeOut();
			}
		});
		List<string> list = new List<string> { "ID", "DATA", "FBNAME" };
		Task task = new Task(delegate
		{
		});
		task.Start();
	}

	internal static void CallBack_OpponentDataRetrieved(string UID, string AWSString, string DisplayName)
	{
		RetrievingDataForOpponent = false;
	}

	internal static void CallBack_ErrorRetrievingOpponent_NoInternet()
	{
	}

	internal static void CallBack_ErrorRetrievingOpponent_TimeOut()
	{
	}

	internal static void CallBack_Error_CouldNotFindOpponent()
	{
	}
}

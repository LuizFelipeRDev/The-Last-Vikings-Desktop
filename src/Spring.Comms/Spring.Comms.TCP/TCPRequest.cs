using System;
using System.Security.Cryptography;
using System.Threading;
using Spring.Comms.Errors;
using Spring.Comms.Utils;

namespace Spring.Comms.TCP;

internal class TCPRequest
{
	private TCPMainLoop mTCPLoop;

	private int mPacketIndex;

	public RijndaelManaged TCPRijn;

	public byte[] TCPRijnKey;

	public static string RequestType = "game";

	public static string Version = "v1";

	public int MAXWaitTimeAmount = 20;

	public int CurrentWaitTimeAmount;

	public bool RemoveFromRequest;

	public TCPRequest(TCPMainLoop inTCPLoop, int inPacketID)
	{
		mTCPLoop = inTCPLoop;
		mPacketIndex = inPacketID;
		RemoveFromRequest = false;
	}

	public void SetForRemoval()
	{
		RemoveFromRequest = true;
	}

	public string SendRequestSync(string inVersion, string inRequestHeader, string inRequestString, string inUserCommunicationKey)
	{
		mTCPLoop.SpringCommManager.mNumberOfRunningRequest++;
		string text = "";
		string encryptingText = "{\"V\":\"" + Version + "\",\"PK\":\"" + inUserCommunicationKey + "\",\"EReq\":\"" + inRequestHeader + "\",\"EData\":\"" + inRequestString + "\"}";
		string s = StringCipher.Encrypt(encryptingText, TCPRijn, ref TCPRijnKey);
		byte[] array = Convert.FromBase64String(s);
		if (!mTCPLoop.Send(array, 0, array.Length, 10000, mPacketIndex))
		{
			lock (mTCPLoop.MsgReturned)
			{
				if (!mTCPLoop.MsgReturned.ContainsKey(mPacketIndex))
				{
					mTCPLoop.MsgReturned.Remove(mPacketIndex);
				}
			}
			mTCPLoop.SpringCommManager.mNumberOfRunningRequest--;
			return "";
		}
		lock (mTCPLoop.MsgReturned)
		{
			if (!mTCPLoop.MsgReturned.ContainsKey(mPacketIndex))
			{
				mTCPLoop.MsgReturned.Add(mPacketIndex, new TCP_MSG());
			}
			mTCPLoop.MsgReturned[mPacketIndex].OwnerTCPRequest = this;
		}
		bool flag = true;
		while (flag)
		{
			Thread.Sleep(500);
			CurrentWaitTimeAmount++;
			if (CurrentWaitTimeAmount > MAXWaitTimeAmount || RemoveFromRequest)
			{
				lock (mTCPLoop.MsgReturned)
				{
					mTCPLoop.MsgReturned.Remove(mPacketIndex);
				}
				flag = false;
				mTCPLoop.SpringCommManager.mNumberOfRunningRequest--;
				CurrentWaitTimeAmount = 0;
				ErrorDataPacket errorDataPacket = new ErrorDataPacket();
				errorDataPacket.MsgHeadStacks.Add(CommsError.TIMEOUT);
				errorDataPacket.MsgBodyStacks.Add("Request Timed out");
				errorDataPacket.ErrorPayload = 10;
				throw new ErrorDataPacketException
				{
					EDP = errorDataPacket
				};
			}
			lock (mTCPLoop.MsgReturned)
			{
				if (mTCPLoop.MsgReturned.ContainsKey(mPacketIndex))
				{
					if (mTCPLoop.MsgReturned[mPacketIndex].RecievedData)
					{
						mTCPLoop.SpringCommManager.mNumberOfRunningRequest--;
						text = mTCPLoop.MsgReturned[mPacketIndex].Data;
						mTCPLoop.MsgReturned.Remove(mPacketIndex);
						flag = false;
						text = text.Replace("\0", "");
						return text;
					}
				}
				else if (!mTCPLoop.SpringCommManager.mConnected)
				{
					mTCPLoop.MsgReturned.Remove(mPacketIndex);
					flag = false;
					mTCPLoop.SpringCommManager.mNumberOfRunningRequest--;
					ErrorDataPacket errorDataPacket2 = new ErrorDataPacket();
					errorDataPacket2.MsgHeadStacks.Add(CommsError.NO_CONNECTION);
					errorDataPacket2.MsgBodyStacks.Add("Request Timed out");
					errorDataPacket2.ErrorPayload = 10;
					throw new ErrorDataPacketException
					{
						EDP = errorDataPacket2
					};
				}
			}
		}
		return text;
	}
}

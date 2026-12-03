using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;

namespace Spring.Comms.TCP;

internal class TCPSendHandler
{
	private bool isSendingMSG;

	public bool IsSendingMSG => isSendingMSG;

	public TCPSendHandler()
	{
		isSendingMSG = false;
	}

	private void SendCallback(IAsyncResult ar)
	{
		try
		{
			Socket socket = (Socket)ar.AsyncState;
			int num = socket.EndSend(ar);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
		isSendingMSG = false;
	}

	public bool DoSend(Socket socket, byte[] buffer, int offset, int size, int timeout, int packID)
	{
		isSendingMSG = true;
		List<byte> list = new List<byte>();
		byte[] bytes = BitConverter.GetBytes(size);
		byte[] bytes2 = BitConverter.GetBytes(packID);
		list.AddRange(bytes);
		list.AddRange(bytes2);
		list.AddRange(buffer);
		list.AddRange(TCPHelper.CharacterTerminate);
		size += TCPHelper.MSGLENGTH;
		size += TCPHelper.PACKETIDLENGTH;
		size += TCPHelper.TERMINATELENGTH;
		byte[] buffer2 = list.ToArray();
		try
		{
			socket.BeginSend(buffer2, 0, size, SocketFlags.None, SendCallback, socket);
		}
		catch (SocketException ex)
		{
			if (ex.SocketErrorCode != SocketError.WouldBlock && ex.SocketErrorCode != SocketError.IOPending && ex.SocketErrorCode != SocketError.NoBufferSpaceAvailable)
			{
				return false;
			}
			Thread.Sleep(30);
		}
		catch (ObjectDisposedException)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}

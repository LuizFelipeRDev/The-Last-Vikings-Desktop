using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Spring.Comms.Interface;
using Spring.Comms.Utils;

namespace Spring.Comms.TCP;

internal class TCPMainLoop
{
	private static volatile string TCPHASHKEY = "kas2984fdskj32981";

	private RijndaelManaged TCPRijn;

	private byte[] TCPRijnKey;

	private List<TCPMSG> MsgQueue = new List<TCPMSG>();

	public List<int> MsgWaiting = new List<int>();

	private bool Connected;

	private object SendLock = new object();

	private TcpClient tcpClient = new TcpClient();

	public volatile Dictionary<int, TCP_MSG> MsgReturned = new Dictionary<int, TCP_MSG>();

	private string IPToUse = "";

	private int PortToUse;

	internal SpringCommManager SpringCommManager;

	private Thread RecieveThread;

	private Thread SendingThread;

	private Thread PollThread;

	public const int BUFFERSIZE = 1024;

	private byte[] RecieveBuffer = new byte[1024];

	private int FULLHEADERSIZE = TCPHelper.MSGLENGTH + TCPHelper.PACKETIDLENGTH;

	private int IndexBufferDataForHeader;

	private byte[] HeaderBuffer = new byte[TCPHelper.MSGLENGTH + TCPHelper.PACKETIDLENGTH];

	private bool IsProcessingPacket;

	private bool GotHeader;

	private int PacketID = -2;

	private int PacketLength;

	private byte[] DataBuffer;

	private int DataBufferIndex;

	private PacketBufferState CurrentPcktBState;

	private bool RECIEVING;

	private bool SentAlready;

	private volatile bool ENDIT;

	public TCPMainLoop(SpringCommManager inSpringCommManager)
	{
		SpringCommManager = inSpringCommManager;
		TCPRijn = StringCipher.GetRijndaelManaged(TCPHASHKEY, ref TCPRijnKey);
	}

	public bool InitMainLoop(string inIP, int inPort)
	{
		bool flag = ConnectToServer(inIP, inPort);
		if (flag)
		{
			InitRecieveAndSend();
		}
		return flag;
	}

	public void Reconnect()
	{
		ConnectToServer(IPToUse, PortToUse);
	}

	public bool Send(byte[] buffer, int offset, int size, int timeout, int packetNumber)
	{
		lock (SendLock)
		{
			if (!Connected)
			{
				return false;
			}
			MsgQueue.Add(new TCPMSG(buffer, offset, size, timeout, packetNumber));
		}
		return true;
	}

	private void InitRecieveAndSend()
	{
		AltRecieve(tcpClient);
		SendingDataLoop(tcpClient);
	}

	private bool ConnectToServer(string inIP, int inPort)
	{
		IPToUse = inIP;
		PortToUse = inPort;
		try
		{
			if (tcpClient == null)
			{
				tcpClient = new TcpClient();
			}
			tcpClient.Connect(inIP, inPort);
			Connected = true;
			foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
			{
				socketList.Connected();
			}
		}
		catch (Exception)
		{
			Disconnect();
		}
		return Connected;
	}

	internal void Disconnect(Socket inSocket = null)
	{
		RECIEVING = false;
		lock (SendLock)
		{
			if (inSocket == null)
			{
				if (tcpClient == null)
				{
					return;
				}
				inSocket = tcpClient.Client;
			}
			if (!Connected)
			{
				return;
			}
			Connected = false;
			lock (MsgReturned)
			{
				try
				{
					foreach (int key in MsgReturned.Keys)
					{
						MsgReturned[key].Data = "";
					}
				}
				catch (Exception ex)
				{
					Logger.Log("TCPMainLoop", ex.Message);
				}
				try
				{
					foreach (TCPMSG item in MsgQueue)
					{
						MsgReturned[item.PacketNumber].Data = "";
					}
				}
				catch (Exception ex2)
				{
					Logger.Log("TCPMainLoop", ex2.Message);
				}
			}
			MsgQueue.Clear();
			try
			{
				if (RecieveThread != null)
				{
					// Thread.Abort is not supported on .NET Core / .NET 5+.
					RecieveThread.Interrupt();
					RecieveThread.Join(500);
					RecieveThread = null;
				}
			}
			catch (Exception ex3)
			{
				Logger.Log("TCPMainLoop", ex3.Message);
			}
			try
			{
				if (inSocket != null)
				{
					inSocket.Shutdown(SocketShutdown.Both);
					inSocket.Disconnect(reuseSocket: true);
					inSocket.Close();
					inSocket.Dispose();
				}
			}
			catch (Exception ex4)
			{
				Console.WriteLine("ERROR, FROM DISCONNECT");
				Console.WriteLine(ex4.Message);
			}
			inSocket = null;
			SpringCommManager.PushProcessManager.HashRignKey = null;
			SpringCommManager.PushProcessManager.HashRijn = null;
			lock (MsgReturned)
			{
				foreach (TCP_MSG value in MsgReturned.Values)
				{
					if (value.OwnerTCPRequest != null)
					{
						value.OwnerTCPRequest.SetForRemoval();
					}
				}
			}
			tcpClient = null;
			foreach (SpringTCPSocketInterface socketList in SpringCommManager.TCPSocketInterManager.SocketLists)
			{
				socketList.Disconnected();
			}
		}
	}

	private bool InternalSendFromLoop(Socket socket, byte[] buffer, int offset, int size, int timeout, int packID)
	{
		if (!Connected)
		{
			return false;
		}
		Thread.Sleep(300);
		int tickCount = Environment.TickCount;
		int num = 0;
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
		do
		{
			if (Environment.TickCount > tickCount + timeout)
			{
				return false;
			}
			try
			{
				num += socket.Send(buffer2, offset + num, size - num, SocketFlags.None);
			}
			catch (SocketException ex)
			{
				if (ex.SocketErrorCode == SocketError.WouldBlock || ex.SocketErrorCode == SocketError.IOPending || ex.SocketErrorCode == SocketError.NoBufferSpaceAvailable)
				{
					Thread.Sleep(30);
					continue;
				}
				return false;
			}
		}
		while (num < size);
		return true;
	}

	public void ProcessPendingPacketHeader(ref int bytesToRead, ref int startReadingIndex)
	{
		int num = FULLHEADERSIZE - IndexBufferDataForHeader;
		if (num >= bytesToRead)
		{
			Array.Copy(RecieveBuffer, startReadingIndex, HeaderBuffer, IndexBufferDataForHeader, num);
			PacketLength = BitConverter.ToInt32(HeaderBuffer, 0);
			PacketID = BitConverter.ToInt32(HeaderBuffer, TCPHelper.MSGLENGTH);
			DataBuffer = new byte[PacketLength];
			startReadingIndex += FULLHEADERSIZE;
			bytesToRead -= FULLHEADERSIZE;
			CurrentPcktBState = PacketBufferState.BODY;
		}
		else
		{
			Array.Copy(RecieveBuffer, startReadingIndex, HeaderBuffer, IndexBufferDataForHeader, bytesToRead);
			startReadingIndex += bytesToRead;
			IndexBufferDataForHeader += bytesToRead;
			bytesToRead -= bytesToRead;
		}
	}

	public bool ProcessPacketHeader(ref int bytesToRead, ref int startReadingIndex)
	{
		IndexBufferDataForHeader = 0;
		if (bytesToRead < FULLHEADERSIZE)
		{
			IndexBufferDataForHeader = 0;
			CurrentPcktBState = PacketBufferState.WAITING_HEADER;
			return false;
		}
		Array.Copy(RecieveBuffer, startReadingIndex, HeaderBuffer, 0, FULLHEADERSIZE);
		PacketLength = BitConverter.ToInt32(HeaderBuffer, 0);
		PacketID = BitConverter.ToInt32(HeaderBuffer, TCPHelper.MSGLENGTH);
		DataBuffer = new byte[PacketLength];
		startReadingIndex += FULLHEADERSIZE;
		bytesToRead -= FULLHEADERSIZE;
		CurrentPcktBState = PacketBufferState.BODY;
		return true;
	}

	private void AltRecieve(TcpClient client)
	{
		if (RECIEVING)
		{
			return;
		}
		RECIEVING = true;
		try
		{
			Socket client2 = client.Client;
			client2.BeginReceive(RecieveBuffer, 0, 1024, SocketFlags.None, HandleTCPDataRecieved, client2);
		}
		catch (ObjectDisposedException)
		{
			Disconnect();
		}
		catch (Exception ex2)
		{
			Logger.Log("TCPMainLoop", "AltRecieve: " + ex2.Message);
			try
			{
				Socket client3 = client.Client;
				client3.BeginReceive(RecieveBuffer, 0, 1024, SocketFlags.None, HandleTCPDataRecieved, client3);
			}
			catch (ObjectDisposedException)
			{
				Disconnect();
			}
		}
	}

	public void HandleNewData()
	{
		IsProcessingPacket = false;
		GotHeader = false;
		PacketID = -2;
		PacketLength = 0;
		DataBufferIndex = 0;
		CurrentPcktBState = PacketBufferState.NO_HEADER;
	}

	public bool StripReturnData(IAsyncResult ar)
	{
		try
		{
			Socket socket = (Socket)ar;
			IsProcessingPacket = true;
			int num = socket.EndReceive(ar);
			if (num > 0)
			{
				bool flag = false;
				int sourceIndex = 0;
				int num2 = num;
				if (Encoding.ASCII.GetString(RecieveBuffer, num - TCPHelper.TERMINATELENGTH, TCPHelper.TERMINATELENGTH).IndexOf(TCPHelper.CharacterTerminateString) == 0)
				{
					flag = true;
					num2 -= TCPHelper.TERMINATELENGTH;
				}
				if (!GotHeader)
				{
					GotHeader = true;
					PacketLength = BitConverter.ToInt32(RecieveBuffer, 0);
					PacketID = BitConverter.ToInt32(RecieveBuffer, TCPHelper.MSGLENGTH);
					sourceIndex = TCPHelper.MSGLENGTH + TCPHelper.PACKETIDLENGTH;
					num2 -= TCPHelper.MSGLENGTH + TCPHelper.PACKETIDLENGTH;
					DataBuffer = new byte[PacketLength];
					GotHeader = true;
				}
				Array.Copy(RecieveBuffer, sourceIndex, DataBuffer, DataBufferIndex, num2);
				DataBufferIndex += num2;
				if (flag)
				{
					string cipherText = Encoding.ASCII.GetString(DataBuffer);
					string text = StringCipher.Decrypt(cipherText, TCPRijn, ref TCPRijnKey);
					if (PacketID == -1)
					{
						SpringCommManager.PushProcessManager.PushRequestString(text);
					}
					else
					{
						if (!MsgReturned.ContainsKey(PacketID))
						{
							MsgReturned.Add(PacketID, new TCP_MSG());
						}
						MsgReturned[PacketID].RecievedData = true;
						MsgReturned[PacketID].Data = text;
					}
					HandleNewData();
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("STREAM FAILED::" + ex.Message);
		}
		return true;
	}

	public void ProcessTCPPacketBody(ref int bytesToRead, ref int startReadingIndex)
	{
		string text = Encoding.ASCII.GetString(RecieveBuffer, startReadingIndex, bytesToRead);
		int num = text.IndexOf(TCPHelper.CharacterTerminateString);
		bool flag = false;
		bool flag2 = false;
		if (num > 0)
		{
			flag = true;
			bytesToRead -= TCPHelper.TERMINATELENGTH;
			if (bytesToRead > num)
			{
				flag2 = true;
			}
		}
		int num2 = startReadingIndex;
		int num3 = bytesToRead;
		if (flag2)
		{
			num3 = num;
		}
		Array.Copy(RecieveBuffer, startReadingIndex, DataBuffer, DataBufferIndex, num3);
		DataBufferIndex += num3;
		startReadingIndex += num3;
		bytesToRead -= num3;
		if (flag)
		{
			startReadingIndex += TCPHelper.TERMINATELENGTH;
			string cipherText = Encoding.ASCII.GetString(DataBuffer);
			string text2 = StringCipher.Decrypt(cipherText, TCPRijn, ref TCPRijnKey);
			if (PacketID == -1)
			{
				SpringCommManager.PushProcessManager.PushRequestString(text2);
			}
			else
			{
				lock (MsgReturned)
				{
					if (!MsgReturned.ContainsKey(PacketID))
					{
						MsgReturned.Add(PacketID, new TCP_MSG());
					}
					MsgReturned[PacketID].RecievedData = true;
					MsgReturned[PacketID].Data = text2;
				}
			}
			HandleNewData();
		}
		else
		{
			CurrentPcktBState = PacketBufferState.BODY;
		}
	}

	public bool HandleDataBuffer(ref int bytesToRead, ref int startReadingIndex)
	{
		while (bytesToRead > 0)
		{
			if (CurrentPcktBState == PacketBufferState.NO_HEADER)
			{
				ProcessPacketHeader(ref bytesToRead, ref startReadingIndex);
			}
			if (CurrentPcktBState == PacketBufferState.WAITING_HEADER)
			{
				ProcessPendingPacketHeader(ref bytesToRead, ref startReadingIndex);
			}
			if (CurrentPcktBState == PacketBufferState.BODY)
			{
				ProcessTCPPacketBody(ref bytesToRead, ref startReadingIndex);
			}
		}
		return true;
	}

	public void HandleTCPDataRecieved(IAsyncResult ar)
	{
		Task task = new Task(delegate
		{
			Socket socket = (Socket)ar.AsyncState;
			try
			{
				int startReadingIndex = 0;
				int bytesToRead = socket.EndReceive(ar);
				HandleDataBuffer(ref bytesToRead, ref startReadingIndex);
				if (socket.Connected)
				{
					socket.BeginReceive(RecieveBuffer, 0, 1024, SocketFlags.None, HandleTCPDataRecieved, socket);
				}
			}
			catch (SocketException ex)
			{
				Console.WriteLine(ex.ErrorCode);
				if (ex.ErrorCode == 10035 || ex.ErrorCode == 10060 || ex.ErrorCode == 10064)
				{
					Disconnect(socket);
				}
			}
			catch (Exception ex2)
			{
				try
				{
					Console.WriteLine("TCPMAIN LOOP DATA RECIEVED FAILED::" + ex2);
					Console.WriteLine(ex2.StackTrace);
					if (socket.Connected)
					{
						HandleNewData();
						socket.BeginReceive(RecieveBuffer, 0, 1024, SocketFlags.None, HandleTCPDataRecieved, socket);
					}
					else
					{
						Disconnect(socket);
					}
				}
				catch (Exception)
				{
					Disconnect(socket);
				}
			}
		});
		task.Start();
	}

	private void SendingDataLoop(TcpClient client)
	{
		try
		{
			Socket sock = client.Client;
			sock.ReceiveTimeout = 5000;
			sock.Blocking = true;
			byte[] array = new byte[4];
			NetworkStream stream = client.GetStream();
			ENDIT = true;
			if (SendingThread != null)
			{
				// Thread.Abort is not supported on .NET Core / .NET 5+.
				SendingThread.Interrupt();
				SendingThread.Join(500);
			}
			if (PollThread != null)
			{
				PollThread.Interrupt();
				PollThread.Join(500);
			}
			ENDIT = false;
			PollThread = new Thread((ThreadStart)delegate
			{
				while (Connected)
				{
					if (ENDIT)
					{
						Logger.Log("TCPCALL", "SENDING THREAD NOT EXISTS");
						Disconnect(sock);
						break;
					}
					Thread.Sleep(2000);
					try
					{
						if (sock.Poll(1000, SelectMode.SelectRead) || !sock.Connected)
						{
							Logger.Log("TCPCALL", "POLL END DISCONNECTED");
							Disconnect(sock);
							break;
						}
					}
					catch (Exception ex2)
					{
						Logger.Log("TCPCALL", "POLL ERROR END DISCONNECTED " + ex2.Message);
						Disconnect(sock);
						break;
					}
				}
			});
			PollThread.IsBackground = true;
			PollThread.Start();
			SendingThread = new Thread((ThreadStart)delegate
			{
				while (Connected)
				{
					if (ENDIT)
					{
						Logger.Log("TCPCALL", "SENDING THREAD NOT EXISTS");
						Disconnect(sock);
						return;
					}
					Thread.Sleep(100);
					lock (SendLock)
					{
						while (MsgQueue.Count != 0)
						{
							SentAlready = false;
							TCPMSG tCPMSG = MsgQueue[0];
							MsgQueue.RemoveAt(0);
							TCPSendHandler tCPSendHandler = new TCPSendHandler();
							Logger.Log("TCPCALL", "Sending " + tCPMSG.Size + " to server");
							tCPSendHandler.DoSend(sock, tCPMSG.Buffer, tCPMSG.Offset, tCPMSG.Size, tCPMSG.TimeOut, tCPMSG.PacketNumber);
						}
					}
				}
				try
				{
					Logger.Log("TCPCALL", "SENDING END");
					Disconnect(sock);
				}
				catch
				{
				}
			});
			SendingThread.IsBackground = true;
			SendingThread.Start();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			Logger.Log("TCPCALL", "SENDING END DISCONNECTED");
			Disconnect(client.Client);
		}
	}
}

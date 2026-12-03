using SEngine;
using TinyNiceVikings.Iap;

namespace TinyNiceVikings;

internal class cieptpair
{
	internal static int RejectionThreshold = 2;

	public string RecieptID;

	public VikingsPType purchasetype;

	public int PurcahseWasRejectedByServerThisManyTimes;

	public RecieptStatus status;

	public cieptpair(string _RecieptID, VikingsPType _purchasetype)
	{
		RecieptID = _RecieptID;
		purchasetype = _purchasetype;
		PurcahseWasRejectedByServerThisManyTimes = 0;
		status = RecieptStatus.WaitingForSpringServer;
	}

	public void SetComplete()
	{
		status = RecieptStatus.WasSuccess;
	}

	public void SetRejection()
	{
		status = RecieptStatus.WasRejected;
		PurcahseWasRejectedByServerThisManyTimes++;
	}

	public void Loadcieptpair(Reader reader, ref bool NeedToSynchWithServer)
	{
		reader.ReadInt("r", ref PurcahseWasRejectedByServerThisManyTimes);
		byte _out = 0;
		reader.ReadByte("r", ref _out);
		status = (RecieptStatus)_out;
		if (status == RecieptStatus.WaitingForSpringServer || (status == RecieptStatus.WasRejected && PurcahseWasRejectedByServerThisManyTimes < RejectionThreshold + 1))
		{
			NeedToSynchWithServer = true;
		}
		reader.ReadString("r", ref RecieptID);
		reader.ReadByte("r", ref _out);
		purchasetype = (VikingsPType)_out;
	}

	public void Savecieptpair(Writer writer)
	{
		writer.WriteInt("r", PurcahseWasRejectedByServerThisManyTimes);
		writer.WriteByte("r", (byte)status);
		writer.WriteString("r", RecieptID);
		writer.WriteByte("r", (byte)purchasetype);
	}
}

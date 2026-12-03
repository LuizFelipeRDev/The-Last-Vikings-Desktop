using System.Collections.Generic;
using SEngine;
using TinyNiceVikings.Iap;

namespace TinyNiceVikings;

internal class Reciepts
{
	private List<cieptpair> RecieptList;

	public bool RecieptsNeedVallidation;

	public Reciepts()
	{
		RecieptList = new List<cieptpair>();
	}

	public void PlatformHolderReturnedPuachseOK(string RecieptID, VikingsPType purchasetype)
	{
		cieptpair item = new cieptpair(RecieptID, purchasetype);
		RecieptList.Add(item);
	}

	public void Revallidate()
	{
		for (int i = 0; i < RecieptList.Count; i++)
		{
			if (RecieptList[i].status == RecieptStatus.WaitingForSpringServer || (RecieptList[i].status == RecieptStatus.WasRejected && RecieptList[i].PurcahseWasRejectedByServerThisManyTimes < cieptpair.RejectionThreshold + 1))
			{
				Game1.iapmanager.VallidatePurchaseWithSpringServer(RecieptList[i].RecieptID, RecieptList[i].purchasetype);
			}
		}
	}

	public void PurchaseServerResponse(string RecieptID, bool WasSuccess)
	{
		for (int i = 0; i < RecieptList.Count; i++)
		{
			if (RecieptList[i].RecieptID == RecieptID)
			{
				if (WasSuccess)
				{
					RecieptList[i].SetComplete();
				}
				else
				{
					RecieptList[i].SetRejection();
				}
			}
		}
	}

	public void LoadReciepts(Reader reader)
	{
		RecieptsNeedVallidation = false;
		RecieptList = new List<cieptpair>();
		int _out = 0;
		reader.ReadInt("r", ref _out);
		for (int i = 0; i < _out; i++)
		{
			cieptpair cieptpair2 = new cieptpair(" ", VikingsPType.None);
			cieptpair2.Loadcieptpair(reader, ref RecieptsNeedVallidation);
			RecieptList.Add(cieptpair2);
		}
	}

	public void SaveReciepts(Writer writer)
	{
		writer.WriteInt("r", RecieptList.Count);
		for (int i = 0; i < RecieptList.Count; i++)
		{
			RecieptList[i].Savecieptpair(writer);
		}
	}
}

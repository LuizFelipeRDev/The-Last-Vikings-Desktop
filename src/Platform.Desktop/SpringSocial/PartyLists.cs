using System.Collections.Generic;

namespace SpringSocial.Friends;

public class PartyLists
{
	private List<PartyList> partylists;

	public PartyLists()
	{
		partylists = new List<PartyList>();
	}

	public PartyList GetThisParty(Spring.Comms.PartyType partytype, out bool HasThisList)
	{
		for (int i = 0; i < partylists.Count; i++)
		{
			if (partylists[i].partyType == partytype)
			{
				HasThisList = true;
				return partylists[i];
			}
		}
		HasThisList = false;
		return null;
	}

	public void ReplaceThisPixID(string OldUID, string NewUID)
	{
	}
}

public class PartyList
{
	public Spring.Comms.PartyType partyType;

	public List<PartyPerson> partypeople;

	public PartyList(Spring.Comms.PartyType _partyType)
	{
		partyType = _partyType;
		partypeople = new List<PartyPerson>();
	}

	public int GetPlayerCount() => partypeople.Count;

	public void ReplaceThisPixID(string OldUID, string NewUID) { }
}

public class PartyPerson
{
	public string PixonaUID;

	public PartyPerson(string _PixonaUID)
	{
		PixonaUID = _PixonaUID;
	}
}

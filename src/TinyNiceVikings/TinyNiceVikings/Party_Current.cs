using System.Collections.Generic;
using SEngine;

namespace TinyNiceVikings;

internal class Party_Current
{
	public List<PartyMember> partymembers;

	public string PartyID;

	public bool PlayerIsPartyLeader;

	public Party_Current()
	{
		partymembers = new List<PartyMember>();
	}

	public void LoadParty_Current(Reader reader)
	{
		partymembers = new List<PartyMember>();
		int _out = 0;
		reader.ReadInt("p", ref _out);
		reader.ReadBool("p", ref PlayerIsPartyLeader);
		for (int i = 0; i < partymembers.Count; i++)
		{
			partymembers[i].LoadPartyMember(reader);
		}
	}

	public void SaveParty(Writer writer)
	{
		writer.WriteInt("p", partymembers.Count);
		writer.WriteBool("p", PlayerIsPartyLeader);
		for (int i = 0; i < partymembers.Count; i++)
		{
			partymembers[i].SavePartyMeber(writer);
		}
	}
}

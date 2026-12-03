using SEngine;

namespace TinyNiceVikings;

internal class PartyMember
{
	public string VikingUID;

	public bool IsPartyLeader;

	public string DisplayName;

	public void SavePartyMeber(Writer writer)
	{
		writer.WriteString("p", VikingUID);
		writer.WriteBool("p", IsPartyLeader);
		writer.WriteString("p", DisplayName);
	}

	public void LoadPartyMember(Reader reader)
	{
		reader.ReadString("p", ref VikingUID);
		reader.ReadBool("p", ref IsPartyLeader);
		reader.ReadString("p", ref DisplayName);
	}
}

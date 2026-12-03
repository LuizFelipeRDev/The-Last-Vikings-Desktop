using SEngine;
using Spring.Comms;

namespace TinyNiceVikings.Network.Social;

internal class Social_ID_Pair
{
	public SocialType socialsignintype;

	public string Social_UID;

	private bool HasBeenRgisteredOnServer;

	public string AccessToken;

	public string DisplayName;

	public Social_ID_Pair()
	{
	}

	public Social_ID_Pair(SocialType _socialtype, string _Social_UID)
	{
		Social_UID = _Social_UID;
		socialsignintype = _socialtype;
	}

	public void SaveThisSocial(Writer writer, bool IsLocalPlayer = true)
	{
		writer.WriteString("p", Social_UID);
		writer.WriteByte("p", (byte)socialsignintype);
		if (IsLocalPlayer)
		{
			writer.WriteBool("p", HasBeenRgisteredOnServer);
		}
	}

	public void SetHasBeenRgisteredOnServer(bool SetToThis)
	{
		HasBeenRgisteredOnServer = SetToThis;
	}

	public bool GetHasBeenRgisteredOnServer()
	{
		return HasBeenRgisteredOnServer;
	}

	public void LoadThisSocial(Reader reader, bool IsLocalPlayer = true)
	{
		reader.ReadString("p", ref Social_UID);
		byte _out = 0;
		reader.ReadByte("p", ref _out);
		socialsignintype = (SocialType)_out;
		if (IsLocalPlayer)
		{
			reader.ReadBool("p", ref HasBeenRgisteredOnServer);
		}
	}

	public void SaveV35(Writer writer)
	{
		writer.WriteString("s", AccessToken);
	}

	public void LoadV35(Reader reader)
	{
		reader.ReadString("s", ref AccessToken);
	}

	public void SaveV36(Writer writer)
	{
		writer.WriteString("s", DisplayName);
	}

	public void LoadV36(Reader reader)
	{
		reader.ReadString("s", ref DisplayName);
	}
}

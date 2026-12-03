using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Events.PartyManagement.PartyMember;

internal class PartyMemberDisplay
{
	public string NameOfPlayer;

	private bool IsClanMaster;

	private static Crown crown;

	private static bool UpdatedCrownThisFrame;

	private bool IsLocalPlayer;

	private PartyFrame clanframe;

	public Vector2 Location;

	public bool IsEmptySlot;

	private PartyMemberName partymembername;

	public PartyMemberDisplay(string Name, bool _IsLocalPlayer, bool _IsClanMaster, bool _IsEmptySlot)
	{
		IsEmptySlot = _IsEmptySlot;
		clanframe = new PartyFrame(_IsLocalPlayer, _IsEmptySlot);
		if (crown == null)
		{
			crown = new Crown();
		}
		IsLocalPlayer = _IsLocalPlayer;
		IsClanMaster = _IsClanMaster;
		NameOfPlayer = Name;
		partymembername = new PartyMemberName(_IsLocalPlayer, NameOfPlayer, _IsEmptySlot);
	}

	public bool UpdateClanMemberDisplay(Vector2 Offset, float DeltaTime, Player player)
	{
		bool result = clanframe.UpdateClanFrame(player, Offset + Location);
		if (!UpdatedCrownThisFrame)
		{
			UpdatedCrownThisFrame = true;
			crown.UpdateCrown();
		}
		return result;
	}

	public void DrawClanMemberDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		clanframe.DrawClanFrame(pointspritebatch, Offset + Location);
		partymembername.DrawPartyMemberName(pointspritebatch, Offset + Location);
		UpdatedCrownThisFrame = false;
		if (IsClanMaster)
		{
			crown.DrawCrown(pointspritebatch, Offset + Location);
		}
	}
}

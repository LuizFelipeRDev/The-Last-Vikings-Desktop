using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Events.PartyManagement;
using TinyNiceVikings.Events.PartyManagement.PartyMember;

namespace TinyNiceVikings.Events.ClanManagement;

internal class PartyMemberGrid
{
	private Vector2 GridOrigin;

	private List<PartyMemberDisplay> partymembers;

	public PartyMemberGrid(Player player, Vector2 _GridOrigin)
	{
		GridOrigin = _GridOrigin;
		partymembers = new List<PartyMemberDisplay>();
		PartyMemberDisplay item = new PartyMemberDisplay(player.socialData.GetMainDisplayName(), _IsLocalPlayer: true, player.party.PlayerIsPartyLeader, _IsEmptySlot: false);
		partymembers.Add(item);
		int num = 1;
		for (int i = 0; i < player.party.partymembers.Count; i++)
		{
			item = new PartyMemberDisplay(player.friendslist.FindThisFriendsUserName(player.party.partymembers[i].VikingUID, out var FoundThisFriend), _IsLocalPlayer: false, player.party.partymembers[i].IsPartyLeader, _IsEmptySlot: false);
			if (FoundThisFriend)
			{
				partymembers.Add(item);
			}
		}
		for (int j = partymembers.Count; j < PartyManagementManager.PartyCapacity; j++)
		{
			item = new PartyMemberDisplay("INVITE", _IsLocalPlayer: false, _IsClanMaster: false, _IsEmptySlot: true);
			partymembers.Add(item);
		}
		for (int k = 0; k < partymembers.Count; k++)
		{
			partymembers[k].Location.Y = k * 100;
		}
	}

	public int UpdatePartyMemberGrid(float DeltaTime, Player player, Vector2 Offset)
	{
		int result = -1;
		if (!FlagSettings.BlockEventParties)
		{
			for (int i = 0; i < partymembers.Count; i++)
			{
				if (partymembers[i].UpdateClanMemberDisplay(GridOrigin + Offset, DeltaTime, player) && Offset.X == 0f)
				{
					result = i;
				}
			}
		}
		return result;
	}

	public void DrawPartyMemberGrid(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!FlagSettings.BlockEventParties)
		{
			for (int i = 0; i < partymembers.Count; i++)
			{
				partymembers[i].DrawClanMemberDisplay(pointspritebatch, GridOrigin + Offset);
			}
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;

namespace TinyNiceVikings.Events.PartyManagement.PartyAction;

internal class PartyActionManager
{
	public Vector2 SidewaysOffset;

	private LerpHandler_Float lerper;

	private bool Active;

	private PartyActionTextManager partyactiontextmanager;

	private PartyModifyState modifystate;

	private string Vik_UIDOfSelectedPlayer;

	private string DisplayNameOfSelectedPlayer;

	private string PartyLeaderName;

	private string PartyLeaderUID;

	private PartyActionMenuButtons partybuttons;

	private FriendPickerForParty friendpicker;

	private bool FriendPickerIsActive;

	public PartyActionManager()
	{
		SidewaysOffset = new Vector2(0f, 0f);
		lerper = new LerpHandler_Float();
		Active = false;
		lerper.SetLerp(SetStartingSize: true, 0f, 0f, 3f);
		friendpicker = new FriendPickerForParty();
		FriendPickerIsActive = false;
	}

	public void ActivatePartyAction(Player player, int IndexTapped)
	{
		Active = true;
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		bool HasThisID = false;
		player.socialData.GetThisUID(SocialType.Facebook, out HasThisID);
		PartyLeaderName = "Party Leader";
		if (player.party.PlayerIsPartyLeader)
		{
			PartyLeaderUID = player.socialData.GetThisUID(SocialType.Vikings_UID, out var _);
			PartyLeaderName = player.socialData.GetMainDisplayName();
		}
		for (int i = 0; i < player.party.partymembers.Count; i++)
		{
			if (player.party.partymembers[i].IsPartyLeader)
			{
				PartyLeaderUID = player.party.partymembers[i].VikingUID;
				PartyLeaderName = player.party.partymembers[i].DisplayName;
			}
		}
		if (IndexTapped == 0)
		{
			Vik_UIDOfSelectedPlayer = player.socialData.GetThisUID(SocialType.Vikings_UID, out var _);
			DisplayNameOfSelectedPlayer = player.socialData.GetMainDisplayName();
			if (player.party.PlayerIsPartyLeader)
			{
				modifystate = PartyModifyState.SelectedPlayer_LocalPlayerIsPartyLeader;
			}
			else
			{
				modifystate = PartyModifyState.SelectedPlayer_PlayerisNOTPatyLeader;
			}
			if (player.party.partymembers.Count == 0)
			{
				modifystate = PartyModifyState.SelectedPlayer_PlayerIsOnlyPartyMember;
			}
		}
		else if (IndexTapped < player.party.partymembers.Count + 1)
		{
			Vik_UIDOfSelectedPlayer = player.party.partymembers[IndexTapped - 1].VikingUID;
			DisplayNameOfSelectedPlayer = player.party.partymembers[IndexTapped - 1].DisplayName;
			if (player.party.partymembers[IndexTapped - 1].IsPartyLeader)
			{
				modifystate = PartyModifyState.SelectedOtherPlayer_LocalPlayerIsPartyLeader;
			}
			else
			{
				modifystate = PartyModifyState.SelectedOtherPlayer_LocalPlayerIsNOTPartyLeader;
			}
		}
		else if (player.party.PlayerIsPartyLeader)
		{
			modifystate = PartyModifyState.SelectedEmptySlot_PlayerIsPartyLeader;
		}
		else
		{
			modifystate = PartyModifyState.SelectedEmptySlot_PlayerIsNotPartyLeader;
		}
		partyactiontextmanager = new PartyActionTextManager(modifystate, player, OtherPlayerIsFriend: true, DisplayNameOfSelectedPlayer, PartyLeaderName, player.party.partymembers.Count > 0, HasThisID);
		partybuttons = new PartyActionMenuButtons(modifystate, player.party.partymembers.Count > 0, HasThisID);
	}

	public void UpdatePartyActionManager(Player player, float DeltaTime, out bool TransionBackFromSubScreen)
	{
		TransionBackFromSubScreen = false;
		if (!Active)
		{
			return;
		}
		if (FriendPickerIsActive)
		{
			friendpicker.UpdateFriendPickerForParty(DeltaTime, player);
		}
		else
		{
			partybuttons.UpdatePartyActionMenuButtons(DeltaTime, player, lerper.Value < -1000f, out TransionBackFromSubScreen);
			if (lerper.Value < -1000f && TransionBackFromSubScreen)
			{
				lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
				partyactiontextmanager.Exit();
				TransionBackFromSubScreen = true;
			}
			lerper.UpdateLerpHandler(DeltaTime);
			partyactiontextmanager.UpdatePartyActionTextManager(DeltaTime, player);
		}
		SidewaysOffset = new Vector2(lerper.Value, 0f);
	}

	public void DrawPartyActionManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			partyactiontextmanager.DrawPartyActionTextManager(pointspritebatch, Offset);
			Offset.X += 1024f;
			partybuttons.DrawPartyActionMenuButtons(pointspritebatch, SidewaysOffset + Offset);
		}
	}
}

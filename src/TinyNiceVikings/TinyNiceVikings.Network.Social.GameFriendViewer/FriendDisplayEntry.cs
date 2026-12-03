using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class FriendDisplayEntry : GameObject
{
	public string DisplayName;

	public string UID;

	private FriendDisplayEntryBox[] entries;

	private Vector2 VerticalBaseOffset;

	public LerpHandler_Float lerper;

	private float LerpMultiplier;

	public bool FriendIsSelected;

	public bool IsLocked;

	public bool IsAlly;

	public Friend_tlv Friend_Ref;

	private bool IsHeading;

	public FriendDisplayEntry(Friend_tlv friend, int VerticalIndex, bool HasCheckBox, bool HasClan, Player player)
	{
		IsAlly = false;
		Friend_Ref = friend;
		LerpMultiplier = 1f;
		if (VerticalIndex % 2 == 0)
		{
			LerpMultiplier = -1f;
		}
		VerticalBaseOffset.Y = (float)(VerticalIndex + 1) * FriendDisplayEntryBox.HeightOfEntry;
		VerticalBaseOffset.Y += FriendDisplayEntryBox.HeightOfEntry * 0.5f;
		DisplayName = friend.CurrentDisplayName;
		UID = friend.GetThisUID(SocialType.Vikings_UID, out var _);
		entries = new FriendDisplayEntryBox[GetCount(HasCheckBox, HasClan)];
		for (int i = 0; i < entries.Length; i++)
		{
			FriendEntryBoxType boxtype = (FriendEntryBoxType)i;
			if (i == 2 && HasClan)
			{
				boxtype = FriendEntryBoxType.Clan;
			}
			else if (i > 2)
			{
				boxtype = FriendEntryBoxType.CheckBox;
			}
			entries[i] = new FriendDisplayEntryBox(boxtype, i, VerticalIndex, IsHeading: false, HasCheckBox, HasClan, friend, player);
		}
		SetLerp();
	}

	public void SetAlly(bool ActivateAlly)
	{
		if (!IsAlly && ActivateAlly)
		{
			IsAlly = true;
			for (int i = 0; i < entries.Length; i++)
			{
				if (entries[i].entryboxtype == FriendEntryBoxType.Name)
				{
					entries[i].entrycontent.Text = DisplayName + ": ALLY";
				}
			}
		}
		else
		{
			if (!IsAlly || ActivateAlly)
			{
				return;
			}
			IsAlly = false;
			for (int j = 0; j < entries.Length; j++)
			{
				if (entries[j].entryboxtype == FriendEntryBoxType.Name)
				{
					entries[j].entrycontent.Text = DisplayName;
				}
			}
		}
	}

	public void LockThisIndex()
	{
		IsLocked = true;
	}

	private void SetLerp()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public FriendDisplayEntry(bool _IsHeading, bool HasCheckBox, bool HasClan, Player player)
	{
		IsHeading = _IsHeading;
		entries = new FriendDisplayEntryBox[GetCount(HasCheckBox, HasClan)];
		for (int i = 0; i < entries.Length; i++)
		{
			FriendEntryBoxType boxtype = (FriendEntryBoxType)i;
			if (i == 2 && HasClan)
			{
				boxtype = FriendEntryBoxType.Clan;
			}
			else if (i > 2)
			{
				boxtype = FriendEntryBoxType.CheckBox;
			}
			entries[i] = new FriendDisplayEntryBox(boxtype, i, 0, IsHeading: true, HasCheckBox, HasClan, null, player);
		}
		VerticalBaseOffset.Y += FriendDisplayEntryBox.HeightOfEntry * 0.5f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -150f, 0f, 3f);
		LerpMultiplier = 1f;
	}

	public bool UpdateFriendDisplayEntry(float DeltaTime, Player player, Vector2 Offset)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		bool result = false;
		for (int i = 0; i < entries.Length; i++)
		{
			if (entries[i].entryboxtype == FriendEntryBoxType.CheckBox && !IsLocked && entries[i].UpdateCheckBox(Offset + VerticalBaseOffset, player, DeltaTime))
			{
				result = true;
			}
		}
		return result;
	}

	public void ActivateCheckBox(bool Activate = true)
	{
		for (int i = 0; i < entries.Length; i++)
		{
			if (entries[i].entryboxtype == FriendEntryBoxType.CheckBox)
			{
				entries[i].entrycontent.checkbox.SetTicked(Activate);
				FriendIsSelected = Activate;
			}
		}
	}

	private int GetCount(bool HasCheckBox, bool HasClan)
	{
		int num = 3;
		if (HasCheckBox)
		{
			num++;
		}
		if (HasClan)
		{
			num++;
		}
		return num;
	}

	public void DrawFriendDisplayEntry(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Vector2 vector = new Vector2(lerper.Value * LerpMultiplier, 0f);
		if (IsHeading)
		{
			vector = new Vector2(0f, lerper.Value);
		}
		for (int i = 0; i < entries.Length; i++)
		{
			entries[i].DrawFriendDisplayEntryBox(pointspritebatch, Offset + VerticalBaseOffset + vector, IsLocked);
		}
	}
}

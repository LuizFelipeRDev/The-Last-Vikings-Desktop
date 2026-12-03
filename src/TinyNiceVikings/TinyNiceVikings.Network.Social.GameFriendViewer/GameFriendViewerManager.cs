using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Network.Social.GameFriendViewer.HintText;
using TinyNiceVikings.Network.Social.GameFriendViewer.SelectedFriendNames;

namespace TinyNiceVikings.Network.Social.GameFriendViewer;

internal class GameFriendViewerManager
{
	public List<FriendDisplayEntry> friends;

	private FriendDisplayEntry Heading;

	private Vector2 DragOffset;

	private float DragLimit;

	private bool CanDrag;

	private int MaximumSelectedCheckBoxes;

	private int CurrentlySelectedPlayers;

	private SelectedFriendNamesManager selectedfriendsframe;

	private bool Exiting;

	public bool friendviewermanager;

	public bool IsGoingForward;

	public bool IsGoingBack;

	private int SelectedNemesisIndex;

	private QuestionMarkButtonHolder questionmark;

	private bool UseQuestionMark;

	private FRIENDSLISTVIEWERTYPE thisviewtype;

	public SocialHintTextManager socialhinttext;

	public GameFriendViewerManager(Player player, FRIENDSLISTVIEWERTYPE thismode, int _SelectedNemesisIndex)
	{
		socialhinttext = new SocialHintTextManager();
		thisviewtype = thismode;
		SelectedNemesisIndex = _SelectedNemesisIndex;
		selectedfriendsframe = new SelectedFriendNamesManager(thismode);
		if (player.friendslist.SortAlphabetically())
		{
		}
		bool hasClan = false;
		bool hasCheckBox = false;
		if (thismode == FRIENDSLISTVIEWERTYPE.SelectOnUserForBattle || thismode == FRIENDSLISTVIEWERTYPE.SelectNemesis)
		{
			hasCheckBox = true;
			MaximumSelectedCheckBoxes = 1;
		}
		Heading = new FriendDisplayEntry(_IsHeading: true, hasCheckBox, hasClan, player);
		friends = new List<FriendDisplayEntry>();
		for (int i = 0; i < player.friendslist.friends.Count; i++)
		{
			FriendDisplayEntry item = new FriendDisplayEntry(player.friendslist.friends[i], i, hasCheckBox, hasClan, player);
			friends.Add(item);
		}
		switch (thismode)
		{
		case FRIENDSLISTVIEWERTYPE.SelectNemesis:
			LockSelectedNemesi(player);
			questionmark = new QuestionMarkButtonHolder();
			UseQuestionMark = true;
			selectedfriendsframe.SetUpNemesisView(player, SelectedNemesisIndex);
			break;
		case FRIENDSLISTVIEWERTYPE.SelectOnUserForBattle:
		{
			if (!player.playerpvpinfo.HasAlly)
			{
				break;
			}
			for (int j = 0; j < friends.Count; j++)
			{
				if (friends[j].UID == player.playerpvpinfo.AllyUID)
				{
					friends[j].IsLocked = true;
					friends[j].SetAlly(ActivateAlly: true);
				}
			}
			break;
		}
		}
		float num = (float)(friends.Count + 1) * FriendDisplayEntryBox.HeightOfEntry;
		num *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		num -= Sengine.ReferenceScreenRes.Y - 200f;
		if (num > 0f)
		{
			DragLimit = num;
			CanDrag = true;
		}
	}

	private void LockSelectedNemesi(Player player)
	{
		int num = 0;
		if (!player.playerpvpinfo.HasSelectedANemesis)
		{
			return;
		}
		for (int i = 0; i < friends.Count; i++)
		{
			if (friends[i].UID == player.playerpvpinfo.SelectedNemesisUID)
			{
				if (SelectedNemesisIndex == 0)
				{
					SelectThisIndex(i);
				}
				else
				{
					LockThisIndex(i);
				}
			}
			if (player.playerpvpinfo.SecondaryNemesisIDs.Count > 0 && player.playerpvpinfo.SecondaryNemesisIDs[0] == friends[i].UID)
			{
				if (SelectedNemesisIndex == 1)
				{
					SelectThisIndex(i);
				}
				else
				{
					LockThisIndex(i);
				}
			}
			if (player.playerpvpinfo.SecondaryNemesisIDs.Count > 1 && player.playerpvpinfo.SecondaryNemesisIDs[1] == friends[i].UID)
			{
				if (SelectedNemesisIndex == 2)
				{
					SelectThisIndex(i);
				}
				else
				{
					LockThisIndex(i);
				}
			}
		}
	}

	public bool UpdateGameFriendViewerManager(float DeltaTime, Player player)
	{
		bool result = false;
		socialhinttext.UpdateSocialHintTextManager(DeltaTime, player, thisviewtype);
		if (CanDrag)
		{
			DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, 0f - DragLimit, 0f, DragOffset.Y);
		}
		Heading.UpdateFriendDisplayEntry(DeltaTime, player, Vector2.Zero);
		for (int i = 0; i < friends.Count; i++)
		{
			if (!friends[i].UpdateFriendDisplayEntry(DeltaTime, player, DragOffset))
			{
				continue;
			}
			bool wasSelection = false;
			if (friends[i].FriendIsSelected)
			{
				friends[i].ActivateCheckBox(Activate: false);
				CurrentlySelectedPlayers--;
			}
			else if (CurrentlySelectedPlayers < MaximumSelectedCheckBoxes)
			{
				wasSelection = true;
				SelectThisIndex(i);
			}
			else if (MaximumSelectedCheckBoxes == CurrentlySelectedPlayers)
			{
				for (int j = 0; j < friends.Count; j++)
				{
					friends[j].ActivateCheckBox(Activate: false);
				}
				wasSelection = true;
				friends[i].ActivateCheckBox();
				CurrentlySelectedPlayers = 1;
			}
			selectedfriendsframe.NewPlayerSelectedOrUnselected(wasSelection, friends[i].Friend_Ref.CurrentDisplayName, CurrentlySelectedPlayers);
		}
		if (UseQuestionMark && questionmark.UpdateQuestionMarkButtonHolder(DeltaTime, player))
		{
			socialhinttext.Activate(thisviewtype);
		}
		selectedfriendsframe.UpdateSelectedFriendNamesManager(DeltaTime, player, out var GoBack, out var GoForwards);
		if ((GoBack || GoForwards) && !Exiting)
		{
			Exiting = true;
			IsGoingForward = GoForwards;
			IsGoingBack = GoBack;
			for (int k = 0; k < friends.Count; k++)
			{
				friends[k].Exit();
			}
			Heading.Exit();
			if (UseQuestionMark)
			{
				questionmark.LerpOff();
			}
		}
		if (Exiting)
		{
			if (friends.Count > 0)
			{
				if (friends[0].lerper.Value <= -1000f)
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	private void SelectThisIndex(int Index)
	{
		friends[Index].ActivateCheckBox();
		CurrentlySelectedPlayers++;
	}

	private void LockThisIndex(int Index)
	{
		friends[Index].LockThisIndex();
	}

	public void DrawGameFriendViewerManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < friends.Count; i++)
		{
			friends[i].DrawFriendDisplayEntry(pointspritebatch, DragOffset);
		}
		Heading.DrawFriendDisplayEntry(pointspritebatch, DragOffset);
		selectedfriendsframe.DrawSelectedFriendNamesManager(pointspritebatch);
		if (UseQuestionMark)
		{
			questionmark.DrawQuestionMarkButtonHolder(pointspritebatch);
		}
		socialhinttext.DrawSocialHintTextManager(pointspritebatch);
	}
}

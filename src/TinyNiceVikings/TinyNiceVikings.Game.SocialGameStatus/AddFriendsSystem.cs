using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OldSocial.Facebook;
using SEngine.Localization;
using TinyNiceVikings.Game.SocialGameStatus.AddFriends;
using TinyNiceVikings.Game.SocialGameStatus.AddFriends.AddFriendsMessage;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;

namespace TinyNiceVikings.Game.SocialGameStatus;

internal class AddFriendsSystem
{
	private enum CurrentFriendsgetterStatus
	{
		Init,
		WaitingForFaceBook,
		WaitingForFriendsToGetVikingUID,
		DisplayingMessage
	}

	internal static bool IsWaitingForVikingIDentifiers;

	private CurrentFriendsgetterStatus currentstatus;

	private GetVikingIDManager getvikingsIDmanager;

	private VikingFriendIDRequestMessageHandler messagehandler;

	private int oldFriends;

	public AddFriendsSystem(Player player)
	{
		currentstatus = CurrentFriendsgetterStatus.Init;
		IsWaitingForVikingIDentifiers = false;
	}

	public bool UpdateAddFriendsSystem(Player player, float DeltaTime)
	{
		bool result = false;
		if (currentstatus == CurrentFriendsgetterStatus.Init)
		{
			VikingFacebookHandler.OpenFriendPicker(player);
			currentstatus = CurrentFriendsgetterStatus.WaitingForFaceBook;
			oldFriends = player.friendslist.friends.Count;
		}
		if (currentstatus == CurrentFriendsgetterStatus.WaitingForFaceBook && !VikingFacebookHandler.WaitingForFaceBooFreidnPicker)
		{
			if (VikingFacebookHandler.exitcode == OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE.CANCELLED || VikingFacebookHandler.exitcode == OldSocial.Facebook.FRIEND_PICKER_EXIT_CODE.ERROR)
			{
				messagehandler = new VikingFriendIDRequestMessageHandler("Friend selection was cancelled, your friends list is unaffected!", "cancelled");
				currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
			}
			else if (VikingFacebookHandler.SelectedFacebookFriends != null && VikingFacebookHandler.SelectedFacebookFriends.Count == 0)
			{
				if (player.friendslist.friends.Count > 0)
				{
					for (int num = player.friendslist.friends.Count - 1; num > -1; num--)
					{
					}
					messagehandler = new VikingFriendIDRequestMessageHandler(Localization.GetText(334), Localization.GetText(331));
				}
				else
				{
					messagehandler = new VikingFriendIDRequestMessageHandler("YOUR FRIENDS HAVE TO BE PLAYING THE LAST VIKINGS TO BE ADDED, IF NONE OF YOUR FRIENDS ARE PLAYING THE LAST VIKINGS THEN THERE WILL BE NO ONE TO ADD. YOU CAN TRY TELLING YOUR FRIENDS ABOUT THE GAME", "NO FRIENDS ADDED");
				}
				currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
			}
			else
			{
				currentstatus = CurrentFriendsgetterStatus.WaitingForFriendsToGetVikingUID;
				getvikingsIDmanager = new GetVikingIDManager(player, VikingFacebookHandler.SelectedFacebookFriends, out var DidStartRequest, out var NoNewFriendsToAdd, out var friendsthatweredeleted);
				if (!DidStartRequest)
				{
					if (NoNewFriendsToAdd && friendsthatweredeleted <= 0)
					{
						messagehandler = new VikingFriendIDRequestMessageHandler(Localization.GetText(334), Localization.GetText(331));
						currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
					}
					else if (friendsthatweredeleted > 0 && NoNewFriendsToAdd)
					{
						if (friendsthatweredeleted == 1)
						{
							messagehandler = new VikingFriendIDRequestMessageHandler("Your friends list has been updated, " + friendsthatweredeleted + " person was removed from your friends list", "Friend Removed");
						}
						else
						{
							messagehandler = new VikingFriendIDRequestMessageHandler("Your friends list has been updated, " + friendsthatweredeleted + " people were removed from your friends list", "Friends Removed");
						}
						currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
					}
					else
					{
						messagehandler = new VikingFriendIDRequestMessageHandler("THERE WAS A PROBLEM ADDING YOUR FRIENDS, THE GAME WILL AUTOMATICALLY TRY AGAIN LATER", "ERROR ADDING FRIENDS");
						currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
					}
				}
				else if (NoNewFriendsToAdd)
				{
					messagehandler = new VikingFriendIDRequestMessageHandler("No New Friends Were Added to your friends list!", "No New Friends Detected");
					currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
				}
				else
				{
					List<Friend_tlv> friends = player.friendslist.friends;
					messagehandler = new VikingFriendIDRequestMessageHandler(friends.Count - oldFriends + " new friends have been added!!", "New Friends Detected!");
					currentstatus = CurrentFriendsgetterStatus.DisplayingMessage;
				}
			}
		}
		if (currentstatus == CurrentFriendsgetterStatus.WaitingForFriendsToGetVikingUID)
		{
			result = getvikingsIDmanager.UpdateGetVikingIDManager(DeltaTime, player);
		}
		if (currentstatus == CurrentFriendsgetterStatus.DisplayingMessage)
		{
			result = messagehandler.UpdateUpdateMessageHandler(DeltaTime, player);
		}
		return result;
	}

	public void DrawAddFriendsSystem(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (currentstatus == CurrentFriendsgetterStatus.Init)
		{
		}
		if (currentstatus == CurrentFriendsgetterStatus.WaitingForFriendsToGetVikingUID)
		{
			getvikingsIDmanager.DrawGetVikingIDManager(pointspritebatch, Offset);
		}
		if (currentstatus == CurrentFriendsgetterStatus.DisplayingMessage)
		{
			messagehandler.DrawUpdateMessageHandler(pointspritebatch, Offset);
		}
	}
}

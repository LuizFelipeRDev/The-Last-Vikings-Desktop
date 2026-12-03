using System.Collections.Generic;
using Spring.Comms;
using SpringSocial.Facebook;
using TinyNiceVikings.Server;

namespace TinyNiceVikings.Network.Friends;

internal class GetPixonaAndVikingIDRequestManager
{
	public delegate void DEL_ServerResondedToGetPixonaAndVikingIDRequest(GetIDResponse getidresponse);

	public GetIDResponse response;

	public bool WaitingForResponse;

	public bool HasGotResponse;

	public GetPixonaAndVikingIDRequestManager(Player player, List<FacebookUser> facebookIDentifiers, out bool DidStartRequest, out bool NoNewFriendsToAdd, out int friendsthatweredeleted)
	{
		DidStartRequest = false;
		NoNewFriendsToAdd = false;
		friendsthatweredeleted = 0;
		if (WaitingForResponse)
		{
			return;
		}
		DidStartRequest = true;
		HasGotResponse = false;
		bool[] array = new bool[player.friendslist.friends.Count];
		bool[] array2 = new bool[facebookIDentifiers.Count];
		List<FacebookUser> list = new List<FacebookUser>();
		for (int i = 0; i < player.friendslist.friends.Count; i++)
		{
			for (int j = 0; j < facebookIDentifiers.Count; j++)
			{
				if (facebookIDentifiers[j].id == player.friendslist.friends[i].GetThisUID(SocialType.Facebook, out var HasThisID) && HasThisID)
				{
					array2[j] = true;
					player.friendslist.friends[i].GetThisUID(SocialType.Vikings_UID, out var _);
					list.Add(facebookIDentifiers[j]);
					array[i] = true;
					if (player.friendslist.friends[i].CurrentDisplayName != facebookIDentifiers[j].name)
					{
						player.friendslist.friends[i].CurrentDisplayName = facebookIDentifiers[j].name;
					}
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			for (int num = facebookIDentifiers.Count - 1; num > -1; num--)
			{
				if (list[k] == facebookIDentifiers[num])
				{
					facebookIDentifiers.RemoveAt(num);
					break;
				}
			}
		}
		for (int num2 = array.Length - 1; num2 > -1; num2--)
		{
			if (!array[num2])
			{
			}
		}
		if (facebookIDentifiers.Count == 0)
		{
			NoNewFriendsToAdd = true;
			DidStartRequest = false;
			return;
		}
		GetID_Request getID_Request = new GetID_Request();
		for (int l = 0; l < facebookIDentifiers.Count; l++)
		{
			bool flag = false;
			for (int m = 0; m < player.friendslist.friends.Count; m++)
			{
				bool HasThisID3;
				string thisUID = player.friendslist.friends[m].GetThisUID(SocialType.Facebook, out HasThisID3);
				if (HasThisID3 && facebookIDentifiers[l].id == thisUID)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				player.friendslist.AddFacebookFriend(facebookIDentifiers[l]);
			}
			getID_Request.FacebookIDentifiers.Add(facebookIDentifiers[l].id);
		}
		WaitingForResponse = true;
		DoGetSocialDataFromFaceID doGetSocialDataFromFaceID = new DoGetSocialDataFromFaceID(getID_Request, player, ServerResondedToGetPixonaAndVikingIDRequest);
	}

	private void EGGONELOOKHERE_RequestVikikngAndPixonaIDsFromServer(DEL_ServerResondedToGetPixonaAndVikingIDRequest outdelegate)
	{
	}

	public void ServerResondedToGetPixonaAndVikingIDRequest(GetIDResponse getidresponse)
	{
		WaitingForResponse = false;
		response = getidresponse;
		HasGotResponse = true;
	}
}

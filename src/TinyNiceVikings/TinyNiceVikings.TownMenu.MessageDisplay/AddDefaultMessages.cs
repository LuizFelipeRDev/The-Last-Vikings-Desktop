using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class AddDefaultMessages
{
	internal static void AddNoInternetMessage(Player player)
	{
		List<string> list = new List<string>();
		list.Add(Localization.GetText(1874));
		MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, Localization.GetText(1708));
		PendingMessages.AddNewmessage(messageToAdd, player);
	}

	internal static void AddPurchaseErrorMessage(Player player)
	{
		List<string> list = new List<string>();
		list.Add(Localization.GetText(1876));
		MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, Localization.GetText(1877));
		PendingMessages.AddNewmessage(messageToAdd, player);
	}

	internal static List<string> getPartyRequest(Player player, Message_PartyRequestPlayer message)
	{
		List<string> list = new List<string>();
		list.Add(message.DisplayNameOfPlayerMakingRequest + " HAS ASKED YOU TO JOIN THEIR EVENT PARTY!~~BY JOINING FORCES YOU CAN COMBINE YOUR SCORES IN THE EVENTS! THIS GIVES YOU A GREATER CHANCE OF REACHING THE TOP OF THE LADERBOARDS AND EARNING SPECIAL REWARDS!");
		if (player.party.PlayerIsPartyLeader && player.party.partymembers.Count > 0)
		{
			list.Add("IMPORTANT!!~~YOU ARE ALREADY IN A PARTY, ACCEPTING THIS REQUEST WILL RESULT IN YOU LEAVING THAT PARTY, AND RESETING YOUR SCORES!~~BE CAREFUL!!");
		}
		list.Add("YOU CAN LEAVE A PARTY AT ANY TIME FROM THE EVNTS SCREEN, BUT DOING SO WILL RESET YOUR SCORE FOR THE ACTIVE EVENT");
		list.Add("YOU CAN ALSO INVITE YOUR OWN FRIENDS TO JOIN THE PARTY, HOWEVER, ALL REQUESTS WILL NEED TO GO VIA " + message.DisplayNameOfPlayerMakingRequest + " FOR APPROVAL");
		return list;
	}

	internal static List<string> getPartyKickRequest(Player player, Message_PartyKickPlayer message)
	{
		List<string> list = new List<string>();
		list.Add("SORRY! BUT " + message.PartyLeaderName + " Has requested you leave their event party.~~This can happen for a lot of different reasons, they may have stopped playing the game, or not want to participate in this event. The parties in the game are fairly small, this can limit some people, but it also makes it easy for everyone to build a strong competetive group easily.");
		list.Add("For now, We expect Parties in the game to be temporary. So just head out there and join another one and start battling!");
		return list;
	}
}

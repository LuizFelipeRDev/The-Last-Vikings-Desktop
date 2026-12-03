using System.Collections.Generic;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;

internal class SmashedRelicEvent
{
	public bool PlayerHadRelicsLeftToSmash;

	private List<int> RelicIndexesThatCanBeTaken;

	public int TrophyIndexToSmash;

	public int Wave;

	public SmashedRelicEvent(Player player, Message_SimpleRelicSmash message_simpleRelicSmash)
	{
		RelicIndexesThatCanBeTaken = new List<int>();
		TrophyIndexToSmash = -1;
		player.trophy_andworldprogress.GetIndexOfRandomTrophyToDestroy(out TrophyIndexToSmash, out Wave, player, SetForSinkingShip: false);
		if (TrophyIndexToSmash > -1)
		{
			PlayerHadRelicsLeftToSmash = true;
			player.trophy_andworldprogress.SetTrophyDestroyedByOtherPlayer(Wave, TrophyIndexToSmash, message_simpleRelicSmash.UIDOfAttacker, message_simpleRelicSmash.DisplayNameOfAttacker);
			player.SaveThisPlayer();
		}
		else
		{
			PlayerHadRelicsLeftToSmash = false;
		}
	}
}

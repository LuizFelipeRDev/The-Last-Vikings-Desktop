using System.Collections.Generic;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.TownMenu.CampFire.CampFireStatue;

internal class CampStatueChecker
{
	internal static bool CheckForNewStatueUpdate(Player player)
	{
		bool result = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame && WaveWrapManager.CurrentWave > player.stats.HighestWaveEverReached)
		{
			result = true;
			player.stats.HighestWaveEverReached++;
			player.achievements.BuildStatusPiece(player.stats.HighestWaveEverReached);
			GiftPack giftPack = new GiftPack();
			giftPack.lootlist = new List<Vector2Int>();
			giftPack.lootlist.Add(new Vector2Int(20, 100));
			giftPack.lootlist.Add(new Vector2Int(-1, 20));
			giftPack.source = 1;
			giftPack.CheckCheckSum(Set: true);
			List<string> list = new List<string>();
			list.Add(string.Format(Localization.GetText(2168), player.stats.HighestWaveEverReached) + Localization.GetText(2169));
			list.Add(Localization.GetText(2170));
			MessageBase_GiftThings messageToAdd = new MessageBase_GiftThings(giftPack, list, Localization.GetText(2171), 0);
			PendingMessages.AddNewmessage(messageToAdd, player);
			player.SaveThisPlayer();
		}
		return result;
	}
}

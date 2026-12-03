using Spring.Comms;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;

internal class NemesisInventoryManager
{
	public LootType loottypetaken;

	public int OriginalCount;

	public int NewCount;

	public NemesisInventoryManager(Player player)
	{
		int num = Game1.PVPPercentX4 / 4;
		int num2 = Game1.Rnd.Next(0, 6);
		LootType lootType = ((num2 >= 4) ? LootType.Gold : ((LootType)num2));
		PVP_INVENTORYORDER lootTypeToPVP_INVENTORYORDER = PVP_SeralizationHandler.GetLootTypeToPVP_INVENTORYORDER(lootType);
		OriginalCount = player.inventory.GetItemCount(lootType);
		int count = OponentManager.currentoponent.GetCount(player.inventory.GetItemCount(lootType), 0, IsFromMessage: false, lootType == LootType.Gold);
		NewCount = OriginalCount - count;
		player.inventory.NemesisBattleOver(lootType, -count);
		Message_PVPGameResult message_PVPGameResult = new Message_PVPGameResult
		{
			WasNemesisLoss = true
		};
		if (player.herostatusinfo.HeroesForPVP.Count > 0)
		{
			message_PVPGameResult.MainHeroID = player.herostatusinfo.HeroesForPVP[0];
		}
		else
		{
			message_PVPGameResult.MainHeroID = 0;
		}
		message_PVPGameResult.DisplayNameOfAttacker = player.socialData.GetMainDisplayName();
		message_PVPGameResult.UIDOfAttacker = player.socialData.GetThisUID(SocialType.Vikings_UID, out var _);
		message_PVPGameResult.NumberStolen = count;
		message_PVPGameResult.NameOfAlly = player.playerpvpinfo.AllyName;
		message_PVPGameResult.PVP_INVENTORYORDER_CastToInt = (int)lootTypeToPVP_INVENTORYORDER;
		player.playermessagemanager.AddNewMessageToSend(message_PVPGameResult, OponentManager.currentoponent.Viking_UID, SocialType.Vikings_UID);
		player.playerpvpinfo.AddLocalNemesisResult(OponentManager.currentoponent.Viking_UID, OponentManager.currentoponent.DisplayName);
		player.SaveThisPlayer();
		loottypetaken = lootType;
	}
}

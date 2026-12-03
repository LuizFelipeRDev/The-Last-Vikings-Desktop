using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class DuringMenuMessageDisplayManager
{
	internal static bool MessagePopUpIsActive;

	private GFXContainer gfxcontainer;

	private LootReveal lootreveal;

	private bool WillShowSecondaryState;

	private bool isShowingLootRevealNow;

	private MessageMode messagemode;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private ScreenFade fade;

	private bool Exiting;

	public void ActivateMessage(Player player, PersistentNetworkManager persistentnetworkmanager, HSData hsdata)
	{
		isShowingLootRevealNow = false;
		WillShowSecondaryState = false;
		if ((ShortCutmanager.IsInShop && !ShortCutmanager.IsInRaidScreen) || ShortCutmanager.IsInTutorial || menuStateManager.menustate == MenuState.ReturnFromRaidSetUp || menuStateManager.menustate == MenuState.ReturnFromRaid)
		{
			return;
		}
		Exiting = false;
		lerper = new LerpHandler_Float();
		fade = new ScreenFade(Game1.WHitePixelRect);
		fade.BeginCustomFade(FadeToBlack: true, 0.8f);
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 2f);
		Offset = new Vector2(0f, lerper.Value);
		MessagePopUpIsActive = true;
		MessageBase mostImportantMessage = PendingMessages.GetMostImportantMessage(ForceUnimportant: true);
		if (Player.HasCompletedFileLoad && mostImportantMessage is Message_NewVikingUID)
		{
			player.friendslist.OverwriteVikingUIDFromUpdateMessage(mostImportantMessage as Message_NewVikingUID);
			player.SaveThisPlayer();
		}
		if (mostImportantMessage is MessageBase_GeneralAnnouncement)
		{
			gfxcontainer = new GFXContainer((mostImportantMessage as MessageBase_GeneralAnnouncement).Heading, mostImportantMessage.Message_DisplayTextForUser, MessageAvater.Squirrel);
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is Message_Dev_SetDisplayName)
		{
			player.socialData.SetDisplayNameFromOutSide((mostImportantMessage as Message_Dev_SetDisplayName).NDNm);
			player.SaveThisPlayer();
			gfxcontainer = new GFXContainer((mostImportantMessage as Message_Dev_SetDisplayName).Heading, mostImportantMessage.Message_DisplayTextForUser, MessageAvater.Squirrel);
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is Message_Error_General)
		{
			gfxcontainer = new GFXContainer((mostImportantMessage as Message_Error_General).Heading, mostImportantMessage.Message_DisplayTextForUser, MessageAvater.Odin, (mostImportantMessage as Message_Error_General).ErrorSTring);
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is Message_PartyRequestPlayer)
		{
			gfxcontainer = new GFXContainer("EVENT PARTY REQUEST!", AddDefaultMessages.getPartyRequest(player, (Message_PartyRequestPlayer)mostImportantMessage), MessageAvater.Squirrel);
			WillShowSecondaryState = true;
		}
		else if (mostImportantMessage is Message_PartyKickPlayer)
		{
			gfxcontainer = new GFXContainer("PARTY DISBANDED!", AddDefaultMessages.getPartyKickRequest(player, (Message_PartyKickPlayer)mostImportantMessage), MessageAvater.Squirrel);
			WillShowSecondaryState = true;
		}
		else if (mostImportantMessage is Message_GiveSS)
		{
			if ((mostImportantMessage as Message_GiveSS).SS % 3 == 0)
			{
				player.inventory.GiveHeroSouls((mostImportantMessage as Message_GiveSS).SS);
			}
			gfxcontainer = new GFXContainer("HERO SOULS!", (mostImportantMessage as Message_GiveSS).Message_DisplayTextForUser, MessageAvater.Squirrel);
			WillShowSecondaryState = true;
		}
		else if (mostImportantMessage is Message_AddFriend)
		{
			string text = (mostImportantMessage as Message_AddFriend).DName + " HAS ADDED YOU AS A CONNECTION VIA ";
			text += SocialDataBase.GetSocialTypeTpString((SocialType)(mostImportantMessage as Message_AddFriend).Srce);
			List<string> list = new List<string>();
			list.Add(text);
			mostImportantMessage.Message_DisplayTextForUser = list;
			player.friendslist.AddFriendsFromMessage(mostImportantMessage as Message_AddFriend);
			Texture2D DrawWithThisTexture = AssetContainer.PeopleSheet;
			Rectangle heroPortraitRectangle = HeroData.GetHeroPortraitRectangle((HEROTYPE)(mostImportantMessage as Message_AddFriend).HID, ref DrawWithThisTexture);
			gfxcontainer = new GFXContainer("NEW CONNECTION", mostImportantMessage.Message_DisplayTextForUser, heroPortraitRectangle);
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is MessageBase_GiftThings)
		{
			if ((mostImportantMessage as MessageBase_GiftThings).giftpack.CheckCheckSum())
			{
				gfxcontainer = new GFXContainer((mostImportantMessage as MessageBase_GiftThings).Heading, mostImportantMessage.Message_DisplayTextForUser, (MessageAvater)(mostImportantMessage as MessageBase_GiftThings).Avatar);
				lootreveal = new LootReveal((mostImportantMessage as MessageBase_GiftThings).giftpack, player, hsdata);
				WillShowSecondaryState = true;
			}
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is LOCALMESSAGE_PurchaseCannotBeTried)
		{
			gfxcontainer = new GFXContainer((mostImportantMessage as LOCALMESSAGE_PurchaseCannotBeTried).Heading, mostImportantMessage.Message_DisplayTextForUser, MessageAvater.Squirrel);
			RemoveMessage(mostImportantMessage);
		}
		else if (mostImportantMessage is Message_SimpleRelicSmash)
		{
			List<string> textForLeaderbaordSmash = LeaderboardRelicSmashTextGetter.GetTextForLeaderbaordSmash((mostImportantMessage as Message_SimpleRelicSmash).DidShowMercy, (mostImportantMessage as Message_SimpleRelicSmash).DisplayNameOfAttacker, (mostImportantMessage as Message_SimpleRelicSmash).CurrentPrimaryHeroIndex, 0, 0, 0, 0, 0);
			Texture2D DrawWithThisTexture2 = AssetContainer.PeopleSheet;
			gfxcontainer = new GFXContainer("RELIC DESTROYED!", textForLeaderbaordSmash, HeroData.GetHeroPortraitRectangle((HEROTYPE)(mostImportantMessage as Message_SimpleRelicSmash).CurrentPrimaryHeroIndex, ref DrawWithThisTexture2), NETWORKMESSAGETYPE.LostRelic, mostImportantMessage, player, persistentnetworkmanager);
			RemoveMessage(mostImportantMessage);
			WillShowSecondaryState = true;
			Gpgs_Battle.PVPRace_LostRelicToOtherPlayer();
		}
		else
		{
			if (!(mostImportantMessage is Message_PVPGameResult))
			{
				return;
			}
			Texture2D DrawWithThisTexture3 = AssetContainer.PeopleSheet;
			gfxcontainer = new GFXContainer("PLAYER RAID!", null, HeroData.GetHeroPortraitRectangle((HEROTYPE)(mostImportantMessage as Message_PVPGameResult).MainHeroID, ref DrawWithThisTexture3), NETWORKMESSAGETYPE.PVP_BattleResult, mostImportantMessage, player, persistentnetworkmanager);
			bool win = false;
			bool draw = false;
			if ((mostImportantMessage as Message_PVPGameResult).WasVictory || (mostImportantMessage as Message_PVPGameResult).WasNemesisLoss)
			{
				if ((mostImportantMessage as Message_PVPGameResult).WasNemesisLoss)
				{
					WillShowSecondaryState = true;
				}
				else
				{
					WillShowSecondaryState = true;
				}
			}
			Gpgs_Battle.WasRaidedByAnotherPlayer(win, draw, player);
			RemoveMessage(mostImportantMessage);
		}
	}

	private void RemoveMessage(MessageBase message)
	{
		for (int num = PendingMessages.pendingmessages.Count - 1; num > -1; num--)
		{
			if (PendingMessages.pendingmessages[num] == message)
			{
				PendingMessages.pendingmessages.RemoveAt(num);
			}
		}
		PendingMessages.CheckPendingMessagesForAnythingToShow();
	}

	public bool UpdateMessage(Player player, float DeltaTime)
	{
		bool result = false;
		fade.UpdateScreenFade(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		bool flag = false;
		if (gfxcontainer == null)
		{
			List<string> list = new List<string>();
			list.Add("MESSAGES ARE SOMETIMES VERY USEFUL...THIS ONE IS NOT!, ANYWAY! HELLO!!");
			gfxcontainer = new GFXContainer("HELLO!", list, MessageAvater.Odin);
		}
		if (gfxcontainer.UpdateGFXContainer(DeltaTime, player, Offset, lootreveal, WillShowSecondaryState, ref isShowingLootRevealNow) && !Exiting)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
			fade.BeginCustomFade(FadeToBlack: false, 0f);
			Exiting = true;
		}
		player.inputmap.ConsumBackButton();
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		if (Exiting && fade.fAlpha == 0f && lerper.Value < -1000f)
		{
			result = true;
			MessagePopUpIsActive = false;
		}
		return result;
	}

	public void DrawMessage(SpriteBatch pointspritebatch)
	{
		fade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		if (gfxcontainer != null)
		{
			gfxcontainer.DrawGFXContainer(pointspritebatch, Offset, isShowingLootRevealNow, lootreveal);
		}
	}
}

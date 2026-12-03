using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using PixelCharacter.Speech;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;
using TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;
using TinyNiceVikings.TownMenu.MessageDisplay.PVP_RemoteGame;

namespace TinyNiceVikings.TownMenu.MessageDisplay;

internal class GFXContainer
{
	private PVP_RemoteGameManager pvp_messagemanager;

	private MessageFrame messageframe;

	private Character TalkingPerson;

	private MessageButtonManager messagebuttonmanager;

	private List<string> TextBodies;

	private int Page;

	private bool IsTalking;

	private bool Exiting;

	private bool AllTextHasBeenDisplayed;

	private LeaderBoardRelicSmashedManager leaderboardrelicsmash;

	private bool UsingError = false;

	private MessageError messageerror;

	public GFXContainer(string Heading, List<string> _TextBodies, MessageAvater messageavatar)
	{
		TalkingPerson = new Character(new Rectangle(477, 884, 22, 20), Game1.Rnd, 3f, 300f, 2f);
		Construct(Heading, _TextBodies);
	}

	public GFXContainer(string Heading, List<string> _TextBodies, MessageAvater messageavatar, string _Errortring)
	{
		UsingError = true;
		messageerror = new MessageError(_Errortring);
		TalkingPerson = new Character(new Rectangle(477, 884, 22, 20), Game1.Rnd, 3f, 300f, 2f);
		Construct(Heading, _TextBodies);
	}

	public GFXContainer(string Heading, List<string> _TextBodies, Rectangle HeroRect)
	{
		TalkingPerson = new Character(HeroRect, Game1.Rnd, 3f, 300f, 2f);
		TalkingPerson.SetTextureToUse(AssetContainer.PeopleSheet);
		Construct(Heading, _TextBodies);
	}

	public GFXContainer(string Heading, List<string> _TextBodies, Rectangle HeroRect, NETWORKMESSAGETYPE messagetype, MessageBase message, Player player, PersistentNetworkManager persistentnetworkmanager)
	{
		switch (messagetype)
		{
		case NETWORKMESSAGETYPE.LostRelic:
			leaderboardrelicsmash = new LeaderBoardRelicSmashedManager(message as Message_SimpleRelicSmash, player);
			break;
		case NETWORKMESSAGETYPE.PVP_BattleResult:
		{
			bool pVPForceUnlocked = false;
			if (!player.stats.PVPIsUnlocked)
			{
				pVPForceUnlocked = true;
				player.stats.PVPIsUnlocked = true;
				PlayerBoatData mostRecentlySelectedBoatData = player.GetMostRecentlySelectedBoatData();
				if (mostRecentlySelectedBoatData.ThisBoatType == BoatType.BasicStartingBoat && mostRecentlySelectedBoatData.SeatsBuilt < 2)
				{
					(message as Message_PVPGameResult).WasVictory = true;
				}
			}
			_TextBodies = new List<string>();
			bool wasVictory = (message as Message_PVPGameResult).WasVictory;
			bool wasNemesisLoss = (message as Message_PVPGameResult).WasNemesisLoss;
			string displayNameOfAttacker = (message as Message_PVPGameResult).DisplayNameOfAttacker;
			player.playerpvpinfo.SetRemoteRaidResult(message as Message_PVPGameResult);
			if (wasVictory)
			{
				player.stats.pvp_remoteBattlesLost_localplayergotmessagesayingotherplayerwonagainstthem++;
			}
			else if (wasNemesisLoss)
			{
				player.stats.pvp_remotenemesisDefences++;
			}
			else
			{
				player.stats.pvp_remoteBattlesDefendedAgainst_thisplayerWon_remoteplayerLost++;
			}
			_TextBodies = (wasVictory ? PVP_ResultsTextGetter.GetTextForPVPRemoteWin(displayNameOfAttacker, (message as Message_PVPGameResult).NameOfAlly, PVP_SeralizationHandler.GetPVP_INVENTORYORDERToLootType((PVP_INVENTORYORDER)(message as Message_PVPGameResult).PVP_INVENTORYORDER_CastToInt), pVPForceUnlocked) : ((!wasNemesisLoss) ? PVP_ResultsTextGetter.GetTextForPVPRemoteLoss(displayNameOfAttacker, (message as Message_PVPGameResult).NameOfAlly, player, pVPForceUnlocked) : PVP_ResultsTextGetter.GetTextForNemesisLoss(displayNameOfAttacker, player, pVPForceUnlocked)));
			pvp_messagemanager = new PVP_RemoteGameManager(player, (Message_PVPGameResult)message, persistentnetworkmanager);
			break;
		}
		}
		TalkingPerson = new Character(HeroRect, Game1.Rnd, 3f, 300f, 2f);
		Construct(Heading, _TextBodies);
	}

	private void Construct(string Heading, List<string> _TextBodies)
	{
		Exiting = false;
		TextBodies = _TextBodies;
		messagebuttonmanager = new MessageButtonManager();
		messageframe = new MessageFrame(Heading);
		Page = 0;
		IsTalking = false;
		AllTextHasBeenDisplayed = false;
		TalkingPerson.vLocation = new Vector2(200f, 600f);
		TalkingPerson.SetTextureToUse(AssetContainer.PeopleSheet);
	}

	public bool UpdateGFXContainer(float DeltaTime, Player player, Vector2 Offset, LootReveal lootreveal, bool WillSHowSecondaryState, ref bool IsSHowingSecondaryStateNow)
	{
		bool result = false;
		bool flag = Page == TextBodies.Count;
		if (WillSHowSecondaryState | IsSHowingSecondaryStateNow)
		{
			if (flag && !IsSHowingSecondaryStateNow && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
			{
				player.inputmap.ConsumBackButton();
				player.player.touchinput.MultiTouchTapArray[0].X = -100000f;
				IsSHowingSecondaryStateNow = true;
				TalkingPerson.StopTalkingAndCloseTextBox(instantClose: true);
			}
			flag = false;
			if (IsSHowingSecondaryStateNow)
			{
				if (lootreveal != null)
				{
					if (lootreveal.IsReadyToExit)
					{
						flag = true;
					}
				}
				else if (leaderboardrelicsmash != null)
				{
					if (leaderboardrelicsmash.IsReadyToExit)
					{
						flag = true;
					}
				}
				else if (pvp_messagemanager != null && pvp_messagemanager.IsReadyToExit)
				{
					flag = true;
				}
			}
		}
		if (messagebuttonmanager.UpdateMessageButtonManager(player, DeltaTime, flag) && !Exiting)
		{
			Exiting = true;
			result = true;
		}
		if (Offset.X == 0f)
		{
			if (!IsTalking)
			{
				IsTalking = true;
				DoNextParagraph();
			}
			if (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped)
			{
				if (TalkingPerson.personalTextBox.textbox.paragraph.ParagraphIsComplete)
				{
					DoNextParagraph();
				}
				else
				{
					TalkingPerson.personalTextBox.textbox.paragraph.AutoCompleteParagraph();
				}
			}
		}
		TalkingPerson.UpdateText(DeltaTime);
		if (IsSHowingSecondaryStateNow)
		{
			if (lootreveal != null)
			{
				lootreveal.UpdateLootReveal(DeltaTime, player);
			}
			else if (leaderboardrelicsmash != null)
			{
				leaderboardrelicsmash.UpdateLeaderBoardRelicSmashedManager(DeltaTime, player);
			}
			else if (pvp_messagemanager != null)
			{
				pvp_messagemanager.UpodatePVP_RemoteGameManager(DeltaTime, player);
			}
		}
		if (UsingError)
		{
			messageerror.UpdateMessageError(DeltaTime);
		}
		return result;
	}

	private void DoNextParagraph()
	{
		if (Page < TextBodies.Count)
		{
			TalkingPerson.SayThis(AssetContainer.RevisedPixelFont, SpeechDirection.RIGHT, AssetContainer.TextBoxTextSize, TextBodies[Page], "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
		}
		else
		{
			AllTextHasBeenDisplayed = true;
		}
		if (Page < TextBodies.Count)
		{
			Page++;
		}
		else
		{
			Page = TextBodies.Count;
		}
	}

	public void DrawGFXContainer(SpriteBatch pointspritebatch, Vector2 Offset, bool isShowingLootRevealNow, LootReveal lootreveal)
	{
		messageframe.DrawFrame(pointspritebatch, Offset);
		TalkingPerson.DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Offset);
		if (isShowingLootRevealNow)
		{
			if (lootreveal != null)
			{
				lootreveal.DrawLootReveal(pointspritebatch, Offset);
			}
			else if (leaderboardrelicsmash != null)
			{
				leaderboardrelicsmash.DrawLeaderBoardRelicSmashedManager(pointspritebatch, Offset);
			}
			else if (pvp_messagemanager != null)
			{
				pvp_messagemanager.DrawPVP_RemoteGameManager(pointspritebatch, Offset);
			}
		}
		messagebuttonmanager.DrawMessageButtonManager(pointspritebatch, Offset);
		if (UsingError)
		{
			messageerror.DrawMessageError(pointspritebatch, Offset);
		}
	}
}

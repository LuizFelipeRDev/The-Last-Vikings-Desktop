using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.MessageDisplaySystem.MessageButtonHandlers;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.MessageDisplaySystem;

internal class MessageButtonAndEventManager
{
	private UpdateTheGame updater;

	private GhsoError ghosterror;

	private SendEmailForConflict sendemailforconflict;

	public MessageMode messageMode;

	public MessageButtonAndEventManager(MessageBase mesage)
	{
		if (mesage is LOCALMESSAGE_VersionNumberError)
		{
			updater = new UpdateTheGame();
			messageMode = MessageMode.VersionNumberError;
		}
		if (mesage is LOCALMESSAGE_GhostingNotCompleted)
		{
			messageMode = MessageMode.GhostError;
		}
		if (mesage is LOCALMESSAGE_Ghost_UIDSwitched_HadCloudSave)
		{
			messageMode = MessageMode.AcountConflict;
			sendemailforconflict = new SendEmailForConflict();
		}
		if (mesage is LOCALMESSAGE_SocialSignInError)
		{
			messageMode = MessageMode.GhostError;
		}
	}

	public void UpdateMessageButtonAndEventManager(messageDisplayCharacter messagedisplayguy, Player player)
	{
		switch (messageMode)
		{
		case MessageMode.VersionNumberError:
			if (updater == null)
			{
				updater = new UpdateTheGame();
			}
			updater.UpdateUpdateTheGame(messagedisplayguy, player);
			break;
		case MessageMode.GhostError:
			break;
		case MessageMode.AcountConflict:
			if (sendemailforconflict.UpdateSendEmailForConflict(messagedisplayguy, player))
			{
				PendingMessages.WaitingToDisplayInstantlyImportantMessage = false;
				Game1.gamestate = GameState.MenuSetUp;
				Game1.nextgamestate = GameState.MenuSetUp;
			}
			break;
		case MessageMode.GeneralAnnouncement:
		case MessageMode.GiftPack:
			break;
		}
	}

	public void DrawMessageButtonAndEventManager(SpriteBatch pointspritebatch)
	{
		MessageMode messageMode = this.messageMode;
		MessageMode messageMode2 = messageMode;
		if (messageMode2 == MessageMode.AcountConflict)
		{
		}
	}
}

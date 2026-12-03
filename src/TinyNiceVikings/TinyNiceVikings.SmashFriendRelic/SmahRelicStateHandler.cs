using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game;
using TinyNiceVikings.SmashFriendRelic.SmashedOtherPlayer;

namespace TinyNiceVikings.SmashFriendRelic;

internal class SmahRelicStateHandler
{
	private PlayerBoatSank_NoSmashMessage NoSmashMessage;

	private GameObject screenblack;

	private bool Exiting;

	private SmashOtherPlayersmanager smashotherplayer;

	public SmahRelicStateHandler(Player player)
	{
		Exiting = false;
		screenblack = new GameObject();
		screenblack.SetAlpha(AlphaTargetOnly: true, 0.2f, 0f, 0.5f);
		screenblack.SetAllColours(Vector3.Zero);
		screenblack.DrawRect = Game1.WHitePixelRect;
		if (GaneOverHandler.PlayerLostSinglePlayerGame)
		{
			NoSmashMessage = new PlayerBoatSank_NoSmashMessage(player);
		}
		else
		{
			smashotherplayer = new SmashOtherPlayersmanager(player);
		}
	}

	public bool UpdateSmahRelicStateHandler(float DeltaTime, Player player)
	{
		bool flag = false;
		bool flag2 = false;
		screenblack.UpdateColours(DeltaTime);
		bool StartedExit = false;
		if (GaneOverHandler.PlayerLostSinglePlayerGame)
		{
			return NoSmashMessage.UpdatePlayerBoatSank_NoSmashMessage(DeltaTime, player, out StartedExit);
		}
		return smashotherplayer.UpdateSmashOtherPlayersmanager(player, DeltaTime);
	}

	public void DrawSmahRelicStateHandler(SpriteBatch pointspritebatch)
	{
		if (GaneOverHandler.PlayerLostSinglePlayerGame)
		{
			NoSmashMessage.DrawPlayerBoatSank_NoSmashMessage(pointspritebatch);
		}
		else
		{
			smashotherplayer.DrawSmashOtherPlayersmanager(pointspritebatch);
		}
	}
}

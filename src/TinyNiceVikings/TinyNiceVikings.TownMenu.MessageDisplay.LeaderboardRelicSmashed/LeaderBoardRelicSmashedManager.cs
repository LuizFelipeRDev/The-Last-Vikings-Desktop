using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Network.Messages.MessageTypes;

namespace TinyNiceVikings.TownMenu.MessageDisplay.LeaderboardRelicSmashed;

internal class LeaderBoardRelicSmashedManager
{
	private RelicSmashed reicsmash;

	private MercyShown mercyshown;

	public bool IsReadyToExit;

	public LeaderBoardRelicSmashedManager(Message_SimpleRelicSmash messagesmash, Player player)
	{
		player.playerpvpinfo.SetRemoteRelicSmashResult(messagesmash);
		if (!messagesmash.DidShowMercy)
		{
			reicsmash = new RelicSmashed(player, messagesmash);
		}
		else
		{
			mercyshown = new MercyShown(player, messagesmash);
		}
	}

	public void UpdateLeaderBoardRelicSmashedManager(float DeltaTime, Player player)
	{
		if (reicsmash != null)
		{
			reicsmash.UpdateRelicSmashed(DeltaTime, player);
			if (reicsmash.IsDone)
			{
				IsReadyToExit = true;
			}
		}
		else
		{
			mercyshown.UpdateMercyShown(DeltaTime, player);
			if (mercyshown.IsDone)
			{
				IsReadyToExit = true;
			}
		}
	}

	public void DrawLeaderBoardRelicSmashedManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (reicsmash != null)
		{
			reicsmash.DrawRelicSmashed(pointspritebatch, Offset);
		}
		else
		{
			mercyshown.DrawMercyShown(pointspritebatch, Offset);
		}
	}
}

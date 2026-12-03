using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.IdleGame.SongkranBuckets;
using TinyNiceVikings.TownMenu.World.IdleGame.UI;

namespace TinyNiceVikings.TownMenu.World.IdleGame;

internal class IdleGameManager
{
	private SongkranBucketList buckets;

	private IdleGameUIManager idleUI;

	public IdleGameManager(Player player)
	{
		idleUI = new IdleGameUIManager(player);
		if (GameFlags.UsingIdleGame)
		{
			Create();
		}
	}

	private void Create()
	{
		buckets = new SongkranBucketList();
	}

	public void UpdateIdleGameManager(Player player, float DeltaTime)
	{
		if (GameFlags.UsingIdleGame)
		{
			if (buckets == null)
			{
				Create();
			}
			buckets.UpdateSongkranBucketList(DeltaTime, player);
			idleUI.UpdateIdleGameUIManager(DeltaTime, player);
		}
	}

	public void DrawIdleGameManager(SpriteBatch pointspritebatch)
	{
		if (GameFlags.UsingIdleGame)
		{
			if (buckets == null)
			{
				Create();
			}
			buckets.DrawSongkranBucketList(pointspritebatch);
		}
	}

	public void DrawIdleGameUI(SpriteBatch pointspritebatch)
	{
		if (GameFlags.UsingIdleGame)
		{
			idleUI.DrawIdleGameUIManager(pointspritebatch);
		}
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.World.IdleGame.SongkranBuckets;

internal class SongkranBucketList
{
	private List<BucketObject> buckets;

	public SongkranBucketList()
	{
		buckets = new List<BucketObject>();
		int num = Game1.Rnd.Next(3, 13);
		for (int i = 0; i < num; i++)
		{
			BucketObject item = new BucketObject();
			buckets.Add(item);
		}
	}

	public void UpdateSongkranBucketList(float DeltaTime, Player player)
	{
		bool SomethingWasTapped = false;
		for (int i = 0; i < buckets.Count; i++)
		{
			buckets[i].UpdateBucketObject(DeltaTime, player, ref SomethingWasTapped);
		}
	}

	public void DrawSongkranBucketList(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < buckets.Count; i++)
		{
			buckets[i].DrawBucketObject(pointspritebatch);
		}
	}
}

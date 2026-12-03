using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu.ShortCuts;

namespace TinyNiceVikings.TownMenu.World.IdleGame.SongkranBuckets;

internal class BucketObject : GameObject
{
	private Vector2 Offset;

	private bool HasBeenTapped;

	private SplashFromBucket splashfrombucket;

	public BucketObject()
	{
		DrawRect = Game1.WHitePixelRect;
		scale = 3f;
		if (GameFlags.IsSongkran)
		{
			SetUpForSongkran();
		}
		else if (GameFlags.IsValentines)
		{
			SetUpForValentines();
		}
		else if (GameFlags.IsEaster)
		{
			SetUpForEaster();
		}
		else
		{
			SetUpForCNY();
		}
		vLocation = ObjectSpawner.GetObjectPosition();
		HasBeenTapped = false;
		SetDrawOriginToPoint(DrawOriginPosition.CentreBottom);
		Offset = new Vector2(0f, (float)DrawRect.Height / 2f * (0f - scale));
		splashfrombucket = new SplashFromBucket();
		vLocation.Y = 0f;
	}

	private void SetUpForSongkran()
	{
		switch (Game1.Rnd.Next(0, 5))
		{
		case 0:
			DrawRect = new Rectangle(213, 962, 16, 13);
			break;
		case 1:
			DrawRect = new Rectangle(213, 976, 16, 13);
			break;
		case 2:
			DrawRect = new Rectangle(213, 990, 16, 13);
			break;
		case 3:
			DrawRect = new Rectangle(213, 1004, 16, 13);
			break;
		default:
			DrawRect = new Rectangle(230, 990, 16, 13);
			break;
		}
	}

	private void SetUpForValentines()
	{
		DrawRect = new Rectangle(777, 982, 30, 42);
	}

	private void SetUpForEaster()
	{
		DrawRect = new Rectangle(213, 992, 18, 32);
	}

	private void SetUpForCNY()
	{
		DrawRect = new Rectangle(213, 992, 18, 32);
	}

	public void UpdateBucketObject(float DeltaTime, Player player, ref bool SomethingWasTapped)
	{
		Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
		UpdateColours(DeltaTime);
		if (!HasBeenTapped)
		{
			if (SomethingWasTapped || !(player.player.touchinput.MultiTouchTapArray[0].X > 0f))
			{
				return;
			}
			bool flag = MathStuff.CheckPointCollision(CollisionFromCentre: true, vector + Offset * Sengine.WorldOriginandScale.Z, scale * Sengine.WorldOriginandScale.Z, DrawRect.Width, DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]);
			if (!ShortCutmanager.IsInShop && flag)
			{
				splashfrombucket.StartSplash();
				HasBeenTapped = true;
				player.player.touchinput.CancelNextTapRelease = true;
				player.player.touchinput.MultiTouchTapArray[0] = new Vector2(-10000f, -10000f);
				if (GameFlags.IsCNY || GameFlags.IsValentines || GameFlags.IsEaster || GameFlags.IsCNYTwo)
				{
					SoundEffectsManager.PlaySpecificSound(SoundEffectType.BarricadeHit);
				}
				else
				{
					SoundEffectsManager.PlaySpecificSound(SoundEffectType.BigSplashAtBarryQuiet);
				}
				player.idlegamestate.AddTap(player);
			}
		}
		else
		{
			splashfrombucket.UpdateSplashFromBucket(DeltaTime, this);
		}
	}

	public void DrawBucketObject(SpriteBatch pointspritebatch)
	{
		if (!ShortCutmanager.IsInShop)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet);
			splashfrombucket.DrawSplashFromBucket(pointspritebatch, vLocation);
		}
	}
}

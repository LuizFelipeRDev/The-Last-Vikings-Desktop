using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.IdleGame.SongkranBuckets;

internal class SplashFromBucket : AnimatedGameObject
{
	private bool IsSplashing;

	private float FadeOutBucketTimer;

	private Texture2D DrawWithThis;

	public SplashFromBucket()
	{
		IsSplashing = false;
		DrawRect = new Rectangle(0, 578, 35, 85);
		int framesInAnimation = 6;
		if ((GameFlags.IsCNY || GameFlags.IsCNYTwo) && !GameFlags.IsValentines)
		{
			framesInAnimation = 9;
			DrawRect = new Rectangle(232, 992, 18, 32);
			DrawWithThis = AssetContainer.SpriteSheet;
		}
		else if (GameFlags.IsEaster)
		{
			framesInAnimation = 9;
			DrawRect = new Rectangle(232, 992, 18, 32);
			DrawWithThis = AssetContainer.SpriteSheet;
		}
		else if (GameFlags.IsValentines)
		{
			framesInAnimation = 8;
			DrawRect = new Rectangle(777, 982, 30, 42);
			DrawWithThis = AssetContainer.SpriteSheet;
		}
		else
		{
			DrawWithThis = AssetContainer.vikingCutscene;
		}
		SetUpAnimation(DrawRect, framesInAnimation, StartOnRandomFrame: false, 0.09f, 0.09f, Game1.Rnd);
		PlayOnlyOnce = true;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		if (GameFlags.IsSongkran)
		{
			DrawOrigin.X += 4f;
		}
	}

	public void StartSplash()
	{
		if (!IsSplashing)
		{
			IsSplashing = true;
			FadeOutBucketTimer = 0.4f;
		}
	}

	public void UpdateSplashFromBucket(float DeltaTime, GameObject Bucket)
	{
		if (FadeOutBucketTimer > 0f)
		{
			FadeOutBucketTimer -= DeltaTime;
			if (GameFlags.IsCNY || GameFlags.IsValentines || GameFlags.IsEaster || GameFlags.IsCNYTwo)
			{
				FadeOutBucketTimer = -1f;
			}
			if (FadeOutBucketTimer <= 0f)
			{
				Bucket.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
				if (GameFlags.IsCNY || GameFlags.IsValentines || GameFlags.IsCNYTwo)
				{
					Bucket.SetAlpha(0f);
				}
			}
		}
		UpdateColours(DeltaTime);
		if (UpdateAnimation(DeltaTime) && fTargetAlpha != 0f)
		{
			SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		}
	}

	public void DrawSplashFromBucket(SpriteBatch pointspritebatch, Vector2 BucketLocation)
	{
		if (IsSplashing)
		{
			WorldOffsetDraw(pointspritebatch, DrawWithThis, BucketLocation, scale, Rotation);
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LandBattles.Mounts;

internal class Mount : GameObject
{
	private int TotaleFrames;

	private int ThisFrame;

	private float FrameTime;

	private float FrameRate;

	private Rectangle baserect;

	private Texture2D texture;

	public Vector2 OffsetRider;

	public Mount()
	{
		DrawRect = MountData.getThisMount(MountType.Bunny, out TotaleFrames, out texture);
		baserect = DrawRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToPoint(DrawOriginPosition.CentreBottom);
		FrameRate = 0.1f;
		FrameTime = Game1.Rnd.Next(0, TotaleFrames);
		SetRect();
	}

	public void UpdateMount(float DeltaTime, bool IsWalking)
	{
		if (!IsWalking)
		{
			return;
		}
		FrameTime += DeltaTime;
		if (FrameTime > FrameRate)
		{
			FrameTime -= FrameRate;
			if (FrameTime > FrameRate)
			{
				FrameTime = 0f;
			}
			ThisFrame++;
			if (ThisFrame >= TotaleFrames)
			{
				ThisFrame = 0;
			}
			SetRect();
		}
	}

	private void SetRect()
	{
		DrawRect = baserect;
		DrawRect.X += (baserect.Width + 1) * ThisFrame;
		OffsetRider = MountData.GetVerticalOffset(ThisFrame, MountType.Bunny);
		OffsetRider *= scale;
		OffsetRider.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void DrawMount(Vector2 Offset_NoEffectOnWorldOffset, SpriteBatch spritebatch)
	{
		WorldOffsetDraw(spritebatch, texture, vLocation + Offset_NoEffectOnWorldOffset, scale, 0f);
	}
}

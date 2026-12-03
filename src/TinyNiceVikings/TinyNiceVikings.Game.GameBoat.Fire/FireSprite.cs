using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.Fire;

internal class FireSprite : AnimatedGameObjectExt
{
	public new bool bActive = false;

	public FireSprite()
	{
		scale = 3f;
		FireData.RectTexturePair data = FireData.GetData(FireData.SPRITE.FIRE_HIT);
		FireData.RectTexturePair data2 = FireData.GetData(FireData.SPRITE.FIRE);
		DrawRect = data.rect;
		DrawOrigin.X = (float)DrawRect.Width * 0.5f;
		DrawOrigin.Y = (float)DrawRect.Height - 11f;
		AddAnimation("start", data.rect, data.frameCount, (int)(1f / data.frameInterval), loop: false);
		AddAnimation("fire", data2.rect, data2.frameCount, (int)(1f / data2.frameInterval));
		SetAnimationCompleteCallback(OnAnimationCompleteCallback);
	}

	private void OnAnimationCompleteCallback(string name)
	{
		if (name == "start")
		{
			Play("fire");
			DrawOrigin.X = (float)DrawRect.Width * 0.5f;
			DrawOrigin.Y = (float)DrawRect.Height - 9f;
		}
	}

	public void UpdateFire(float DeltaTime)
	{
		if (bActive)
		{
			UpdateAnimatedObject(DeltaTime);
		}
	}

	public void DrawFire(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, FireData.GetTexture(FireData.SPRITE.FIRE));
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.WaterSplashes;

internal class MercenaryWaterSplashes
{
	private AnimatedGameObjectExt frontSplash;

	private AnimatedGameObjectExt middleSplash;

	private AnimatedGameObjectExt backSplash;

	private Boat boatRef;

	public MercenaryWaterSplashes(Boat boat)
	{
		float num = SceneData.PixelScale + 0.05f;
		boatRef = boat;
		frontSplash = new AnimatedGameObjectExt();
		middleSplash = new AnimatedGameObjectExt();
		backSplash = new AnimatedGameObjectExt();
		int fps = 5;
		int maxFrames = 5;
		frontSplash.AddAnimation("idle", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_FRONT), maxFrames, fps);
		middleSplash.AddAnimation("idle", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_MIDDLE), maxFrames, fps);
		backSplash.AddAnimation("idle", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_BACK), maxFrames, fps);
		frontSplash.scale = (middleSplash.scale = (backSplash.scale = SceneData.PixelScale));
		frontSplash.Play("idle");
		middleSplash.Play("idle");
		backSplash.Play("idle");
		frontSplash.DrawOrigin = new Vector2(frontSplash.DrawRect.Width, frontSplash.DrawRect.Height);
		middleSplash.DrawOrigin = new Vector2(middleSplash.DrawRect.Width, middleSplash.DrawRect.Height);
		backSplash.DrawOrigin = new Vector2(backSplash.DrawRect.Width, backSplash.DrawRect.Height);
	}

	public void UpdateMercenaryWaterSplashes(float DeltaTime)
	{
		frontSplash.UpdateAnimatedObject(DeltaTime);
		middleSplash.UpdateAnimatedObject(DeltaTime);
		backSplash.UpdateAnimatedObject(DeltaTime);
	}

	private float GetSpriteWidthWorldSpace(GameObject obj)
	{
		return (float)obj.DrawRect.Width * obj.scale;
	}

	public void DrawMercenaryWaterSplashes(SpriteBatch pointspritebatch)
	{
		Texture2D texture = WaterSplashData.GetTexture(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_FRONT);
		Vector2 boatPositionWithOscillatorOffset = boatRef.GetBoatPositionWithOscillatorOffset();
		frontSplash.vLocation = boatPositionWithOscillatorOffset;
		frontSplash.WorldOffsetDraw(pointspritebatch, texture);
		float num = 0f - GetSpriteWidthWorldSpace(frontSplash);
		float num2 = 0f;
		int num3 = boatRef.boatseats.Length + 1;
		for (int i = 0; i < num3; i++)
		{
			num2 = num - (float)i * GetSpriteWidthWorldSpace(middleSplash);
			middleSplash.vLocation = boatPositionWithOscillatorOffset + new Vector2(num2, 0f);
			middleSplash.WorldOffsetDraw(pointspritebatch, texture);
		}
		num2 -= GetSpriteWidthWorldSpace(middleSplash);
		backSplash.vLocation = boatPositionWithOscillatorOffset + new Vector2(num2, 0f);
		backSplash.WorldOffsetDraw(pointspritebatch, texture);
	}
}

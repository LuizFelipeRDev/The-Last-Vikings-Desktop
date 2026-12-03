using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.ParticleSystems;

internal class CharacterWaterSplash : AnimatedGameObjectExt
{
	public CharacterWaterSplash()
	{
		bActive = false;
		AddAnimation("start", ParticleData.GetRectangle(ParticleData.SPRITE.CHARACTER_WATER_SPLASH), 5, 10, loop: false);
		SetAnimationCompleteCallback(OnAnimationCompleteCallback);
		DrawOrigin.X = DrawRect.Width / 2;
		DrawOrigin.Y = DrawRect.Height - 8;
		scale = SceneData.PixelScale;
	}

	private void OnAnimationCompleteCallback(string anim)
	{
		bActive = false;
	}

	public void SpawnWaterSplash(Vector2 pos)
	{
		vLocation = pos;
		bActive = true;
		Play("start");
	}

	public void UpdateCharacterWaterSplash(float DeltaTime)
	{
		if (bActive)
		{
			UpdateAnimatedObject(DeltaTime);
		}
	}

	public void DrawCharacterWaterSplash(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, ParticleData.GetTexture(ParticleData.SPRITE.CHARACTER_WATER_SPLASH));
		}
	}
}

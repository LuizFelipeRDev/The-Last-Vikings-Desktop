using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.WaterSplash;

internal class FrontSplash : BaseSplash
{
	public FrontSplash(float scale)
	{
		int num = 5;
		int maxFrames = 5;
		waterSprite = new AnimatedGameObjectExt();
		waterSprite.AddAnimation("constant_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.CONSTANT_LOOP_FRONT), maxFrames, num);
		waterSprite.AddAnimation("constant_to_boost", WaterSplashData.GetRectange(WaterSplashData.SPRITE.CONSTANT_TO_BOOST_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num * 2, loop: false);
		waterSprite.AddAnimation("boost_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.BOOST_LOOP_FRONT), maxFrames, num);
		waterSprite.AddAnimation("boost_to_constant", WaterSplashData.GetRectange(WaterSplashData.SPRITE.BOOST_TO_CONSTANT_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num * 2, loop: false);
		waterSprite.AddAnimation("constant_to_stagnant", WaterSplashData.GetRectange(WaterSplashData.SPRITE.CONSTANT_TO_STAGNANT_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num, loop: false);
		waterSprite.AddAnimation("stagnant_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.STAGNANT_LOOP_FRONT), maxFrames, num);
		waterSprite.AddAnimation("night_constant_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_CONSTANT_LOOP_FRONT), maxFrames, num);
		waterSprite.AddAnimation("night_constant_to_boost", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_CONSTANT_TO_BOOST_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num * 2, loop: false);
		waterSprite.AddAnimation("night_boost_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_BOOST_LOOP_FRONT), maxFrames, num);
		waterSprite.AddAnimation("night_boost_to_constant", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_BOOST_TO_CONSTANT_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num * 2, loop: false);
		waterSprite.AddAnimation("night_constant_to_stagnant", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_CONSTANT_TO_STAGNANT_FRONT), new int[6] { 0, 1, 2, 3, 4, 4 }, num, loop: false);
		waterSprite.AddAnimation("night_stagnant_loop", WaterSplashData.GetRectange(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_FRONT), maxFrames, num);
		waterSprite.SetAnimationCompleteCallback(base.OnAnimationComplete);
		waterSprite.scale = scale;
		waterSprite.Play("constant_loop");
	}
}

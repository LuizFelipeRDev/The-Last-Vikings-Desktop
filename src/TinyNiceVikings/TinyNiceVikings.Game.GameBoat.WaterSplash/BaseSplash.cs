using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.GameBoat.WaterSplash;

internal class BaseSplash
{
	protected AnimatedGameObjectExt waterSprite;

	public bool nightTime = false;

	public Vector2 vLocation
	{
		get
		{
			return waterSprite.vLocation;
		}
		set
		{
			waterSprite.vLocation = value;
		}
	}

	public float Width => (float)waterSprite.DrawRect.Width * waterSprite.scale;

	protected void OnAnimationComplete(string anim)
	{
		string text = (nightTime ? "night_" : "");
		if (anim == "constant_to_boost" || anim == "night_constant_to_boost")
		{
			waterSprite.Play(text + "boost_to_constant");
		}
		else if (anim == "boost_to_constant" || anim == "night_boost_to_constant")
		{
			waterSprite.Play(text + "constant_loop");
		}
		else if (anim == "constant_to_stagnant" || anim == "night_constant_to_stagnant")
		{
			waterSprite.Play(text + "stagnant_loop");
		}
	}

	public void PlayAnimation(string name)
	{
		string text = (nightTime ? "night_" : "");
		waterSprite.Play(text + name);
	}

	public void PlayBoostAnimation()
	{
		string text = (nightTime ? "night_" : "");
		waterSprite.Play(text + "constant_to_boost");
	}

	public void PlayStagnantAnimation()
	{
		string text = (nightTime ? "night_" : "");
		if (waterSprite.CurrentAnimation != "stagnant_loop" && waterSprite.CurrentAnimation != "night_stagnant_loop")
		{
			waterSprite.Play(text + "constant_to_stagnant");
		}
	}

	public void SetColours(Vector3 Clr, float BlendTime)
	{
		waterSprite.SetColours(TargetColoursOnly: true, BlendTime, 0f, 0f, 0f, Clr.X, Clr.Y, Clr.Z);
	}

	public void Update(float DeltaTime)
	{
		waterSprite.UpdateAnimatedObject(DeltaTime);
		waterSprite.UpdateColours(DeltaTime);
	}

	public void Draw(SpriteBatch pointspritenbatch)
	{
		waterSprite.DrawOrigin = new Vector2(waterSprite.DrawRect.Width, waterSprite.DrawRect.Height);
		Texture2D texture2D = null;
		texture2D = (nightTime ? WaterSplashData.GetTexture(WaterSplashData.SPRITE.NIGHT_STAGNANT_LOOP_BACK) : WaterSplashData.GetTexture(WaterSplashData.SPRITE.BOOST_LOOP_BACK));
		waterSprite.WorldOffsetDraw(pointspritenbatch, texture2D);
	}
}

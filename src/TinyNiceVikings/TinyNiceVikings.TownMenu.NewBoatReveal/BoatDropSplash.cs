using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatDropSplash : AnimatedGameObject
{
	private ThrowBoatController m_ParentRef;

	public BoatDropSplash(ThrowBoatController _ParentRef)
	{
		m_ParentRef = _ParentRef;
		DrawRect = new Rectangle(179, 826, 143, 86);
		scale = SceneData.PixelScale;
		SetUpAnimation(DrawRect, 5, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
		IsAnimating = false;
	}

	public BoatDropSplash()
	{
		m_ParentRef = null;
		DrawRect = new Rectangle(179, 826, 143, 86);
		scale = SceneData.PixelScale;
		SetUpAnimation(DrawRect, 5, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
		IsAnimating = false;
	}

	public void UpdateBoatDropSplash(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
		if (Frame == GetMaxFrames() - 1)
		{
			IsAnimating = false;
			AnimationFinished = true;
			if (m_ParentRef != null)
			{
				m_ParentRef.canDrawSplash = false;
			}
		}
	}

	public void DrawChestDropSplash(SpriteBatch pointspritebatch, Vector2 SplashLoc)
	{
		SplashLoc.Y -= 250f;
		SplashLoc.X -= 200f;
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, SplashLoc, SceneData.PixelScale, 0f);
	}

	public void DrawBoatDropSplash(SpriteBatch pointspritebatch, Vector2 SplashLoc, Boat Newboat)
	{
		IsAnimating = true;
		SplashLoc.Y -= 250f;
		SplashLoc.X -= Newboat.FullBoatLength + 40f;
		int num = (int)(Newboat.FullBoatLength / 143f);
		if (num > 1)
		{
			num--;
			for (int i = 0; i < num; i++)
			{
				WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, SplashLoc, SceneData.PixelScale, 0f);
				SplashLoc.X += 143f;
			}
		}
		else
		{
			SplashLoc.X -= 35f;
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, SplashLoc, SceneData.PixelScale, 0f);
		}
	}
}

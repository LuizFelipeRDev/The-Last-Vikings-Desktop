using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.SweepPointer;

internal class BlueBar : AnimatedGameObject
{
	private float AnimWaiter;

	public BlueBar()
	{
		SetUpAnimation(new Rectangle(0, 372, 1, 18), 8, StartOnRandomFrame: false, 0.06f, 0.06f, Game1.Rnd);
		SetAnimPause();
		PlayOnlyOnce = true;
		SetDrawOriginToCentre();
		DrawOrigin.X = 1f;
		scale = SceneData.PixelScale;
		SetAlpha(AlphaTargetOnly: false, 0f, 0.4f, 0.4f);
		DrawOrigin.Y = DrawRect.Height;
		vLocation.Y += scale * (float)DrawRect.Height * 0.5f;
	}

	public void UpdateBlueBar(float DeltaTime)
	{
		bool flag = false;
		if (AnimWaiter > 0f)
		{
			AnimWaiter -= DeltaTime;
			if (AnimWaiter <= 0f)
			{
				IsAnimating = true;
				SetUpAnimation(new Rectangle(0, 372, 1, 18), 8, StartOnRandomFrame: false, 0.06f, 0.06f, Game1.Rnd);
				PlayOnlyOnce = true;
			}
		}
		else
		{
			flag = UpdateAnimation(DeltaTime);
		}
		if (flag)
		{
			SetAnimPause();
			Frame = 0;
			SetAnimationDrawRectangle();
		}
	}

	public void SetAnimPause()
	{
		AnimWaiter = Game1.Rnd.Next(0, 150);
		AnimWaiter *= 0.01f;
	}

	public void drawBlueBar(SpriteBatch pointspritrebatch, float XPosition, Vector2 Position, float ParentAlpha)
	{
		Draw(pointspritrebatch, AssetContainer.UISheet, Position, new Vector2(XPosition, scale * ParentAlpha));
	}
}

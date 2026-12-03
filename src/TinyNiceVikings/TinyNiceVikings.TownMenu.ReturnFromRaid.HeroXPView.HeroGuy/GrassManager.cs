using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.HeroGuy;

internal class GrassManager : GameObject
{
	private Rectangle BaseRect;

	private bool DrawSecondary;

	private Rectangle Secondaryrect;

	private int RectWidth;

	private int RectCNTR;

	private float MovementTimer;

	public GrassManager(float ParentScale)
	{
		bool flag = true;
		int num = 2;
		int num2 = 0;
		if (flag)
		{
			num = 0;
			num2 = 2;
		}
		BaseRect = new Rectangle(2, 245 + num2, 509, 21 - num2);
		RectWidth = 48;
		SetoriginalRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = num;
		scale = ParentScale;
	}

	private void SetoriginalRectangle()
	{
		RectCNTR = 0;
		DrawRect = new Rectangle(BaseRect.X + RectCNTR, BaseRect.Y, RectWidth, BaseRect.Height);
	}

	public void UpdateGrassManager(float DeltaTime)
	{
		MovementTimer -= DeltaTime;
		if (MovementTimer < 0f)
		{
			MovementTimer = 0.03f;
			RectCNTR++;
			DrawRect.X = BaseRect.X + RectCNTR;
			DrawSecondary = false;
			if (DrawRect.X > BaseRect.X + BaseRect.Width - RectWidth)
			{
				DrawSecondary = true;
				int num = DrawRect.X - (BaseRect.X + BaseRect.Width - RectWidth);
				Secondaryrect = new Rectangle(BaseRect.X - (RectWidth - num), DrawRect.Y, RectWidth, DrawRect.Height);
				DrawRect.Width = RectWidth - num;
			}
			if (DrawRect.X > BaseRect.X + BaseRect.Width)
			{
				DrawSecondary = false;
				SetoriginalRectangle();
			}
		}
	}

	public void DrawGrassManager(SpriteBatch pointspritebatch, Vector2 heroLocation)
	{
		if (DrawSecondary)
		{
			Draw(pointspritebatch, AssetContainer.SpriteSheet, vLocation + heroLocation, scale, 0f, DrawInToRectangle: true, Secondaryrect, fAlpha, GetColour());
		}
		Draw(pointspritebatch, AssetContainer.SpriteSheet, heroLocation);
	}
}

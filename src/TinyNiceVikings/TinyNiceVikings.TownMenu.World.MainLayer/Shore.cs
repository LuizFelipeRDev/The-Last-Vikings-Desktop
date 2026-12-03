using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.BeachBattle.EnvironmentData;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class Shore : GameObject
{
	internal static int ShoreFrame;

	private float Timer;

	private Rectangle BaseRect;

	private TEXTUREToDrawWith texturetouse1;

	public Shore(BeachGroundType bgt, bool IsBattleFieldVersion = false)
	{
		BeachGroundType beachGroundType = BeachGroundType.Sand;
		beachGroundType = bgt;
		BaseRect = new Rectangle(0, 697, 188, 32);
		texturetouse1 = TEXTUREToDrawWith.Tex_VikingIslands;
		if (IsBattleFieldVersion)
		{
			BaseRect = BeachEnvironmentData.GetBeachRect(beachGroundType, ref texturetouse1);
		}
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight;
		vLocation.X = 4050f;
		ShoreFrame = 0;
		DrawRect = BaseRect;
		if (IsBattleFieldVersion)
		{
			vLocation.X = BeachBattleManager.ShorePoint;
			DrawOrigin.X = 0f;
		}
	}

	public void UpdateShore(float DeltaTime, bool IsBattleFieldVersion = false)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(30, 50);
			Timer *= 0.01f;
			if (ShoreFrame > 2)
			{
				ShoreFrame = 0;
			}
			if (IsBattleFieldVersion)
			{
				DrawRect.X = BaseRect.X + (BaseRect.Width + 1) * ShoreFrame;
			}
			else if (ShoreFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else if (ShoreFrame == 1)
			{
				DrawRect.X = 190;
			}
			else
			{
				DrawRect.X = 380;
			}
			ShoreFrame++;
		}
	}

	public void DrawShore(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet, vLocation, scale, 0f);
	}

	public void DrawShoreForBattlefield(SpriteBatch pointspritebatch)
	{
		switch (texturetouse1)
		{
		case TEXTUREToDrawWith.Tex_VikingIslands:
			WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands3:
			WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands3);
			break;
		default:
			WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands2);
			break;
		}
	}
}

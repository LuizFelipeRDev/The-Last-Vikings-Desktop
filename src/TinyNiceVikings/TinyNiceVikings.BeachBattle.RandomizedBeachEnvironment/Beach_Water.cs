using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.RandomizedBeachEnvironment;

internal class Beach_Water : GameObject
{
	internal static int SeaFrame;

	private float Timer;

	private Rectangle BaseRect;

	public Beach_Water(BeachWaterType bwt = BeachWaterType.ClearBlue)
	{
		BeachWaterType beachWaterType = BeachWaterType.ClearBlue;
		beachWaterType = bwt;
		BaseRect = BeachEnvironmentData.GetWaterRect(bwt);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight;
		vLocation.X = 4600f;
		SeaFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateSea(float DeltaTime)
	{
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			Timer = Game1.Rnd.Next(40, 40);
			Timer *= 0.01f;
			if (SeaFrame > 1)
			{
				SeaFrame = 0;
			}
			if (SeaFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 257;
			}
			SeaFrame++;
		}
	}

	public void DrawSea(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.vikingIslands, vLocation, scale, 0f);
	}
}

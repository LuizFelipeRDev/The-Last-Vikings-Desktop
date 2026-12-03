using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.RandomizedBeachEnvironment;

internal class SeaManager
{
	private List<Beach_Water> beachwater;

	public SeaManager(BeachWaterType beachwatertype)
	{
		float num = 512f * SceneData.PixelScale;
		float num2 = BeachBattleManager.ShorePoint;
		beachwater = new List<Beach_Water>();
		int num3 = 20;
		for (int i = 0; i <= num3; i++)
		{
			Beach_Water item = new Beach_Water(beachwatertype)
			{
				vLocation = 
				{
					X = num2
				}
			};
			num2 -= num / 2f;
			beachwater.Add(item);
		}
	}

	public void SetBeachColours(float Time, Vector3 Colour)
	{
		foreach (Beach_Water item in beachwater)
		{
			item.SetColours(TargetColoursOnly: true, Time, 0f, 0f, 0f, Colour.X, Colour.Y, Colour.Z);
		}
	}

	public void UpdateColours(float DeltaTime)
	{
		foreach (Beach_Water item in beachwater)
		{
			item.UpdateColours(DeltaTime);
		}
	}

	public void Updatebeachwater(float DeltaTime)
	{
		foreach (Beach_Water item in beachwater)
		{
			item.UpdateSea(DeltaTime);
		}
	}

	public void Drawbeachwater(SpriteBatch pointspritebatch)
	{
		foreach (Beach_Water item in beachwater)
		{
			item.DrawSea(pointspritebatch);
		}
	}
}

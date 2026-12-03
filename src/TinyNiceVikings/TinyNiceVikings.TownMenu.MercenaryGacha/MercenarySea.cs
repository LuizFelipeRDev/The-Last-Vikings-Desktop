using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.MainLayer;

namespace TinyNiceVikings.TownMenu.MercenaryGacha;

internal class MercenarySea
{
	private List<Sea> sea;

	public MercenarySea()
	{
		int num = 20;
		float num2 = 512f * SceneData.PixelScale;
		float num3 = 6000f;
		sea = new List<Sea>();
		for (int i = 0; i <= num; i++)
		{
			Sea item = new Sea
			{
				vLocation = 
				{
					X = num3
				}
			};
			num3 += num2 / 2f;
			sea.Add(item);
		}
	}

	public void UpdateMercenearySea(float DeltaTime)
	{
		foreach (Sea item in sea)
		{
			item.UpdateSea(DeltaTime);
		}
	}

	public void DrawMercenarySea(SpriteBatch pointspritebatch)
	{
		foreach (Sea item in sea)
		{
			item.DrawSea(pointspritebatch);
		}
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.Sky;

namespace TinyNiceVikings.TownMenu.World;

internal class MountainLayerManager
{
	private List<CloseMountainRange> closemountains;

	private GreenStarContainer greenstarcontainer;

	public MountainLayerManager()
	{
		int num = 1;
		float num2 = 512f * SceneData.PixelScale * (1f / (1f - SceneData.ZDepthOfMountains));
		float num3 = (0f - num2) * (float)num;
		num3 += 500f;
		float num4 = num3;
		closemountains = new List<CloseMountainRange>();
		for (int i = 0; i <= num; i++)
		{
			if (i == 0)
			{
				CloseMountainRange closeMountainRange = new CloseMountainRange(MountainRangeType.DownToWaterLeftMountainPiece);
				closeMountainRange.DrawOrigin.X = closeMountainRange.DrawRect.Width;
				closeMountainRange.vLocation.X = num4 + 490f;
				closemountains.Add(closeMountainRange);
			}
			if (i != num)
			{
				CloseMountainRange item = new CloseMountainRange(MountainRangeType.normal)
				{
					vLocation = 
					{
						X = num3
					}
				};
				num3 += num2;
				closemountains.Add(item);
			}
			else
			{
				CloseMountainRange item2 = new CloseMountainRange(MountainRangeType.DownToWaterMountainPiece)
				{
					vLocation = 
					{
						X = num3
					}
				};
				closemountains.Add(item2);
			}
		}
		greenstarcontainer = new GreenStarContainer();
	}

	public void UpdateMountainLayerManager(float DeltaTime)
	{
		greenstarcontainer.UpdateGreenStarContainer(DeltaTime);
		foreach (CloseMountainRange closemountain in closemountains)
		{
			closemountain.UpdateCloseMountains();
		}
	}

	public void DrawMountainLayerManager(SpriteBatch pointspritebatch)
	{
		foreach (CloseMountainRange closemountain in closemountains)
		{
			closemountain.DrawCloseMountains(pointspritebatch);
		}
		greenstarcontainer.DrawGreenStarContainer(pointspritebatch);
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeDestructionSystem
{
	private static List<BouncingExplodingThing> exploditingthings;

	internal static Rectangle GetWoodSplinterRect()
	{
		Rectangle result = default(Rectangle);
		switch (Game1.Rnd.Next(0, 10))
		{
		case 0:
			result = new Rectangle(132, 815, 8, 10);
			break;
		case 1:
			result = new Rectangle(141, 815, 6, 9);
			break;
		case 2:
			result = new Rectangle(148, 815, 8, 8);
			break;
		case 3:
			result = new Rectangle(156, 815, 10, 13);
			break;
		case 4:
			result = new Rectangle(168, 815, 15, 10);
			break;
		case 5:
			result = new Rectangle(132, 826, 6, 10);
			break;
		case 6:
			result = new Rectangle(139, 826, 10, 7);
			break;
		case 7:
			result = new Rectangle(150, 829, 8, 6);
			break;
		case 8:
			result = new Rectangle(159, 829, 8, 4);
			break;
		case 9:
			result = new Rectangle(150, 829, 8, 6);
			break;
		case 10:
			result = new Rectangle(159, 829, 8, 4);
			break;
		case 11:
			result = new Rectangle(168, 826, 10, 8);
			break;
		case 12:
			result = new Rectangle(132, 837, 7, 10);
			break;
		case 13:
			result = new Rectangle(140, 836, 11, 7);
			break;
		case 14:
			result = new Rectangle(152, 836, 10, 10);
			break;
		case 15:
			result = new Rectangle(163, 835, 13, 9);
			break;
		case 16:
			result = new Rectangle(140, 844, 11, 4);
			break;
		case 17:
			result = new Rectangle(132, 848, 8, 8);
			break;
		}
		return result;
	}

	public BarricadeDestructionSystem()
	{
		if (exploditingthings == null)
		{
			exploditingthings = new List<BouncingExplodingThing>();
			for (int i = 0; i < 50; i++)
			{
				exploditingthings.Add(new BouncingExplodingThing(GetWoodSplinterRect()));
				exploditingthings[i].bActive = false;
			}
		}
		else
		{
			for (int j = 0; j < exploditingthings.Count; j++)
			{
				exploditingthings[j].bActive = false;
			}
		}
	}

	public void HitBarricade(Vector2 CollisionPointOfProjectile)
	{
		int num = Game1.Rnd.Next(10, 15);
		for (int i = 0; i < exploditingthings.Count; i++)
		{
			if (num > 0 && exploditingthings[i].SpawnBouncingExploditingThing(CollisionPointOfProjectile, Game1.Rnd, 3f, 4f, -500, -300, -150, 150))
			{
				exploditingthings[i].SetAlpha(AlphaTargetOnly: false, 1f, 1f, 0f);
				num--;
			}
		}
	}

	public void DestroyBarricade()
	{
		for (int i = 0; i < 4; i++)
		{
			Vector2 startPosition = new Vector2(BarricadeObject.Xpos, Game1.Rnd.Next(-(int)BarricadeObject.DropHeightForCentralBit, 0));
			int num = Game1.Rnd.Next(10, 15);
			for (int j = 0; j < exploditingthings.Count; j++)
			{
				if (num > 0 && exploditingthings[j].SpawnBouncingExploditingThing(startPosition, Game1.Rnd, 3f, 4f, -500, -300, -150, 150))
				{
					exploditingthings[j].SetAlpha(AlphaTargetOnly: false, 1f, 1f, 0f);
					num--;
				}
			}
		}
	}

	public void UpdateBarricadeDestructionSystem(float DeltaTime)
	{
		for (int i = 0; i < exploditingthings.Count; i++)
		{
			exploditingthings[i].UpdateBouncingExplodingThing(DeltaTime);
		}
	}

	public void DrawBarricadeDestructionSystem(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < exploditingthings.Count; i++)
		{
			exploditingthings[i].DrawBouncingExplodingThing(pointspritebatch, AssetContainer.SpriteSheet2);
		}
	}
}

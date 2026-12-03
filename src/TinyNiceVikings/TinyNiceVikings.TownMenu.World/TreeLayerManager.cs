using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;
using TinyNiceVikings.TownMenu.World.MainLayer;
using TinyNiceVikings.TownMenu.World.TreeLayer;

namespace TinyNiceVikings.TownMenu.World;

internal class TreeLayerManager
{
	private List<Trees> trees;

	private BoatSkeleton boatskeleton;

	private Barrel barrel;

	private ScareCrow scarecrow;

	public TavernHouse tavernhouse;

	private MoneyPile moneypile;

	private MoneyPile moneypile2;

	public CaveOfTime caveoftime;

	private TavernBarrels tavernbarrels;

	private Crates crates;

	private TunnelOfTimeSignboard tunneloftimesignboard;

	private List<Waterfall> waterfall;

	public TreeLayerManager()
	{
		barrel = new Barrel();
		tavernbarrels = new TavernBarrels();
		boatskeleton = new BoatSkeleton();
		moneypile = new MoneyPile();
		moneypile2 = new MoneyPile();
		caveoftime = new CaveOfTime();
		tavernhouse = new TavernHouse();
		crates = new Crates();
		tunneloftimesignboard = new TunnelOfTimeSignboard();
		moneypile2.vLocation.X = -4760f;
		crates.DrawOrigin.Y = (float)crates.DrawRect.Height - SceneData.FloorHeight + 2f;
		crates.SetZDepth(0.15f);
		crates.vLocation.X = -850f;
		scarecrow = new ScareCrow();
		int num = 2;
		float num2 = 512f * SceneData.PixelScale * (1f / (1f - SceneData.ZDepthOfDarkerTrees));
		float num3 = (0f - num2) * (float)num;
		num3 += 1000f;
		float num4 = num3;
		this.waterfall = new List<Waterfall>();
		for (int i = 0; i < 4; i++)
		{
			switch (i)
			{
			case 0:
			{
				Waterfall waterfall = new Waterfall();
				waterfall.vLocation.Y += 50f;
				this.waterfall.Add(waterfall);
				break;
			}
			case 1:
			{
				Waterfall item3 = new Waterfall
				{
					vLocation = 
					{
						X = 1700f
					}
				};
				this.waterfall.Add(item3);
				break;
			}
			case 2:
			{
				Waterfall item2 = new Waterfall
				{
					vLocation = 
					{
						X = 600f
					}
				};
				this.waterfall.Add(item2);
				break;
			}
			default:
			{
				Waterfall item = new Waterfall
				{
					vLocation = 
					{
						X = -1500f
					}
				};
				this.waterfall.Add(item);
				break;
			}
			}
		}
		this.trees = new List<Trees>();
		for (int j = 0; j <= num; j++)
		{
			if (j != num)
			{
				Trees item4 = new Trees(TreeType.normal)
				{
					vLocation = 
					{
						X = num3
					}
				};
				num3 += num2;
				this.trees.Add(item4);
			}
			else
			{
				Trees item5 = new Trees(TreeType.DownToGroundTreePiece)
				{
					vLocation = 
					{
						X = num3
					}
				};
				this.trees.Add(item5);
			}
			if (j == 0)
			{
				Trees trees = new Trees(TreeType.DownToGroundLeftTreePiece);
				trees.DrawOrigin.X = trees.DrawRect.Width;
				trees.vLocation.X = num4 + 1000f;
				this.trees.Add(trees);
			}
		}
	}

	public void UpdateTrees(float DeltaTime)
	{
		tavernhouse.UpdateTavernHouse(DeltaTime);
		boatskeleton.UpdateBoatSkeleton(DeltaTime);
		caveoftime.UpdateCaveOfTime(DeltaTime);
		tunneloftimesignboard.UpdateTunnelOfTimeSignboard(DeltaTime);
		foreach (Trees tree in trees)
		{
			tree.UpdateTrees();
		}
		if (!GameFlags.IsSongkran)
		{
			return;
		}
		foreach (Waterfall item in waterfall)
		{
			item.UpdateWaterfall(DeltaTime);
		}
	}

	public void DrawTrees(SpriteBatch pointspritebatch)
	{
		foreach (Trees tree in trees)
		{
			tree.DrawTrees(pointspritebatch);
		}
		if (GameFlags.IsSongkran)
		{
			foreach (Waterfall item in waterfall)
			{
				item.DrawWaterfall(pointspritebatch);
			}
		}
		boatskeleton.DrawBoatSkeleton(pointspritebatch);
		barrel.DrawBarrel(pointspritebatch);
		scarecrow.DrawScareCrow(pointspritebatch);
		moneypile.DrawMoneyPile(pointspritebatch);
		moneypile2.DrawMoneyPile(pointspritebatch);
		caveoftime.DrawCaveOfTime(pointspritebatch);
		tavernhouse.DrawTavernHouse(pointspritebatch);
		tunneloftimesignboard.DrawTunnelOfTimeSignboard(pointspritebatch);
		crates.DrawCrates(pointspritebatch);
		tavernbarrels.DrawTavernBarrels(pointspritebatch);
	}
}

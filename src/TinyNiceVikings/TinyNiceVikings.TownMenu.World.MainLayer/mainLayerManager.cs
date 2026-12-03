using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.TownMenu.VillageData;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class mainLayerManager
{
	private List<Ground> ground;

	private CampFireGlowOnGrass campfireandtrees;

	private CampFireObject campfire = new CampFireObject(LayerZero.GetCampFire());

	private FireflyManager fireflymanager;

	private Shore shore;

	private Shoreleft shoreleft;

	private List<Sea> sea;

	private List<Sea> sealeft;

	private BlackSmith blacksmith;

	private Lumberjack lumberjack;

	private EV_ChristmasPresent xmaspresent;

	public mainLayerManager()
	{
		int num = 5;
		float num2 = 512f * SceneData.PixelScale;
		float num3 = (0f - num2) * (float)num;
		int num4 = 2;
		float num5 = 4600f;
		float num6 = -6090f;
		num3 += 3072f;
		ground = new List<Ground>();
		for (int i = 0; i <= num; i++)
		{
			Ground item = new Ground
			{
				vLocation = 
				{
					X = num3
				}
			};
			num3 += num2;
			ground.Add(item);
		}
		sea = new List<Sea>();
		for (int j = 0; j <= num4; j++)
		{
			Sea item2 = new Sea
			{
				vLocation = 
				{
					X = num5
				}
			};
			num5 += num2 / 2f;
			sea.Add(item2);
		}
		sealeft = new List<Sea>();
		for (int k = 0; k <= num4; k++)
		{
			Sea item3 = new Sea
			{
				vLocation = 
				{
					X = num6
				}
			};
			num6 -= num2 / 2f;
			sea.Add(item3);
		}
		campfireandtrees = new CampFireGlowOnGrass();
		fireflymanager = new FireflyManager();
		shore = new Shore(BeachGroundType.Sand);
		shoreleft = new Shoreleft();
		blacksmith = new BlackSmith();
		lumberjack = new Lumberjack();
		xmaspresent = new EV_ChristmasPresent();
	}

	public void UpdatemainLayerManager(float DeltaTime, Player player)
	{
		foreach (Ground item in ground)
		{
			item.UpdateGround(DeltaTime);
		}
		foreach (Sea item2 in sea)
		{
			item2.UpdateSea(DeltaTime);
		}
		campfireandtrees.UpdateCampFireGlowOnGrass(DeltaTime);
		campfire.UpdateCampFireObject(DeltaTime);
		fireflymanager.UpdateFireflyManager(DeltaTime);
		shore.UpdateShore(DeltaTime);
		blacksmith.UpdateBlackSmith(DeltaTime);
		lumberjack.UpdateLumberjack(DeltaTime);
		shoreleft.UpdateShoreleft(DeltaTime);
		xmaspresent.UpdateEV_ChristmasPresent(DeltaTime, player);
	}

	public void DrawmainLayerManager(SpriteBatch pointspritebatch)
	{
		fireflymanager.DrawFireFlyManager(pointspritebatch);
		foreach (Ground item in ground)
		{
			item.DrawGround(pointspritebatch);
		}
		foreach (Sea item2 in sea)
		{
			item2.DrawSea(pointspritebatch);
		}
		campfire.DrawCampfireObject(pointspritebatch);
		campfireandtrees.DrawCampFireGlowOnGrass(pointspritebatch);
		shore.DrawShore(pointspritebatch);
		shoreleft.DrawShoreleft(pointspritebatch);
		xmaspresent.DrawEV_ChristmasPresent(pointspritebatch);
	}

	public void DrawmainLayerManagerInBlack(SpriteBatch pointspritebatch)
	{
		foreach (Ground item in ground)
		{
			item.SetAllColours(0f, 0f, 0f);
			item.DrawGround(pointspritebatch);
			item.SetAllColours(1f, 1f, 1f);
		}
		foreach (Sea item2 in sea)
		{
			item2.SetAllColours(0f, 0f, 0f);
			item2.DrawSea(pointspritebatch);
			item2.SetAllColours(1f, 1f, 1f);
		}
		shoreleft.SetAllColours(0f, 0f, 0f);
		shoreleft.DrawShoreleft(pointspritebatch);
		shoreleft.SetAllColours(1f, 1f, 1f);
	}
}

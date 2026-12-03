using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

namespace TinyNiceVikings.WeaponMergeReveal;

internal class MergeWorldManager
{
	private static ForgeSky vforgesky;

	private static VCeilingRocks vceilingrocks;

	private static vWeaponSmith vweaponsmith;

	private static vSpikesAndPlatform vspikesandplatform;

	private static vForgeFloor Vforgefloor;

	private static List<vHellFire> vhellfire;

	public MergeWorldManager()
	{
		if (vforgesky == null)
		{
			vforgesky = new ForgeSky();
			vceilingrocks = new VCeilingRocks();
			vweaponsmith = new vWeaponSmith();
			vspikesandplatform = new vSpikesAndPlatform();
			Vforgefloor = new vForgeFloor();
			vhellfire = new List<vHellFire>();
			int num = -210;
			for (int i = 0; i <= 6; i++)
			{
				vHellFire item = new vHellFire
				{
					vLocation = 
					{
						X = num
					}
				};
				num += 65;
				vhellfire.Add(item);
			}
		}
	}

	public void UpdateMergeWorldManager(float DeltaTime)
	{
		vspikesandplatform.UpdateVSpikesAndPlatform(DeltaTime);
		vweaponsmith.UpdatevWeaponSmith(DeltaTime);
		vceilingrocks.UpdateVCeilingRocks(DeltaTime);
		foreach (vHellFire item in vhellfire)
		{
			item.UpdateAnimation(DeltaTime);
		}
	}

	public void DrawMergeWorldManager(SpriteBatch pointspritebatch)
	{
		vforgesky.DrawForgeSky(pointspritebatch);
		foreach (vHellFire item in vhellfire)
		{
			item.DrawvHellFire(pointspritebatch);
		}
		vceilingrocks.DrawVCeilingRocks(pointspritebatch);
		vspikesandplatform.DrawVSpikesAndPlatform(pointspritebatch);
		vweaponsmith.DrawvWeaponSmith(pointspritebatch);
		Vforgefloor.DrawvForgeFloor(pointspritebatch);
	}
}

using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class VWorld
{
	private static ValSky valsky;

	private static List<GameObject> environmentpieces;

	private static VSun vsun;

	private static VCloudLayer vcloudlayer;

	private static VMountains vmountains;

	private static vFloor VFloor;

	public VWorld()
	{
		if (valsky == null)
		{
			valsky = new ValSky();
			vcloudlayer = new VCloudLayer();
			vsun = new VSun();
			vmountains = new VMountains();
			VFloor = new vFloor();
		}
	}

	public void UpdateVWorld(float DeltaTime)
	{
		VFloor.UpdatevFloor();
		vcloudlayer.UpdateVCloudLayer(DeltaTime);
	}

	public void DrawVWorld(SpriteBatch pointspritebatch)
	{
		valsky.DrawValSky(pointspritebatch);
		vcloudlayer.DrawVCloudLayer(pointspritebatch);
		vsun.DrawVSun(pointspritebatch);
		vmountains.DrawVMountains(pointspritebatch);
		VFloor.DrawvFloor(pointspritebatch);
	}
}

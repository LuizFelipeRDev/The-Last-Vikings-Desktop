using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.VillageData;
using TinyNiceVikings.TownMenu.World.MainLayer.Fireflies;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class FireflyManager
{
	private List<Firefly> fireflies;

	private List<PurpleGlowBalls> purpleglowballs;

	private List<Firefly> firefliesForTunnelOfTime;

	private List<GhostBankWisp> ghostbankwisp;

	public FireflyManager()
	{
		purpleglowballs = new List<PurpleGlowBalls>();
		int num = Game1.Rnd.Next(4, 10);
		for (int i = 0; i < num; i++)
		{
			PurpleGlowBalls item = new PurpleGlowBalls();
			purpleglowballs.Add(item);
		}
		ghostbankwisp = new List<GhostBankWisp>();
		int num2 = Game1.Rnd.Next(10, 18);
		for (int j = 0; j < num; j++)
		{
			GhostBankWisp item2 = new GhostBankWisp();
			ghostbankwisp.Add(item2);
		}
		fireflies = new List<Firefly>();
		int num3 = Game1.Rnd.Next(8, 25);
		for (int k = 0; k < num3; k++)
		{
			Firefly item3 = new Firefly(LayerZero.GetFireFlySpawn());
			fireflies.Add(item3);
		}
		firefliesForTunnelOfTime = new List<Firefly>();
		int num4 = Game1.Rnd.Next(3, 6);
		for (int l = 0; l < num4; l++)
		{
			Firefly item4 = new Firefly(LayerZero.GetFireFlyForTunnelOfTimeSpawn());
			firefliesForTunnelOfTime.Add(item4);
		}
	}

	public void UpdateFireflyManager(float DeltaTime)
	{
		for (int i = 0; i < fireflies.Count; i++)
		{
			fireflies[i].UpdateFireFLy(DeltaTime);
		}
		for (int j = 0; j < purpleglowballs.Count; j++)
		{
			purpleglowballs[j].UpdatePurpleGlowBalls(DeltaTime);
		}
		for (int k = 0; k < firefliesForTunnelOfTime.Count; k++)
		{
			firefliesForTunnelOfTime[k].UpdateFireFLy(DeltaTime);
		}
		for (int l = 0; l < ghostbankwisp.Count; l++)
		{
			ghostbankwisp[l].UpdateGhostBankWisp(DeltaTime);
		}
	}

	public void DrawFireFlyManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < fireflies.Count; i++)
		{
			fireflies[i].DrawFirefly(pointspritebatch);
		}
		for (int j = 0; j < purpleglowballs.Count; j++)
		{
			purpleglowballs[j].DrawPurpleGlowBalls(pointspritebatch);
		}
		for (int k = 0; k < firefliesForTunnelOfTime.Count; k++)
		{
			firefliesForTunnelOfTime[k].DrawFirefly(pointspritebatch);
		}
		for (int l = 0; l < ghostbankwisp.Count; l++)
		{
			ghostbankwisp[l].DrawGhostBankWisp(pointspritebatch);
		}
	}
}

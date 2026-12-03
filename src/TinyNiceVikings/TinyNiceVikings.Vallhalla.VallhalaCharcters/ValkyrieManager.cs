using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters;

internal class ValkyrieManager
{
	public List<Valkyrie> Valkyries;

	public bool AreCarryingViking;

	public bool DropVikingNow;

	public bool DropRelicNow;

	private float Timer;

	public bool ValkyriesHaveFlownOff;

	public ValkyrieManager()
	{
		Timer = -10000f;
		Valkyries = new List<Valkyrie>();
		for (int i = 0; i < 2; i++)
		{
			Valkyrie item = new Valkyrie(i);
			Valkyries.Add(item);
		}
		AreCarryingViking = true;
		ValkyriesHaveFlownOff = false;
	}

	public void UpdateValkyrieManager(float DeltaTime, bool StartLerpToTown, Player player)
	{
		for (int i = 0; i < Valkyries.Count; i++)
		{
			Valkyries[i].UpdateValkyrie(DeltaTime * 2f, StartLerpToTown);
		}
		DropVikingNow = false;
		DropRelicNow = false;
		if (Valkyries[0].DropNow)
		{
			DropRelicNow = true;
			Timer = 0f;
		}
		if (Valkyries[1].DropNow)
		{
			DropVikingNow = true;
			Timer = 0f;
		}
		Timer += DeltaTime;
		if (Timer > 1f)
		{
			ValkyriesHaveFlownOff = true;
		}
	}

	public void DrawValkyrieManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < Valkyries.Count; i++)
		{
			Valkyries[i].DrawValkyrie(pointspritebatch);
		}
	}
}

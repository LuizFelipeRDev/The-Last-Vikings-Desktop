using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.HeroSpecials.TeleportEffect;

internal class TeleportEffectManager
{
	private List<TeleportEffect> teleporteffects;

	private TeleportLogoManager teleportlogo;

	private bool HasTeleported;

	public TeleportEffectManager()
	{
		teleporteffects = new List<TeleportEffect>();
		float YHeight = 0f;
		while (YHeight < Sengine.ReferenceScreenRes.Y)
		{
			TeleportEffect item = new TeleportEffect(ref YHeight);
			teleporteffects.Add(item);
		}
		teleportlogo = new TeleportLogoManager();
		HasTeleported = false;
	}

	public void UpdateTeleportEffectManager(float DeltaTime, ref bool BlockGame)
	{
		bool flag = true;
		for (int i = 0; i < teleporteffects.Count; i++)
		{
			if (teleporteffects[i].bActive)
			{
				flag = false;
			}
			teleporteffects[i].UpdateTeleportEffect(DeltaTime);
		}
		if (flag)
		{
			BlockGame = true;
		}
		teleportlogo.UpdateTeleportLogoManager(DeltaTime);
		if (BlockGame && !HasTeleported && teleportlogo.IsComplete)
		{
			HasTeleported = true;
			HeroSpecialsManager.TeleportToNextTownNow = true;
		}
	}

	public void DrawTeleportEffectManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < teleporteffects.Count; i++)
		{
			teleporteffects[i].DrawTeleportEffect(pointspritebatch);
		}
		teleportlogo.DrawTeleportLogoManager(pointspritebatch);
	}
}

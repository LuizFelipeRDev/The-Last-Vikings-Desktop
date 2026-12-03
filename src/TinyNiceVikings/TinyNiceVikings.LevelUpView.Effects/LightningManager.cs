using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;

namespace TinyNiceVikings.LevelUpView.Effects;

internal class LightningManager
{
	private List<LightningPiece> lightningpieces;

	public bool AllAreOn;

	private float ExtraTimer;

	public LightningManager()
	{
		AllAreOn = true;
		lightningpieces = new List<LightningPiece>();
	}

	public void StartNewLightningStrike(Vector2 PillarTopInWorldSpace)
	{
		SoundEffectsManager.PlaySpecificSound(SoundEffectType.Lightning);
		lightningpieces = new List<LightningPiece>();
		PillarTopInWorldSpace.X += Game1.Rnd.Next(-20, 20);
		bool flag = true;
		if (Game1.Rnd.Next(0, 2) == 1)
		{
			flag = false;
		}
		int num = 0;
		while (PillarTopInWorldSpace.Y > -800f)
		{
			LightningPiece item = new LightningPiece(flag, ref PillarTopInWorldSpace);
			lightningpieces.Add(item);
			flag = !flag;
			num++;
			if (num > 20)
			{
				break;
			}
		}
		int num2 = 0;
		for (int num3 = lightningpieces.Count - 1; num3 > -1; num3--)
		{
			lightningpieces[num3].SetLightningPiecDelay(num2);
			num2++;
		}
		AllAreOn = false;
		ExtraTimer = 0.1f;
	}

	public void UpdateLghtning(float DeltaTime)
	{
		bool flag = true;
		for (int i = 0; i < lightningpieces.Count; i++)
		{
			lightningpieces[i].UpdateLightning(DeltaTime);
			if (!lightningpieces[i].bActive)
			{
				flag = false;
			}
		}
		if (flag)
		{
			ExtraTimer -= DeltaTime;
			if (ExtraTimer < 0f)
			{
				AllAreOn = true;
			}
		}
	}

	public void DrawLightningManager(SpriteBatch pointspritebatch)
	{
		for (int i = 0; i < lightningpieces.Count; i++)
		{
			lightningpieces[i].DrawLightningPiece(pointspritebatch);
		}
	}
}

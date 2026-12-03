using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LevelUpView.Effects;

internal class LUEffectsManager
{
	public bool LightningWhiteFlashIsOn;

	private float Timer;

	private float BaseTimer;

	private GameObject FullSCreenWhite;

	private List<LightningManager> lightningmanager;

	public bool LightningIsComplete;

	private int StrikeCounter;

	private float StartTimer;

	public LUEffectsManager()
	{
		LightningWhiteFlashIsOn = false;
		FullSCreenWhite = new GameObject();
		FullSCreenWhite.DrawRect = Game1.WHitePixelRect;
		lightningmanager = new List<LightningManager>();
		LightningIsComplete = false;
		StrikeCounter = Game1.Rnd.Next(3, 5);
		StartTimer = 1f;
	}

	public void UpdateLUEffectsManager(bool SecondaryGlowIsAtOne, float DeltaTime, Vector2 PillarPosition)
	{
		if (!SecondaryGlowIsAtOne || LightningIsComplete)
		{
			return;
		}
		if (SecondaryGlowIsAtOne && StartTimer > 0f)
		{
			StartTimer -= DeltaTime;
			return;
		}
		if (LightningWhiteFlashIsOn)
		{
			Timer -= DeltaTime;
		}
		else
		{
			bool flag = true;
			for (int i = 0; i < lightningmanager.Count; i++)
			{
				lightningmanager[i].UpdateLghtning(DeltaTime);
				if (!lightningmanager[i].AllAreOn)
				{
					flag = false;
				}
			}
			if (flag)
			{
				Timer = -1f;
			}
		}
		if (!(Timer < 0f))
		{
			return;
		}
		if (!LightningWhiteFlashIsOn)
		{
			LightningWhiteFlashIsOn = true;
			Timer = Game1.Rnd.Next(5, 10);
			Timer *= 0.01f;
			return;
		}
		StrikeCounter--;
		lightningmanager = new List<LightningManager>();
		int num = Game1.Rnd.Next(1, 4);
		for (int j = 0; j < num; j++)
		{
			LightningManager lightningManager = new LightningManager();
			lightningManager.StartNewLightningStrike(PillarPosition);
			lightningmanager.Add(lightningManager);
		}
		LightningWhiteFlashIsOn = false;
		Timer = Game1.Rnd.Next(20, 35);
		Timer *= 0.01f;
		if (StrikeCounter < 0)
		{
			LightningIsComplete = true;
		}
	}

	public void DrawLUEffectsManager(SpriteBatch pointspritebatch)
	{
		if (LightningIsComplete)
		{
			return;
		}
		if (LightningWhiteFlashIsOn)
		{
			FullSCreenWhite.fAlpha = 0.6f;
			FullSCreenWhite.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
			return;
		}
		for (int i = 0; i < lightningmanager.Count; i++)
		{
			lightningmanager[i].DrawLightningManager(pointspritebatch);
		}
	}
}

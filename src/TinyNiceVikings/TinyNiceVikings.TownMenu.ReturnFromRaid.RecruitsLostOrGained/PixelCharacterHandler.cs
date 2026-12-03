using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.VikingCharacters;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.RecruitsLostOrGained;

internal class PixelCharacterHandler
{
	public List<Character> StartingCharacters;

	private List<Character> Villagers;

	private List<Character> NewVikings;

	public int DeadGuysDrawCounter;

	private int DeadGuysTargetCounter;

	private float Timer;

	private bool Killing;

	public bool KillingIsComplete;

	private bool SpawningNewRecruits;

	public bool NewRecruitsFinishedSpawning;

	public int newguysspawncounter;

	public int StaringCounter;

	public PixelCharacterHandler(Player player, int StartingCharacterCount, int AfterDeathCount, int AfterSpawnCount, int GachaCount)
	{
		Killing = false;
		DeadGuysTargetCounter = StartingCharacterCount - AfterDeathCount;
		StartingCharacters = new List<Character>();
		int num = AfterDeathCount + GachaCount;
		StaringCounter = StartingCharacterCount;
		if (StartingCharacterCount > num)
		{
			num = StartingCharacterCount;
		}
		for (int i = 0; i < StartingCharacterCount; i++)
		{
			Character randomViking = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: false);
			randomViking.SetTextureToUse(AssetContainer.PeopleSheet);
			StartingCharacters.Add(randomViking);
		}
		Villagers = new List<Character>();
		NewVikings = new List<Character>();
		for (int j = 0; j < GachaCount; j++)
		{
			if (j >= 0)
			{
				Character randomViking2 = GetViking.GetRandomViking(SceneData.PixelScale, useWorldOffsetDraw: false);
				randomViking2.SetTextureToUse(AssetContainer.PeopleSheet);
				randomViking2.SetDrawOriginToCentre();
				Villagers.Add(randomViking2);
			}
		}
		float num2 = 50f;
		if ((float)num * num2 > 800f)
		{
			num2 = 800f / (float)num;
		}
		float num3 = 512f - (float)num / 2f * num2;
		float y = 480f;
		float num4 = num3;
		for (int k = 0; k < StartingCharacters.Count; k++)
		{
			StartingCharacters[k].vLocation = new Vector2(num3 + num2 - num2 * 0.5f, y);
			num3 += num2;
			if (k == AfterDeathCount - 1)
			{
				num4 = num3;
			}
		}
		for (int l = 0; l < Villagers.Count; l++)
		{
			Villagers[l].vLocation = new Vector2(num4 + num2 - num2 * 0.5f, y);
			num4 += num2;
		}
		player.playerarmy.AddUnitToArmy(-(StartingCharacterCount - AfterDeathCount));
	}

	public void StartDeath()
	{
		DeadGuysDrawCounter = 0;
		Timer = 0f;
		Killing = true;
		if (DeadGuysTargetCounter == 0 || DeadGuysTargetCounter < 0)
		{
			if (DeadGuysTargetCounter < 0)
			{
				DeadGuysTargetCounter = 0;
			}
			Killing = false;
			KillingIsComplete = true;
		}
	}

	public void StartSpawningNewRecruits()
	{
		SpawningNewRecruits = true;
		Timer = 0f;
		newguysspawncounter = 0;
		if (Villagers.Count == 0)
		{
			NewRecruitsFinishedSpawning = true;
		}
	}

	public void UpdatePixelCharacterHandler(float DeltaTime)
	{
		if (Killing && !KillingIsComplete)
		{
			Timer += DeltaTime;
			if (Timer > 0.05f)
			{
				DeadGuysDrawCounter++;
				Timer = 0f;
			}
			if (DeadGuysDrawCounter == DeadGuysTargetCounter)
			{
				KillingIsComplete = true;
			}
		}
		if (!SpawningNewRecruits || NewRecruitsFinishedSpawning)
		{
			return;
		}
		Timer += DeltaTime;
		if (Timer > 0.05f)
		{
			Timer = 0f;
			newguysspawncounter++;
			if (newguysspawncounter == Villagers.Count)
			{
				SpawningNewRecruits = false;
				NewRecruitsFinishedSpawning = true;
			}
		}
	}

	public void DrawPixelCharacterHandler(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < StartingCharacters.Count - DeadGuysDrawCounter; i++)
		{
			StartingCharacters[i].DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Offset);
		}
		for (int j = 0; j < newguysspawncounter; j++)
		{
			Villagers[j].DrawCharacterWithInternalTexturePointer(pointspritebatch, AssetContainer.PixelFont, Offset);
			TextFunctions.DrawJustifiedText("!", 4f, Villagers[j].vLocation + new Vector2(0f, -65f) + Offset, Color.GreenYellow, 0.5f + 0.5f * FlashingAlpha.Fast.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}

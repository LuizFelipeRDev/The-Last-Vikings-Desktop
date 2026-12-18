using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu.PotionTavern.PetUI.InfoTab;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.PIcon;

internal class petIconGrid
{
	private List<PetIcon> peticons;

	internal void AddKeyboardFocusTargets(List<KeyboardFocusTarget> targets)
	{
		for (int i = 0; i < peticons.Count; i++)
		{
			PetIcon petIcon = peticons[i];
			HeroIconFrame frame = petIcon.heroframe;
			Vector2 center = petIcon.vLocation;
			Vector2 size = new Vector2(frame.DrawRect.Width * frame.scale, frame.DrawRect.Height * frame.scale * Sengine.ScreenRatioUpwardsMultiplier.Y);
			targets.Add(KeyboardFocusTarget.Tap(KeyboardFocusManager.MakeScreenRect(center, size), center, useReleaseTap: true, useMultiTouchTap: false));
		}
	}

	public bool EmptyRelaseTapInput;

	public bool EmptyTapInput;

	public petIconGrid(Player player)
	{
		peticons = new List<PetIcon>();
		List<int> displayOrderForPets = PetData.GetDisplayOrderForPets(player);
		int num = 0;
		for (int i = 0; i < displayOrderForPets.Count; i++)
		{
			if (i == 17)
			{
				num = 2;
			}
			PetIcon item = new PetIcon((PETTYPE)displayOrderForPets[i], player)
			{
				vLocation = new Vector2(((float)((i + num) % 5) + 0.5f) * 130f + 62f + 200f, 150f + (float)(i / 5) * (110f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier))
			};
			peticons.Add(item);
		}
	}

	public void ResetTicks(Player player)
	{
		for (int i = 0; i < peticons.Count; i++)
		{
			peticons[i].SetTick(player);
		}
	}

	public PETTYPE UpdatepetIconGrid(float DeltaTime, Player player, Vector2 Offset, out bool somethinghasbeentapped)
	{
		EmptyTapInput = false;
		EmptyRelaseTapInput = false;
		if (Offset != Vector2.Zero)
		{
			EmptyRelaseTapInput = true;
			EmptyTapInput = true;
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		}
		else
		{
			float num = peticons[peticons.Count - 1].vLocation.Y + 40f;
			if (!(player.player.touchinput.MultiTouchTapArray[0].X >= 0f) || !(player.player.touchinput.MultiTouchTapArray[0].Y < num) || player.player.touchinput.MultiTouchTapArray[0].X > PDInfoTabManager.PetInfoTabWidth)
			{
			}
			if (player.player.touchinput.ReleaseTapArray[0].X >= 0f && player.player.touchinput.ReleaseTapArray[0].Y < num && !(player.player.touchinput.ReleaseTapArray[0].X > PDInfoTabManager.PetInfoTabWidth))
			{
			}
		}
		PETTYPE result = PETTYPE.None;
		somethinghasbeentapped = false;
		for (int i = 0; i < peticons.Count; i++)
		{
			bool flag = peticons[i].UpdatePetIcon(DeltaTime, player, Offset);
			if (flag)
			{
				EmptyTapInput = true;
				EmptyRelaseTapInput = true;
			}
			if (!flag || somethinghasbeentapped)
			{
				continue;
			}
			somethinghasbeentapped = true;
			for (int j = 0; j < peticons.Count; j++)
			{
				if (i == j)
				{
					peticons[j].Select(!peticons[j].heroframe.Selected);
				}
				else
				{
					peticons[j].Select(_Selected: false);
				}
			}
			if (peticons[i].heroframe.Selected)
			{
				result = peticons[i].pettype;
			}
		}
		if (EmptyRelaseTapInput)
		{
			player.player.touchinput.ReleaseTapArray[0].X = -10000f;
		}
		else if (EmptyTapInput)
		{
			player.player.touchinput.MultiTouchTapArray[0].X = -10000f;
		}
		return result;
	}

	public void DrawpetIconGrid(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < peticons.Count; i++)
		{
			peticons[i].DrawPetIcon(pointspritebatch, Offset);
		}
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.TownMenu.MapViewer.Icons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.PotionTavern.PetUI.PIcon;

internal class PetIcon : AnimatedGameObject
{
	private Texture2D texturetodrawwith;

	private bool IsUnlocked;

	public HeroIconFrame heroframe;

	private DualSinOscillator oscillator;

	public PETTYPE pettype;

	private bool ShowingIsNew;

	private NewRelicReveal newrelicreveal;

	private bool ShowingLevel;

	private string LvlString;

	public bool SHowingSelectedStatus;

	public HeroSelectedStatus selectedstatusicon;

	public PetIcon(PETTYPE _pettype, Player player)
	{
		pettype = _pettype;
		heroframe = new HeroIconFrame(EVOLUTIONTYPE.None, ScaleDownForUltraWide: true);
		oscillator = new DualSinOscillator(MathStuff.getRandomFloat(0.1f, 0.9f, Game1.Rnd), MathStuff.getRandomFloat(0.1f, 0.9f, Game1.Rnd), MathStuff.getRandomFloat(3f, 5f, Game1.Rnd), MathStuff.getRandomFloat(4f, 7f, Game1.Rnd));
		int Farmes = 0;
		float FrameRate = 0f;
		Weapon weapon = Weapon.Atgeir;
		DrawRect = PetData.GetPetAnimation(pettype, ref Farmes, ref FrameRate, ref texturetodrawwith, ref weapon);
		SetUpAnimation(DrawRect, Farmes, StartOnRandomFrame: false, FrameRate, FrameRate, Game1.Rnd);
		scale = 64f / (float)Math.Max(DrawRect.Width, DrawRect.Height);
		scale *= Sengine.UltraWideSreenDownardsMultiplier;
		SetDrawOriginToCentre();
		IsUnlocked = player.petinventory.petstatuses[(int)pettype].GetUnlcoked();
		if (!IsUnlocked)
		{
			SetAllColours(0f, 0f, 0f);
			SetAlpha(0.8f);
		}
		SetTick(player);
		ShowingLevel = false;
		if (IsUnlocked)
		{
			ShowingLevel = true;
			if (player.petinventory.petstatuses[(int)pettype].IsAtMaxLevel())
			{
				LvlString = "MAX";
			}
			else
			{
				LvlString = "LVL:" + player.petinventory.petstatuses[(int)pettype].GetEXPLevel();
			}
		}
	}

	public void SetTick(Player player)
	{
		if (player.petinventory.IsThisPetEquipped(pettype))
		{
			if (selectedstatusicon == null)
			{
				selectedstatusicon = new HeroSelectedStatus(ScaleDownForUltraWide: true);
			}
			SHowingSelectedStatus = true;
			selectedstatusicon.ShowingSinglePlayer = true;
			selectedstatusicon.ShowingMultiPlayer = false;
		}
		else
		{
			SHowingSelectedStatus = false;
		}
	}

	public void Select(bool _Selected)
	{
		if (_Selected)
		{
			heroframe.Select();
		}
		else
		{
			heroframe.Deselect();
		}
	}

	public bool UpdatePetIcon(float DeltaTime, Player player, Vector2 Offset)
	{
		bool result = false;
		UpdateAnimation(DeltaTime);
		heroframe.UpdateHeroIconFrame(DeltaTime);
		if (Offset == Vector2.Zero && player.player.touchinput.ReleaseTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation, heroframe.scale, heroframe.DrawRect.Width, (float)heroframe.DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, player.player.touchinput.ReleaseTapArray[0]))
		{
			result = true;
		}
		oscillator.UpdateDualSinOscillator(DeltaTime);
		return result;
	}

	public void DrawPetIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		heroframe.DrawHeroIconFrame(pointspritebatch, Offset + vLocation);
		Draw(pointspritebatch, texturetodrawwith, Offset + oscillator.CurrentOffset);
		if (SHowingSelectedStatus)
		{
			selectedstatusicon.DrawHeroSelectedStatus(pointspritebatch, Offset + vLocation + heroframe.vLocation);
		}
		if (ShowingLevel)
		{
			TextFunctions.DrawTextWithDropShadow(LvlString, 2f * Sengine.UltraWideSreenDownardsMultiplier, new Vector2(-43f * Sengine.UltraWideSreenDownardsMultiplier, -43f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier) + Offset + vLocation, Color.White, 0.6f, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}

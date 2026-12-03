using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.SeasonalEvents;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class EV_ChristmasPresent : GameObject
{
	private string XmasStrimg;

	private string XmasStrimgZero;

	private GameObject SxmasStringObj;

	private bool DoubleString;

	private bool WaitingTopOpen;

	private float XSpeed;

	private float JumpOffset;

	private bool Jumping;

	private float Gravbity;

	internal static bool HasCheckedSantos;

	private bool HasTheUnlocked;

	private int Bounces;

	private bool WaitingForServer;

	private bool WrongDay;

	private int StartingMonth;

	private int EndingDayOfTheMonth;

	private int EndingMonth;

	private HEROTYPE rewardhero;

	private bool HasGivenReward;

	public EV_ChristmasPresent()
	{
		EndingDayOfTheMonth = 25;
		EndingMonth = 12;
		StartingMonth = 12;
		XmasStrimg = " ";
		XmasStrimgZero = " ";
		HasCheckedSantos = false;
		DrawRect = new Rectangle(696, 721, 40, 41);
		rewardhero = HEROTYPE.EV_SantosClaws;
		if (GameFlags.IsCNY)
		{
			DrawRect = new Rectangle(704, 721, 32, 35);
			EndingMonth = 2;
			EndingDayOfTheMonth = 4;
			rewardhero = HEROTYPE.EV_ChickenLicken;
			StartingMonth = 1;
		}
		if (GameFlags.IsCNYTwo)
		{
			DrawRect = new Rectangle(704, 721, 32, 35);
			EndingMonth = 2;
			EndingDayOfTheMonth = 25;
			rewardhero = HEROTYPE.EV_DogHero;
			StartingMonth = 2;
		}
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 390f;
		DrawOrigin.Y = DrawRect.Height;
		SxmasStringObj = new GameObject();
		SxmasStringObj.scale = AssetContainer.TextBoxTextSize;
		SetAllColours(1f, 1f, 0f);
		SxmasStringObj.scale = AssetContainer.TextScaleFour;
		SxmasStringObj.vLocation = new Vector2(0f, -140f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.WorldOriginandScale.Z);
		SxmasStringObj.SetAllColours(ColourData.GoldTextColour);
		JumpOffset = 0f;
		XmasStrimgZero = Localization.GetText(2757);
	}

	public void UpdateEV_ChristmasPresent(float DeltaTime, Player player)
	{
		if ((!AssetContainer.IsChristmas && !GameFlags.IsCNY && !GameFlags.IsCNYTwo) || menuStateManager.menustate != MenuState.CampFire)
		{
			return;
		}
		if (DateTime.UtcNow.Month != EndingMonth)
		{
			AssetContainer.IsChristmas = false;
		}
		if (!HasCheckedSantos)
		{
			HasCheckedSantos = true;
			if (player.herostatusinfo.herostatuses[(int)rewardhero].Getherocollectedstatus() == HeroCollectedState.NeverBeenFound)
			{
				HasTheUnlocked = false;
			}
			else
			{
				HasTheUnlocked = true;
				DrawRect = new Rectangle(977, 864, 47, 31);
				DrawOrigin.Y = DrawRect.Height;
			}
		}
		DrawOrigin.Y = DrawRect.Height;
		int day = DateTime.UtcNow.Day;
		int num = 0;
		if (AssetContainer.IsChristmas)
		{
			num = 25 - day;
		}
		else if (DateTime.UtcNow.Month < EndingMonth)
		{
			if (StartingMonth == 1)
			{
				num = 31 - day;
				num += EndingDayOfTheMonth;
			}
		}
		else
		{
			num = EndingDayOfTheMonth - day;
		}
		if (num < 1)
		{
			DoubleString = false;
			XmasStrimg = Localization.GetText(2759);
			SxmasStringObj.AlphaCycle(0.5f, 1f, 0.5f);
			WaitingTopOpen = true;
		}
		else
		{
			DoubleString = true;
			XmasStrimg = string.Format(Localization.GetText(2758), num);
		}
		SxmasStringObj.UpdateColours(DeltaTime);
		Vector2 location = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
		if (HasTheUnlocked)
		{
			vLocation.X = 380f;
			Jumping = false;
			JumpOffset = 0f;
			DoubleString = false;
			XmasStrimg = Localization.GetText(2760);
			if (SxmasStringObj.fTargetAlpha != 0f)
			{
				SxmasStringObj.SetAlpha(0f);
			}
		}
		location.Y -= scale * Sengine.WorldOriginandScale.Z * (float)DrawRect.Height * 0.5f;
		if (player.player.touchinput.ReleaseTapArray[0].X > 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, location, scale * Sengine.WorldOriginandScale.Z, DrawRect.Width, DrawRect.Height, player.player.touchinput.ReleaseTapArray[0]))
		{
			if (HasTheUnlocked)
			{
				SxmasStringObj.SetAlpha(AlphaTargetOnly: false, 2f, 1f, 0f);
			}
			else if (WaitingTopOpen)
			{
				bool flag = true;
				bool WasServerTime;
				DateTime dateTimeNow = Game1.timemanager.GetDateTimeNow(out WasServerTime, ForceUpdate: true);
				if (WasServerTime)
				{
					WaitingTopOpen = false;
					if (dateTimeNow.Day >= EndingDayOfTheMonth && dateTimeNow.Month == EndingMonth)
					{
						doReward(player);
					}
					else
					{
						WrongDay = true;
					}
				}
				else
				{
					WaitingForServer = true;
				}
			}
			else if (vLocation.Y == 0f && JumpOffset == 0f)
			{
				XSpeed = -500f;
				Jumping = true;
				Gravbity = 1200f;
				Bounces = 0;
			}
		}
		if (Jumping)
		{
			JumpOffset += XSpeed * DeltaTime;
			XSpeed += DeltaTime * Gravbity;
			Gravbity += 1650f * DeltaTime;
			if (JumpOffset > 0f)
			{
				Bounces++;
				JumpOffset = 0f;
				XSpeed = (0f - XSpeed) * 0.4f;
				if (Bounces > 2)
				{
					Jumping = false;
				}
			}
		}
		if (WaitingForServer)
		{
			DoubleString = true;
			XmasStrimgZero = Localization.GetText(1288);
			XmasStrimg = Localization.GetText(1513);
			bool WasServerTime2;
			DateTime dateTimeNow2 = Game1.timemanager.GetDateTimeNow(out WasServerTime2, ForceUpdate: true);
			if (WasServerTime2)
			{
				if (dateTimeNow2.Day >= EndingDayOfTheMonth && dateTimeNow2.Month == EndingMonth)
				{
					doReward(player);
				}
				else
				{
					WrongDay = true;
					WaitingForServer = false;
				}
			}
		}
		if (WrongDay)
		{
			XmasStrimgZero = "DATE MISMATCH";
			XmasStrimg = "FESTIVE ERROR!";
		}
	}

	private void doReward(Player player)
	{
		if (!HasGivenReward)
		{
			HasGivenReward = true;
			DrawRect = new Rectangle(977, 864, 47, 31);
			DrawOrigin.Y = DrawRect.Height;
			HasTheUnlocked = true;
			HSData hsdata = new HSData();
			GachaPair gachaPair = new GachaPair();
			gachaPair.CountOrIndex = (int)rewardhero;
			gachaPair.SetHeroType(player, hsdata, DropLocation.EventReward);
			gachaPair.SetGachaType(GACHATYPE.Hero);
			SeasonalReward.DoReward(gachaPair, player);
		}
	}

	public void DrawEV_ChristmasPresent(SpriteBatch pointspritebatch)
	{
		if (AssetContainer.IsChristmas || GameFlags.IsCNY || GameFlags.IsCNYTwo)
		{
			vLocation.Y = JumpOffset;
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet);
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			if (DoubleString)
			{
				TextFunctions.DrawJustifiedText(XmasStrimgZero, SxmasStringObj.scale, SxmasStringObj.vLocation + vector + new Vector2(0f, -25f * Sengine.ScreenRatioUpwardsMultiplier.Y), SxmasStringObj.GetColour(), SxmasStringObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
			}
			TextFunctions.DrawJustifiedText(XmasStrimg, SxmasStringObj.scale, SxmasStringObj.vLocation + vector, SxmasStringObj.GetColour(), SxmasStringObj.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}
}

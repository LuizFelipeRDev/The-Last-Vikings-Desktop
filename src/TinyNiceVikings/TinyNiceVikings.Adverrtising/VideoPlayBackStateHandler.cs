using System;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SpringAdvert;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.Adverrtising;

internal class VideoPlayBackStateHandler
{
	private ScreenFade screenfade;

	private float ForceEndTimer;

	public bool Active;

	private bool IsPreparingToPlay;

	private bool PreparingToExit;

	private bool HasSetStats;

	private ADVERTLOCATION location;

	public float StartDelay = 3f;

	public float StartDelayTimer = 0f;

	public VideoPlayBackStateHandler(ADVERTLOCATION _location)
	{
		location = _location;
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		Active = false;
		PreparingToExit = true;
	}

	public void ActivateVideoPlayBackStateHandler()
	{
		if (!Active)
		{
			ForceEndTimer = 0f;
			Active = true;
			screenfade.SetAlpha(0f);
			screenfade.BeginFade(FadeToBlack: true);
			IsPreparingToPlay = true;
			HasSetStats = false;
			StartDelayTimer = 0f;
		}
	}

	public bool UpdateVideoPlayBackStateHandler(float DeltaTime, Player player)
	{
		bool flag = false;
		if (Active)
		{
			player.player.touchinput.EmptyTouchInput();
			screenfade.UpdateScreenFade(DeltaTime);
			if (IsPreparingToPlay)
			{
				if (screenfade.FadeToBlackComplete)
				{
					if (!AdvertManager.ThereAreVideoAdsToShow())
					{
					}
					AdvertManager.PlayVideoAd();
					IsPreparingToPlay = false;
					PreparingToExit = true;
				}
				ForceEndTimer += DeltaTime;
				if (ForceEndTimer > 10f)
				{
					ForceEndTimer = 0f;
					Active = false;
					flag = true;
					Console.WriteLine("christineeee: is this a black screen?");
				}
			}
			else
			{
				StartDelayTimer += DeltaTime;
				AdvertResult advertResult = AdvertManager.GetAdvertResult();
				if ((advertResult == AdvertResult.CompletedSuccessfully || advertResult == AdvertResult.Error_FailedToPlay || advertResult == AdvertResult.Error_ManagerNotInitialized || advertResult == AdvertResult.Cancelled || advertResult == AdvertResult.Error_VideosDepleted || advertResult == AdvertResult.Error_NotConnectedToNet) && PreparingToExit)
				{
					PreparingToExit = false;
					screenfade.BeginFade(FadeToBlack: false);
					flag = true;
					Active = false;
					if (!HasSetStats)
					{
						HasSetStats = true;
						player.stats.VideoWasJustCompleted(location, advertResult);
					}
				}
				if (advertResult == AdvertResult.Error_FailedToPlay || advertResult == AdvertResult.Error_ManagerNotInitialized || advertResult == AdvertResult.Error_NotConnectedToNet || advertResult == AdvertResult.Error_VideosDepleted || advertResult == AdvertResult.Cancelled)
				{
					ForceEndTimer += DeltaTime;
					if (ForceEndTimer > 10f)
					{
						ForceEndTimer = 0f;
						Active = false;
						flag = true;
						if (!HasSetStats)
						{
							HasSetStats = true;
							Gpgs_Adverts.AdvertNotCompleted(AdvertWasStufkDueToProvider: true);
						}
					}
				}
			}
			if (screenfade.FadeFromBlackComplete)
			{
				Active = false;
				flag = true;
				StartDelayTimer = 0f;
			}
		}
		if (flag)
		{
		}
		return flag;
	}

	public void DrawVideoPlayBackStateHandler(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		}
	}
}

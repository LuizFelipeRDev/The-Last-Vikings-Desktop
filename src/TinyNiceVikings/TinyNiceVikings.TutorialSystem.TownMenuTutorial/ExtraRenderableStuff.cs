using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.BoatYard;

namespace TinyNiceVikings.TutorialSystem.TownMenuTutorial;

internal class ExtraRenderableStuff
{
	private Swiper swiper;

	private bool SwiperActive;

	internal static bool BlockUpdateOnSwiper = false;

	public ExtraRenderableStuff()
	{
		BlockUpdateOnSwiper = false;
		SwiperActive = false;
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.Introduction)
		{
			swiper = new Swiper();
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
		{
			swiper = new Swiper(PointingLeft: false, _WillLerpOn: true);
			swiper.vLocation.X = 1000f;
			SwiperActive = true;
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat)
		{
			swiper = new Swiper(PointingLeft: true, _WillLerpOn: true);
			swiper.vLocation.X = 700f;
			SwiperActive = true;
		}
		else if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
		{
			swiper = new Swiper(PointingLeft: false, _WillLerpOn: true);
			swiper.vLocation.X = 4200f;
			SwiperActive = true;
		}
	}

	public void UpdateExtraRenderableStuff(float DeltaTime, Player player)
	{
		if (SwiperActive && TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowHintAboveBoatShop)
		{
			if (menuStateManager.menustate == MenuState.Pier)
			{
				swiper.vLocation.X = 3700f;
			}
			else
			{
				SwiperActive = false;
			}
		}
		else if (SwiperActive && TownTutorialManager.activetowntutorial == ActiveTownTutorial.SwipeBackToPierAfterBuyingBoat)
		{
			swiper.vLocation.X = 2300f;
			if (menuStateManager.menustate == MenuState.Pier)
			{
				TownTutorialManager.DeactivateTutorial(player);
			}
			if (BoatYardManager.OverlayIsActive)
			{
				BlockUpdateOnSwiper = true;
			}
			else
			{
				BlockUpdateOnSwiper = false;
			}
		}
		if (SwiperActive)
		{
			swiper.UpdateSwiper(DeltaTime);
		}
	}

	public void NewShot(int Shot)
	{
		if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.Introduction && Shot == 2)
		{
			swiper.SetAlpha(AlphaTargetOnly: false, 0.7f, 0f, 1f);
			SwiperActive = true;
		}
	}

	public void DrawExtraRenderableStuff(SpriteBatch pointspritebatch)
	{
		if (SwiperActive && !BlockUpdateOnSwiper)
		{
			swiper.DrawSwiper(pointspritebatch);
		}
	}
}

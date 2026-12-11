using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Gashapon;

internal class GashaponFrame : GameObject
{
	private GashaponMiniFrame[] miniframes;

	private bool FirstActivated;

	private float Timer;

	private int Activated;

	private CaptureHackSilverBanner capturehacksilverbanner;

	public GashaponFrame(GachaGen gachagen)
	{
		DrawRect = new Rectangle(0, 0, 184, 91);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = new Vector2(512f, 250f);
		miniframes = new GashaponMiniFrame[3];
		Activated = 0;
		for (int i = 0; i < 3; i++)
		{
			if (i == 2 && gachagen.IsLandBattleGacha)
			{
				miniframes[i] = new GashaponMiniFrame(GashaponCategories.LandBattle_HeroeAndPets, gachagen);
			}
			else
			{
				miniframes[i] = new GashaponMiniFrame((GashaponCategories)i, gachagen);
			}
		}
		if (gachagen.CaptureHackSilver > 0)
		{
			capturehacksilverbanner = new CaptureHackSilverBanner(gachagen.CaptureHackSilver);
		}
	}

	public bool TryToActivateTypeFromTap()
	{
		bool result = false;
		if (Activated < 3)
		{
			miniframes[Activated].ActivateAppearance();
			Activated++;
			Timer = 0f;
		}
		else
		{
			result = true;
		}
		return result;
	}

	public void UpdateGashaponFrame(Vector2[] MultiTouchTapArray, float DeltaTime, Vector2 Offset)
	{
		for (int i = 0; i < 3; i++)
		{
			miniframes[i].UpdateMiniFrame(DeltaTime, vLocation + Offset);
		}
		if (capturehacksilverbanner != null)
		{
			capturehacksilverbanner.Update(DeltaTime);
		}
		if (Activated < 3)
		{
			Timer += DeltaTime;
			if ((Timer > 0.7f && !FirstActivated) || (Timer > 1.2f && !FirstActivated))
			{
				miniframes[Activated].ActivateAppearance();
				Activated++;
				Timer = 0f;
			}
		}
	}

	public void DrawGashaponFrame(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		for (int i = 0; i < 3; i++)
		{
			miniframes[i].DrawMiniFrame(pointspritebatch, vLocation + Offset);
		}
		for (int j = 0; j < 3; j++)
		{
			if (HeroActiveSpecialsData.DrawPurpleOnGoldCollection && RouteSelectionManager.currentlyselectedRoute != Route.Mercenaries)
			{
				miniframes[0].BigFrame.DrawRect = new Rectangle(112, 540, 43, 51);
			}
			if (HeroActiveSpecialsData.DrawPurpleOnResurceCollection && RouteSelectionManager.currentlyselectedRoute != Route.Mercenaries)
			{
				miniframes[1].BigFrame.DrawRect = new Rectangle(112, 540, 43, 51);
			}
			if (HeroActiveSpecialsData.GotWeaponInGacha && RouteSelectionManager.currentlyselectedRoute != Route.Mercenaries)
			{
				miniframes[2].BigFrame.DrawRect = new Rectangle(112, 540, 43, 51);
			}
			if (HeroActiveSpecialsData.GotRecruitsInGacha && RouteSelectionManager.currentlyselectedRoute != Route.Mercenaries)
			{
				miniframes[2].BigFrame.DrawRect = new Rectangle(112, 540, 43, 51);
			}
			miniframes[j].postdraw(pointspritebatch, vLocation + Offset);
		}
		if (capturehacksilverbanner != null)
		{
			capturehacksilverbanner.Draw(pointspritebatch, vLocation + Offset);
		}
	}
}

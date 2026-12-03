using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.RowBarIcons;

internal class RowBarIcon : GameObject
{
	private RowBarIconLine rowbariconline;

	private LerpHandler_Float lerper;

	private bool IsOnTop;

	private Texture2D TexturetodrawWith;

	public RowBarIcon(TargetZone targetzone, bool IsLandBattle)
	{
		if (IsLandBattle)
		{
			TexturetodrawWith = AssetContainer.UISheetThree;
		}
		else
		{
			TexturetodrawWith = AssetContainer.UISheet;
		}
		DrawRect = RowBarData.GetTargetZoneIconRect(targetzone);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		rowbariconline = new RowBarIconLine();
		lerper = new LerpHandler_Float();
		IsOnTop = false;
		if (targetzone == TargetZone.NormalRow || targetzone == TargetZone.PerfectRow || targetzone == TargetZone.EasyRow || targetzone == TargetZone.UpgradedEasyRow_NowMedium || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
		{
			IsOnTop = true;
		}
		SetDrawOriginToCentre();
		if (IsOnTop)
		{
			if (targetzone == TargetZone.UpgradedEasyRow_NowMedium || targetzone == TargetZone.UpgradedNormalRow_NowPerfect)
			{
				DrawOrigin.Y = DrawRect.Height;
				DrawOrigin.Y += 3f * Sengine.ScreenRationReductionMultiplier.Y;
			}
			else
			{
				DrawOrigin.Y = DrawRect.Height;
				DrawOrigin.Y += 5f * Sengine.ScreenRationReductionMultiplier.Y;
			}
		}
		else if (targetzone == TargetZone.Arrows && HeroActiveSpecialsData.DrawAmmoPointerWithSkill)
		{
			DrawOrigin.Y = 0f;
			DrawOrigin.Y -= 16f * Sengine.ScreenRationReductionMultiplier.Y;
		}
		else if (targetzone == TargetZone.HeroSpecial_TeleportToNextCity || targetzone == TargetZone.heroSpecial_MerchantSUpport_Barry__SWEEP || targetzone == TargetZone.Special_ThorLightning)
		{
			DrawOrigin.Y = 0f;
			DrawOrigin.Y -= 16f * Sengine.ScreenRationReductionMultiplier.Y;
		}
		else
		{
			DrawOrigin.Y = 0f;
			DrawOrigin.Y -= 18f * Sengine.ScreenRationReductionMultiplier.Y;
		}
	}

	public void PlayerJustFinishedRow_ThisWasTheWrongOne()
	{
		SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 0f);
	}

	public void SetUpWithNewBar()
	{
		SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		lerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f, ForceResetSpeed: true);
	}

	public void UpdateRowBarIcon(float DeltaTime)
	{
		UpdateColours(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawRowBarIcon(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, TexturetodrawWith, Offset);
	}
}

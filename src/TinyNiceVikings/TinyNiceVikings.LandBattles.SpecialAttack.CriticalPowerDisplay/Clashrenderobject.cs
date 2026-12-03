using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.CriticalPowerDisplay;

internal class Clashrenderobject : GameObject
{
	private GameObject IconLeft;

	private GameObject IconRight;

	private LerpHandler_Float IconLerper;

	private PopLerper plerp;

	private LerpHandler_Float ExitLerper;

	private ClashLogo clashlogo;

	private float Timer;

	private bool Exiting;

	private float TgtScale;

	public Clashrenderobject()
	{
		IconLeft = new GameObject();
		IconRight = new GameObject();
		clashlogo = new ClashLogo();
	}

	public void ActivateClashrenderobject(HeroSkillPrimaryType PlayerHeroSKill, HeroSkillPrimaryType EnemySkill)
	{
		plerp = new PopLerper();
		Exiting = false;
		Timer = 0f;
		ExitLerper = new LerpHandler_Float();
		IconLerper = new LerpHandler_Float();
		IconLerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f);
		bActive = true;
		HeroSpecialsLandBattle.GetHeroSkillPrimaryTypeToString(PlayerHeroSKill, ref IconLeft.DrawRect);
		HeroSpecialsLandBattle.GetHeroSkillPrimaryTypeToString(EnemySkill, ref IconRight.DrawRect);
		float num = 200f;
		IconRight.vLocation = new Vector2(num, 0f);
		IconLeft.vLocation = new Vector2(0f - num, 0f);
		if (PlayerHeroSKill == EnemySkill)
		{
			IconLeft.scale = 6f;
			IconRight.scale = 6f;
			IconLeft.SetAlpha(0.8f);
			IconRight.SetAlpha(0.8f);
			vLocation = new Vector2(512f, 300f);
			TgtScale = 6f;
		}
		else
		{
			num = 70f;
			IconLeft.scale = 3f;
			IconRight.scale = 3f;
			IconLeft.SetAlpha(0.5f);
			IconRight.SetAlpha(0.5f);
			vLocation = new Vector2(512f, 100f);
			TgtScale = 3f;
		}
		IconLeft.SetDrawOriginToCentre();
		IconRight.SetDrawOriginToCentre();
		clashlogo.ActivateClashLogo(PlayerHeroSKill == EnemySkill);
	}

	public void UpdateClashrenderobject(float DeltaTime)
	{
		if (bActive)
		{
			Timer += DeltaTime;
			if (Timer > 1.3f && !Exiting)
			{
				Exiting = true;
				ExitLerper.SetLerp(SetStartingSize: true, 0f, 1f, 3f);
			}
			plerp.OnUpdate(DeltaTime);
			ExitLerper.UpdateLerpHandler(DeltaTime);
			IconLerper.UpdateLerpHandler(DeltaTime);
			clashlogo.UpateClashLogo(DeltaTime);
			IconLeft.scale = TgtScale * plerp.CurrentValue;
			IconRight.scale = TgtScale * plerp.CurrentValue;
			if (ExitLerper.Value > 0.9999f)
			{
				bActive = false;
			}
		}
	}

	public void DrawClashrenderobject(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			Vector2 vector = new Vector2(0f, ExitLerper.Value * -400f);
			clashlogo.DrawClashLogo(pointspritebatch, vLocation + vector);
			IconLeft.Draw(pointspritebatch, AssetContainer.UISheetThree, vLocation + vector);
			IconRight.Draw(pointspritebatch, AssetContainer.UISheetThree, vLocation + vector);
		}
	}
}

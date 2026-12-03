using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LandBattleTutorials;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class LBhealthbar
{
	private UI_Bar ExtraTroopshealthbar;

	private UI_Bar healthbar;

	public bool LerpingOff;

	private LerpHandler_Float lerper;

	private float OffsetMult;

	private static float CenterPoint = 100f;

	private float CurrentPercentage;

	public float TargetPercentage;

	private float LerpSpeed;

	public bool Complete;

	public float HasBeenAtTargetValueForThisLong;

	private LerpHandler_Float playerlerper;

	private GameObject Frame;

	private bool PlayerIsDead;

	public LBhealthbar(bool IsForEnemy)
	{
		PlayerIsDead = false;
		Frame = new GameObject();
		Frame.DrawRect = new Rectangle(262, 373, 36, 15);
		Frame.SetDrawOriginToCentre();
		Frame.scale = 3f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f);
		if (!IsForEnemy)
		{
			playerlerper = new LerpHandler_Float();
			playerlerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
		}
		float num = CenterPoint;
		OffsetMult = -1f;
		if (IsForEnemy)
		{
			OffsetMult = 1f;
			num = 1024f - num;
			lerper.SetLerp(SetStartingSize: true, 200f, 0f, 3f);
		}
		healthbar = new UI_Bar(3f, new Vector2(30f, 10f), Game1.WHitePixelRect, new Vector2(num, 35f), IsVertical: false, IsForEnemy);
		Frame.vLocation = new Vector2(num, 35f);
		healthbar.SetFullness(1f);
		ColourData.SetGreenBar(healthbar);
		CurrentPercentage = 1f;
		LerpingOff = false;
		TargetPercentage = 1f;
	}

	public void SetPlayerDead()
	{
		PlayerIsDead = true;
		healthbar.SetFullness(0f);
	}

	public void SetTargetValue(float Target, float LerpTime)
	{
		TargetPercentage = Target;
		LerpSpeed = (TargetPercentage - CurrentPercentage) / LerpTime;
		if (CurrentPercentage != TargetPercentage)
		{
			Complete = false;
			HasBeenAtTargetValueForThisLong = 0f;
		}
	}

	public void SetValue_ForRevisedBattl(float Value)
	{
		CurrentPercentage = Value;
		if (!PlayerIsDead)
		{
			healthbar.SetFullness(CurrentPercentage);
		}
	}

	public void LerpOff(bool IsForEnemy)
	{
		if (IsForEnemy)
		{
			OffsetMult = 1f;
		}
		lerper.SetLerp(SetStartingSize: false, 0f, 512f, 3f);
		LerpingOff = true;
	}

	public void UpdateLBhealthbar(float DeltaTime, bool AllowBarFullnessUpdate, bool BlockUpdateAutoLerp)
	{
		if (!BlockUpdateAutoLerp && AllowBarFullnessUpdate && !landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle)
		{
			if (CurrentPercentage != TargetPercentage)
			{
				bool flag = CurrentPercentage > TargetPercentage;
				CurrentPercentage += LerpSpeed * DeltaTime;
				if (flag != CurrentPercentage > TargetPercentage || CurrentPercentage == TargetPercentage)
				{
					CurrentPercentage = TargetPercentage;
					Complete = true;
				}
				if (!PlayerIsDead)
				{
					healthbar.SetFullness(CurrentPercentage);
				}
			}
			else
			{
				HasBeenAtTargetValueForThisLong += DeltaTime;
			}
		}
		if (playerlerper != null)
		{
			playerlerper.UpdateLerpHandler(DeltaTime);
		}
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void UIBarLerpedOnSetPlayerBarPos(bool BarLerpedOn)
	{
		if (BarLerpedOn)
		{
			playerlerper.SetLerp(SetStartingSize: false, 0f, 170f, 3f);
		}
		else
		{
			playerlerper.SetLerp(SetStartingSize: false, 200f, 0f, 3f);
		}
	}

	public void DrawHealthBar(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		float y = 0f;
		if (playerlerper != null)
		{
			y = playerlerper.Value;
		}
		Frame.Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(lerper.Value * OffsetMult, y) + ExtraOffset);
		healthbar.DrawUI_Bar(pointspritebatch, new Vector2(lerper.Value * OffsetMult, y) + ExtraOffset, AssetContainer.SpriteSheet);
	}
}

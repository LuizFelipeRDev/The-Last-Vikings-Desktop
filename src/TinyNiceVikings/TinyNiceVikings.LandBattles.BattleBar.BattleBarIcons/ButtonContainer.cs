using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LandBattles.LevlledButtons;

namespace TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

internal class ButtonContainer
{
	internal static bool UseVerticalAllignment = false;

	private LandBattleLevelButton button;

	private LerpHandler_Float lerper;

	private float TimerBeforeLerp;

	public Vector2 vLocation;

	public LevellButtonType levelbuttontype;

	public int SubLevelsForNextLevlUp;

	private int CurrentSubLevel;

	public int TimesButtonLevelled;

	public float CurrentPercentageBoost;

	private float SetNewTimer;

	private GameObject TextObj;

	private string TextOfValue;

	private int SpecialVal;

	private int CounterForSpeedUp;

	private bool DrawThis;

	public ButtonContainer(LevellButtonType _levelbuttontype, Player player)
	{
		CurrentPercentageBoost = 100f;
		levelbuttontype = _levelbuttontype;
		SubLevelsForNextLevlUp = 1;
		button = new LandBattleLevelButton(levelbuttontype, player, SubLevelsForNextLevlUp);
		CurrentSubLevel = 0;
		TimesButtonLevelled = 0;
		lerper = new LerpHandler_Float();
		TextObj = new GameObject();
		TextObj.SetAllColours(ColourData.GoldTextColour);
		TextObj.vLocation = new Vector2(0f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextOfValue = "100%";
		if (_levelbuttontype == LevellButtonType.Game_Special || _levelbuttontype == LevellButtonType.Game_ReplenishATroop)
		{
			TextOfValue = "+0";
		}
	}

	public void Reset()
	{
		SpecialVal = 0;
	}

	public void HitThisZone()
	{
		CurrentSubLevel++;
		if (CurrentSubLevel > SubLevelsForNextLevlUp)
		{
			CurrentSubLevel = SubLevelsForNextLevlUp;
		}
		if (SetNewTimer <= 0f)
		{
			button.FillInThisManyNuggets(CurrentSubLevel);
		}
		if (CurrentSubLevel >= SubLevelsForNextLevlUp)
		{
			SetNewTimer = 0.3f;
			SubLevelsForNextLevlUp++;
			if (levelbuttontype == LevellButtonType.Game_ExtraBarSpeed)
			{
				CounterForSpeedUp++;
				SubLevelsForNextLevlUp = CounterForSpeedUp / 2;
			}
			if (SubLevelsForNextLevlUp > 20)
			{
				SubLevelsForNextLevlUp = 20;
			}
			TimesButtonLevelled++;
			SpecialVal++;
			CurrentSubLevel = 0;
			CurrentPercentageBoost = SiegeTowerCosts.GetGameButtonValueToPercentage(TimesButtonLevelled, levelbuttontype, ref TextOfValue, SpecialVal);
			CurrentBattleIconStatus.SetValue(levelbuttontype, CurrentPercentageBoost);
			button.DoFlash();
		}
		TextObj.SetColours(TargetColoursOnly: false, 0.4f, 1f, 1f, 1f, TextObj.fTargetRed, TextObj.fTargetGreen, TextObj.fTargetBlue);
	}

	public void SetUpLerp(int Index, bool LerpOff = false)
	{
		DrawThis = true;
		switch (levelbuttontype)
		{
		case LevellButtonType.Game_ExtraAttack:
			if (!TargetZoneManager.LandBattle_ExtraAttack_Enabled)
			{
				DrawThis = false;
			}
			break;
		case LevellButtonType.Game_ExtraCritical:
			if (!TargetZoneManager.LandBattle_ExtraCritical_Enabled)
			{
				DrawThis = false;
			}
			break;
		case LevellButtonType.Game_ExtraEvade:
			if (!TargetZoneManager.LandBattle_ExtraEvade_Enabled)
			{
				DrawThis = false;
			}
			break;
		case LevellButtonType.Game_ExtraBarSpeed:
			if (!TargetZoneManager.LandBattle_ExtraBarSpeed_Enabled)
			{
				DrawThis = false;
			}
			break;
		case LevellButtonType.Game_ReplenishATroop:
			if (!TargetZoneManager.LandBattle_ReplenishATroop_Enabled)
			{
				DrawThis = false;
			}
			break;
		}
		if (!UseVerticalAllignment)
		{
			TimerBeforeLerp = (float)Index * 0.1f;
			if (LerpOff)
			{
				lerper.SetLerp(SetStartingSize: true, 0f, -512f, 3f);
				return;
			}
			lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
			vLocation.Y = 60f;
			vLocation.X = 80 + Index * 150;
			return;
		}
		int num = 0;
		if (Index >= 5)
		{
			num = 1;
			Index %= 5;
		}
		TimerBeforeLerp = (float)Index * 0.1f;
		vLocation.Y = Index * 80 + 300;
		vLocation.X = 80 + num * 150;
	}

	public void UpdateButtonContainer(float DeltaTime)
	{
		TextObj.UpdateColours(DeltaTime);
		if (SetNewTimer > 0f)
		{
			SetNewTimer -= DeltaTime;
			if (SetNewTimer <= 0f)
			{
				button.setnewnuggetcount(SubLevelsForNextLevlUp);
			}
		}
		button.UpdateLandBattleLevelButtonDuringGame(DeltaTime);
		if (TimerBeforeLerp > 0f)
		{
			TimerBeforeLerp -= DeltaTime;
		}
		else
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
	}

	public void DrawButtonContainer(SpriteBatch pointspritebatch)
	{
		if (DrawThis)
		{
			button.DrawLandBattleLevelButton(pointspritebatch, new Vector2(0f, lerper.Value) + vLocation);
			TextFunctions.DrawJustifiedText(TextOfValue, AssetContainer.TextScaleFour, new Vector2(0f, lerper.Value) + vLocation + TextObj.vLocation, TextObj.GetColour(), TextObj.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
	}
}

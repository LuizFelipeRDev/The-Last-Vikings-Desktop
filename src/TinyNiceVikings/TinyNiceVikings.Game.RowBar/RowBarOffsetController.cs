using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.Colossus;

namespace TinyNiceVikings.Game.RowBar;

internal class RowBarOffsetController
{
	private LerpHandler_Float Barlerper;

	private LerpHandler_Float AttackButtonlerper;

	public Vector2 OffsetForBar;

	public Vector2 OffsetForATtackButton;

	private static float RowBarTGT = 356f;

	private static float AttackTGT = -256f;

	private float DelayToStartLerp;

	private float LerpMult;

	private bool IsLandBattle;

	public RowBarOffsetController(bool IsForLandBattle)
	{
		IsLandBattle = IsForLandBattle;
		if (IsForLandBattle)
		{
			LerpMult = -1f;
		}
		else
		{
			LerpMult = 1f;
		}
		Barlerper = new LerpHandler_Float();
		Barlerper.SetLerp(SetStartingSize: false, RowBarTGT, RowBarTGT, 3f);
		OffsetForBar.Y = Barlerper.Value * LerpMult;
		AttackButtonlerper = new LerpHandler_Float();
		AttackButtonlerper.SetLerp(SetStartingSize: true, -256f, 0f, 3f);
		OffsetForATtackButton.X = AttackButtonlerper.Value;
		LerpOnRowBar();
		DelayToStartLerp = 1f;
	}

	public void LerpOnRowBar()
	{
		Barlerper.SetLerp(SetStartingSize: true, RowBarTGT, 0f, 3f);
	}

	public void LerpOnAttackBar()
	{
		AttackButtonlerper.SetLerp(SetStartingSize: false, AttackTGT, 0f, 3f);
	}

	public void LerpOffRowBar()
	{
		Barlerper.SetLerp(SetStartingSize: false, 0f, RowBarTGT, 3f);
	}

	public void LerpOffAttackBar()
	{
		AttackButtonlerper.SetLerp(SetStartingSize: false, 0f, AttackTGT, 3f);
	}

	public void UpdateRowBarOffsetController(float DeltaTime)
	{
		if (DelayToStartLerp > 0f)
		{
			DelayToStartLerp -= DeltaTime;
		}
		else
		{
			Barlerper.UpdateLerpHandler(DeltaTime);
			AttackButtonlerper.UpdateLerpHandler(DeltaTime);
		}
		if (ColosusManager.ColosusHidingUI && !IsLandBattle)
		{
			if (AttackButtonlerper.TargetValue == 0f)
			{
				LerpOffRowBar();
				LerpOffAttackBar();
			}
		}
		else if (ColosusManager.ColosusUNHIDEUI_NOW && !IsLandBattle)
		{
			ColosusManager.ColosusUNHIDEUI_NOW = false;
			LerpOnRowBar();
			LerpOnAttackBar();
		}
		OffsetForBar.Y = Barlerper.Value * LerpMult;
		OffsetForATtackButton.X = AttackButtonlerper.Value;
	}
}

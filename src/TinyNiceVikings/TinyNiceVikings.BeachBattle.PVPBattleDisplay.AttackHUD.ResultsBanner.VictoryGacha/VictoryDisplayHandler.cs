using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Input;
using TinyNiceVikings.Gashapon.GashaponCalculator;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.VictoryGacha;

internal class VictoryDisplayHandler
{
	public FrameDisplay framedisplay;

	public VictoryResultsForSmash victoryresults;

	private float HackTimer;

	private bool Exiting;

	private bool ShowingResults;

	public VictoryDisplayHandler(GachaGen gachagen, bool IsForLandBattle)
	{
		framedisplay = new FrameDisplay(gachagen, IsForLandBattle);
		ShowingResults = false;
		HackTimer = 0f;
	}

	public bool UpdateVictoryDisplayHandler(float DeltaTime, TouchInput touchinput, out bool StartDetonatingLootNow, out bool BeginExit, GachaGen gachagen, bool IsForLandBattle)
	{
		StartDetonatingLootNow = false;
		BeginExit = false;
		bool flag = framedisplay.UpdateFrameDisplay(DeltaTime, touchinput, IsForLandBattle);
		if (flag && !ShowingResults)
		{
			ShowingResults = true;
			victoryresults = new VictoryResultsForSmash(gachagen);
		}
		if (ShowingResults)
		{
			victoryresults.UpdateVictoryResultsForSmash(DeltaTime, out StartDetonatingLootNow, IsForLandBattle);
			HackTimer += DeltaTime;
			if (HackTimer > 2f && touchinput.ReleaseTapArray[0].X > 0f && !Exiting)
			{
				Exiting = true;
				BeginExit = true;
			}
		}
		return flag;
	}

	public void DrawVictoryDisplayHandler(SpriteBatch pointspritebatch, bool IsForLandBattle, Vector2 ExtraOffset)
	{
		if (!IsForLandBattle)
		{
			framedisplay.DrawFrameDisplay(pointspritebatch, ExtraOffset);
		}
		if (ShowingResults)
		{
			victoryresults.DrawVictoryResultsForSmash(pointspritebatch, IsForLandBattle, ExtraOffset);
		}
	}
}

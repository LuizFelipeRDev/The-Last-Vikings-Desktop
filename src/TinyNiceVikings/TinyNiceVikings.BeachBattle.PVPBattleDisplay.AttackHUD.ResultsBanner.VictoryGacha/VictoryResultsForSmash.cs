using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Gashapon.GashaponCalculator;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.VictoryGacha;

internal class VictoryResultsForSmash
{
	private DarkeBar darkbar;

	private int Phase;

	private VictoryResultsText victoryresultstext;

	private bool StartedDetonatingLoot;

	public VictoryResultsForSmash(GachaGen gachagen)
	{
		StartedDetonatingLoot = false;
		darkbar = new DarkeBar();
		darkbar.vLocation.Y = 0f;
		victoryresultstext = new VictoryResultsText(gachagen);
	}

	public void UpdateVictoryResultsForSmash(float DeltaTime, out bool StartDetonatingLootNow, bool IsForLandBattle)
	{
		StartDetonatingLootNow = false;
		if (IsForLandBattle && !StartedDetonatingLoot)
		{
			StartedDetonatingLoot = true;
			StartDetonatingLootNow = true;
		}
		if (!StartedDetonatingLoot && victoryresultstext.paragraph.ParagraphIsComplete)
		{
			StartedDetonatingLoot = true;
			StartDetonatingLootNow = true;
		}
		victoryresultstext.UpdateVictoryResultsText(DeltaTime);
		darkbar.UpdateDarkeBar(DeltaTime, ref Phase);
	}

	public void DrawVictoryResultsForSmash(SpriteBatch pointspritebatch, bool IsForLandBattle, Vector2 ExtraOffset)
	{
		if (!IsForLandBattle)
		{
			darkbar.DrawDarkeBar(pointspritebatch, ExtraOffset);
			victoryresultstext.DrawVictoryResultsText(pointspritebatch);
		}
	}
}

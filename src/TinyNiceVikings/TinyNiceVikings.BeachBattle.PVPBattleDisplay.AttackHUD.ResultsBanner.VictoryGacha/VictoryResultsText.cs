using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Text;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.PVPRaid.Oponent;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.ResultsBanner.VictoryGacha;

internal class VictoryResultsText
{
	public ParagraphTeletext paragraph;

	private LerpHandler_Float lerper;

	private float Timer;

	public VictoryResultsText(GachaGen gachagen)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -256f, 0f, 3f);
		Timer = 0.5f;
		paragraph = new ParagraphTeletext(DrawWithaFrame: false);
		paragraph.SetUpParagraph(new Vector2(512f, 50f), 0f, AssetContainer.PixelFont, 4f, LootTypes.GetPVPDropToPVPResultsString(gachagen.pvpdrop, gachagen.PVPDropCount, OponentManager.currentoponent.DisplayName), "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX", drawWithFrame: false);
	}

	public void UpdateVictoryResultsText(float DeltaTime)
	{
		if (Timer < 0.9f)
		{
			Timer += DeltaTime;
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		paragraph.UpdateParagraphTeleText(DeltaTime);
	}

	public void DrawVictoryResultsText(SpriteBatch pointspritebatch)
	{
		paragraph.DrawParagraphTeletext(AssetContainer.PixelFont, pointspritebatch, new Vector2(0f, lerper.Value), CenterJustify: true);
	}
}

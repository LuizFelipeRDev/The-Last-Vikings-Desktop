using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

namespace TinyNiceVikings.TownMenu.Recruitment.Recruitment.RecruitDetailView;

internal class RecDetailViewManager
{
	private HeroStatBarsMain uibars;

	private LerpHandler_Float lerper;

	private RecruitFrame recruitframe;

	public RecDetailViewManager(Player player)
	{
		uibars = new HeroStatBarsMain();
		uibars.SetValuesForRecruits(player);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f);
		recruitframe = new RecruitFrame();
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -400f, 3f);
	}

	public void UpdateRecDetailViewManager(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawRecDetailViewManager(SpriteBatch pointspritebatch, Vector2 MasterOffset)
	{
		float num = 200f;
		num = 90f;
		recruitframe.DrawRecruitFrame(pointspritebatch, MasterOffset + new Vector2(lerper.Value, num));
		uibars.DrawHeroStatBarsMain(pointspritebatch, MasterOffset + new Vector2(125f + lerper.Value, num));
	}
}

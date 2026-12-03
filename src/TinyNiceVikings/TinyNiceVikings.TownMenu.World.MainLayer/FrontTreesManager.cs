using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class FrontTreesManager
{
	private FrontTreesLeft fronttreesleft;

	private FrontTreesRight fronttreesright;

	private GlowingBranches glowingbranches;

	private BoatyardHouse boatyardhouse;

	private Crates crate;

	private RecruitmentAndWeaponHut recruitmentandweaponhut;

	public GhostBank ghostbank;

	public FrontTreesManager()
	{
		fronttreesleft = new FrontTreesLeft();
		fronttreesright = new FrontTreesRight();
		glowingbranches = new GlowingBranches();
		boatyardhouse = new BoatyardHouse();
		ghostbank = new GhostBank();
		crate = new Crates();
		recruitmentandweaponhut = new RecruitmentAndWeaponHut();
	}

	public void UpdateFrontTreesManager(float DeltaTime)
	{
		FireglowAnimation.FireglowAnimator(DeltaTime);
		fronttreesleft.UpdateFrontTreesLeft(DeltaTime);
		fronttreesright.UpdateFrontTreesRight(DeltaTime);
		glowingbranches.UpdateGlowingBranches(DeltaTime);
		boatyardhouse.UpdateBoatyardHouse(DeltaTime);
		crate.UpdateCrates(DeltaTime);
		recruitmentandweaponhut.UpdateRecruitmentAndWeaponHut(DeltaTime);
		ghostbank.UpdateGhostBank(DeltaTime);
	}

	public void DrawFrontTreesManager(SpriteBatch pointspritebatch)
	{
		glowingbranches.DrawGlowingBranches(pointspritebatch);
		fronttreesleft.DrawFrontTreesLeft(pointspritebatch);
		fronttreesright.DrawFrontTreesRight(pointspritebatch);
		boatyardhouse.DrawBoatyardHouse(pointspritebatch);
		crate.DrawCrates(pointspritebatch);
		recruitmentandweaponhut.DrawRecruitmentAndWeaponHut(pointspritebatch);
		ghostbank.DrawGhostBank(pointspritebatch);
	}
}

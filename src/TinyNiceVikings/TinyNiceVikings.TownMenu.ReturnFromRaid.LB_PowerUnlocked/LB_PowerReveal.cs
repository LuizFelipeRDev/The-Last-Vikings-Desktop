using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.LB_PowerUnlocked;

internal class LB_PowerReveal
{
	private PowerUnlockFrame frame;

	public bool WillShow;

	private HeroSkillPrimaryType skill;

	public LB_PowerReveal(Player player)
	{
		WillShow = false;
		if (Game1.IsPlayingLandBattle && !GaneOverHandler.PlayerLostSinglePlayerGame)
		{
			int landBattlesWon = player.stats.LandBattlesWon;
			if (landBattlesWon > 0 && !player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_Revealed_Citical))
			{
				WillShow = true;
				skill = HeroSkillPrimaryType.Critical;
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.LandBattleSkill_Revealed_Citical);
			}
			else if (landBattlesWon > 1 && !player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_RevealedShield))
			{
				skill = HeroSkillPrimaryType.Evade;
				WillShow = true;
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.LandBattleSkill_RevealedShield);
			}
			else if (landBattlesWon > 1 && !player.stats.IsNewTutorialShown(NEWTUTORIALS.LandBattleSkill_RevealedSpeedUp))
			{
				skill = HeroSkillPrimaryType.SpeedUpBar;
				WillShow = true;
				player.stats.SetNewTutorialsShown(NEWTUTORIALS.LandBattleSkill_RevealedSpeedUp);
			}
			if (landBattlesWon <= 3)
			{
			}
		}
		if (WillShow)
		{
			TargetZoneManager.SetAfterLoadingPlayer(player);
			frame = new PowerUnlockFrame(player, skill);
		}
	}

	public bool UpdateLB_PowerReveal(float DeltaTIme, Player player)
	{
		return frame.UpdateHeroViewFrameManager(DeltaTIme, player);
	}

	public void DrawLB_PowerReveal(SpriteBatch pointspritebatch)
	{
		frame.DrawHeroViewFrameManager(pointspritebatch);
	}
}

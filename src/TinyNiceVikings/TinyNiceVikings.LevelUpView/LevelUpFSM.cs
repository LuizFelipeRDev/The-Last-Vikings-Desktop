using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LevelUpView.Effects;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.LevelUpView;

internal class LevelUpFSM
{
	public LevelUpState levelupscreenstatus;

	private Env_CharacterManager envcharactermanager;

	public Env_PillarManager env_pillarmanager;

	public LUEffectsManager effectsmanager;

	public LevelUpFSM(Player player)
	{
		levelupscreenstatus = LevelUpState.ScreenSetUp;
		envcharactermanager = new Env_CharacterManager(player);
		env_pillarmanager = new Env_PillarManager();
		effectsmanager = new LUEffectsManager();
	}

	public void UpdateLevelUpFSM(float DeltaTime)
	{
		envcharactermanager.UpdateEnv_CharacterManager(DeltaTime);
		env_pillarmanager.UpdateEnv_PillarManager(DeltaTime, envcharactermanager.character.vLocation.X == envcharactermanager.character.TargetLocation.X, effectsmanager.LightningIsComplete);
		envcharactermanager.character.vLocation.Y = env_pillarmanager.pillarthing.vLocation.Y;
		effectsmanager.UpdateLUEffectsManager(env_pillarmanager.pillarthing.BeamOfLightTwo.fAlpha == 1f, DeltaTime, env_pillarmanager.pillarthing.vLocation);
		if (levelupscreenstatus == LevelUpState.ScreenSetUp || levelupscreenstatus == LevelUpState.WaitingToRise)
		{
			return;
		}
		if (levelupscreenstatus == LevelUpState.PillarIsRisingSetUp || levelupscreenstatus == LevelUpState.PillarIsRising)
		{
			if (levelupscreenstatus == LevelUpState.PillarIsRisingSetUp)
			{
				levelupscreenstatus = LevelUpState.ScreenSetUp;
			}
		}
		else if (levelupscreenstatus == LevelUpState.LightningAndStuffSetUp || levelupscreenstatus == LevelUpState.LightningAndStuff)
		{
			if (levelupscreenstatus == LevelUpState.LightningAndStuffSetUp)
			{
				levelupscreenstatus = LevelUpState.LightningAndStuff;
			}
		}
		else if (levelupscreenstatus == LevelUpState.BoxesExplodeSetUp || levelupscreenstatus == LevelUpState.BoxesExplode)
		{
			if (levelupscreenstatus == LevelUpState.BoxesExplodeSetUp)
			{
				levelupscreenstatus = LevelUpState.BoxesExplode;
			}
		}
		else if ((levelupscreenstatus == LevelUpState.WaitingToExitSetUp || levelupscreenstatus == LevelUpState.WaitingToExitSetUp) && levelupscreenstatus == LevelUpState.WaitingToExitSetUp)
		{
			levelupscreenstatus = LevelUpState.WaitingToExitSetUp;
		}
	}

	public void DrawLevelUpFSM(SpriteBatch pointspritebatch)
	{
		MenuManager.lootvaultmanager.DrawLootVaultManager(pointspritebatch);
		effectsmanager.DrawLUEffectsManager(pointspritebatch);
		envcharactermanager.DrawEnv_CharacterManager(pointspritebatch, effectsmanager.LightningWhiteFlashIsOn);
		env_pillarmanager.DrawPillarManager(pointspritebatch, effectsmanager.LightningWhiteFlashIsOn);
	}
}

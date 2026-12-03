using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.PremiumCurrency;

namespace TinyNiceVikings.EvolutionState;

internal class EvolutionStateManager
{
	private SpaceBG spaceBG;

	private BeamsOfDreams beamsofdreams;

	private HeroEvolveGFX herogfx;

	public EvolutionStateManager()
	{
		PremiumCurrencyManager.InstantDisable();
		spaceBG = new SpaceBG();
		beamsofdreams = new BeamsOfDreams();
		herogfx = new HeroEvolveGFX();
		LevelUpViewManager.CheckEvolution_HackOnReturnToPreviousView = true;
	}

	public void UpdateEvolutionStateManager(float DeltaTime, Player player)
	{
		beamsofdreams.UpdateBeamsOfDreams(DeltaTime);
		herogfx.UpdateHeroEvolveGFX(DeltaTime, player);
	}

	public void DrawEvolutionStateManager(SpriteBatch pointspritebatch)
	{
		spaceBG.DrawSpace(pointspritebatch);
		beamsofdreams.DrawBeamsOfDreams(pointspritebatch);
		herogfx.DrawHeroEvolveGFX(pointspritebatch);
	}
}

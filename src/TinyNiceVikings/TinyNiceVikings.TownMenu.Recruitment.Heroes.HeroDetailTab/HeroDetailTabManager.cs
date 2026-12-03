using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailTab;

internal class HeroDetailTabManager
{
	private heroInfoTab heroinfotab;

	public HeroDetailTabManager(HEROTYPE herotype, Player player)
	{
		int asscensionLevel = player.herostatusinfo.herostatuses[(int)herotype].GetAsscensionLevel();
		heroinfotab = new heroInfoTab(herotype, asscensionLevel, player, player.herostatusinfo.herostatuses[(int)herotype].GetEvolutionLevel());
	}

	public bool UpdateHeroDetailTabManager(Player player, float DeltaTime)
	{
		bool StartedExit = false;
		bool result = heroinfotab.UpdateheroInfoTab(DeltaTime, player, out StartedExit);
		player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		return result;
	}

	public void DrawHeroDetailTabManager(SpriteBatch pointspritebatch)
	{
		heroinfotab.DrawheroInfoTab(pointspritebatch, Vector2.Zero);
	}
}

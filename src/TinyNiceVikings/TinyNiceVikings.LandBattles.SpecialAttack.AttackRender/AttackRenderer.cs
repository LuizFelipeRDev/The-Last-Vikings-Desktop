using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.AttackStats;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class AttackRenderer
{
	private AttackContainer attackContainer;

	private AttackStatsDisplayManager statsdisplay;

	public AttackRenderer()
	{
		attackContainer = new AttackContainer();
		statsdisplay = new AttackStatsDisplayManager();
	}

	public bool StartAttack(HEROSKILL skilltoattackwith, int HeroLevel)
	{
		statsdisplay.AddNewAttack(skilltoattackwith, HeroLevel);
		return attackContainer.StartAttack(skilltoattackwith, HeroLevel);
	}

	public bool UpdateAttackRenderer(float DeltaTime)
	{
		statsdisplay.UpdateAttackStatsDisplayManager(DeltaTime);
		return attackContainer.UpdateAttackContainer(DeltaTime);
	}

	public void DrawAttackRendrererBehindCharacters(SpriteBatch pointspritebatch)
	{
		attackContainer.DrawAttackContainter_BetweenEnemiesAndEnvironment(pointspritebatch);
	}

	public void DrawAttackRendrere(SpriteBatch pointspritebatch)
	{
		attackContainer.DrawAttackContainer(pointspritebatch);
		statsdisplay.DrawStatsDisplayManager(pointspritebatch);
	}
}

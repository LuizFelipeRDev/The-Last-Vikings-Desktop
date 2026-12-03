using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;

internal class HeroIconStarContainer
{
	internal static int MaxStars = 5;

	private HeroIconStar[] herostars;

	public HeroIconStarContainer(Player player, HEROTYPE herotype, bool HeroHasBeenUnlocked)
	{
		herostars = new HeroIconStar[MaxStars];
		int asscensionLevel = player.herostatusinfo.herostatuses[(int)herotype].GetAsscensionLevel();
		for (int i = 0; i < herostars.Length; i++)
		{
			herostars[i] = new HeroIconStar(HasBeenEarned: true, i, i < asscensionLevel);
		}
	}

	public HeroIconStarContainer(int Rank)
	{
		herostars = new HeroIconStar[MaxStars];
		for (int i = 0; i < herostars.Length; i++)
		{
			herostars[i] = new HeroIconStar(HasBeenEarned: true, i, i < Rank);
		}
	}

	public void UpdateHeroStars()
	{
	}

	public void DrawHeroStars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < herostars.Length; i++)
		{
			herostars[i].DrawHeroStar(pointspritebatch, Offset);
		}
	}
}

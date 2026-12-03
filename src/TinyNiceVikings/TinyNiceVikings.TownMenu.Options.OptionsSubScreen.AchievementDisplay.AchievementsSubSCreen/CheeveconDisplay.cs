using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.AchievementDisplay.AchievementsSubSCreen;

internal class CheeveconDisplay
{
	private AchievementIcon icon;

	private Vector2 Position;

	public CheeveconDisplay(int CheveIndex, Player player)
	{
		icon = new AchievementIcon(0, 0, player.achievements.achievemnts_Statuses[CheveIndex], CheveIndex);
		Position = new Vector2(200f, 200f);
	}

	public void DisableClaim()
	{
		icon.DectivateFlshingExclaim();
	}

	public void UpdateCheeveconDisplay()
	{
	}

	public void DrawCheeveconDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		icon.DrawAchievementIcon(pointspritebatch, Offset + Position);
	}
}

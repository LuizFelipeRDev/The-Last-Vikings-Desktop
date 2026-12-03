using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.HeroView;

internal class HeroAssignButton : GameObject
{
	private UITextButton button;

	public HeroAssignButton()
	{
		DrawRect = new Rectangle(481, 357, 59, 59);
		button = new UITextButton(Localization.GetText(879));
	}

	public bool UpdateHeroAssignButton(Player player, Vector2 Offset)
	{
		bool flag = false;
		return button.IsClicked(player.player.touchinput, Offset + vLocation);
	}

	public void DrawHeroAssignButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		button.DrawButton(pointspritebatch, Offset + vLocation);
	}
}

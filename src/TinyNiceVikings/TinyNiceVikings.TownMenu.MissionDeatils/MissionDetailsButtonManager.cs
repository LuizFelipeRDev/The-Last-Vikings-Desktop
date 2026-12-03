using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MissionDeatils;

internal class MissionDetailsButtonManager
{
	private UITextButton GoButton;

	public MissionDetailsButtonManager(float FillFrameHeight)
	{
		GoButton = new UITextButton("OK");
		GoButton.vLocation.Y = FillFrameHeight - 88f;
	}

	public bool UpdateMissionDetailsButtonManager(Player player, Vector2 Offset)
	{
		return GoButton.IsClicked(player.player.touchinput, Offset);
	}

	public void DrawMissionDetailsButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		GoButton.DrawButton(pointspritebatch, Offset);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.Events.HUD.PowerBar;

internal class PowerBarManager
{
	private PowerBarBG powerbarBG;

	private PowerBarText PowerText;

	public PowerBarManager()
	{
		powerbarBG = new PowerBarBG();
	}

	public void ActivateNewLevelMessage(int Level)
	{
		powerbarBG.StartOpening(Level);
	}

	public void UpdatePowerBarManager(float DeltaTime)
	{
		powerbarBG.UpdatePowerBarBG(DeltaTime);
	}

	public void DrawPowerBarManager(SpriteBatch pointspritebatch)
	{
		powerbarBG.DrawPowerBarBG(pointspritebatch, new Vector2(0f, 200f));
	}
}

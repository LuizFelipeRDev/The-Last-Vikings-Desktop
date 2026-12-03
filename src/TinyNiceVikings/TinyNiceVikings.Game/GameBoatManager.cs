using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.Events;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game;

internal class GameBoatManager
{
	private Boat boat;

	public GameBoatMovementController gameboatController;

	public GameBoatMovementController BoatMovementController => gameboatController;

	public GameBoatManager(Player player)
	{
		boat = new Boat(player.GetMostRecentlySelectedBoatData());
		gameboatController = new GameBoatMovementController(boat);
		gameboatController.SetPosition(0f, 0f);
		GameEventManager.Subscribe(3000u, OnSwipeComplete);
	}

	public void UpdateBoat(float DeltaTime)
	{
		gameboatController.Update(DeltaTime);
	}

	public void DrawBoat(SpriteBatch pointspritebatch)
	{
		boat.DrawBoat(pointspritebatch);
	}

	private void OnSwipeComplete(uint evt, object[] parameters)
	{
		float num = (float)parameters[0];
		float num2 = 1f;
		if (num < 0.7f)
		{
			num2 *= num2;
		}
		float acceleration = num * 52.5f * num2;
		gameboatController.SetAcceleration(acceleration);
	}
}

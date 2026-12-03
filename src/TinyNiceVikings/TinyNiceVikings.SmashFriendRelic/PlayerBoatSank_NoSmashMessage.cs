using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.SmashFriendRelic.SmashWorld;
using TinyNiceVikings.SmashFriendRelic.smash;

namespace TinyNiceVikings.SmashFriendRelic;

internal class PlayerBoatSank_NoSmashMessage
{
	private LerpHandler_Float lerper;

	private PlayerBoatSank_ButtonManager buttonmanager;

	private SmashMissMessage sashmissmessage;

	private bool Exiting;

	private SmashworldManager smashworldmanager;

	public PlayerBoatSank_NoSmashMessage(Player player)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		Exiting = false;
		buttonmanager = new PlayerBoatSank_ButtonManager();
		sashmissmessage = new SmashMissMessage();
		smashworldmanager = new SmashworldManager(ShowButtons: false, player, _IsGameOverFromSingingShip: true);
	}

	public bool UpdatePlayerBoatSank_NoSmashMessage(float DeltaTime, Player player, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
		}
		sashmissmessage.UpdateSmashMissMessage(DeltaTime, player);
		if (buttonmanager.updatePlayerBoatSank_ButtonManager(DeltaTime, player) && !Exiting && lerper.Value == 0f)
		{
			StartedExit = true;
			smashworldmanager.SyartExit();
			Exiting = true;
			sashmissmessage.StartExit();
			lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
			buttonmanager.Exit();
		}
		smashworldmanager.UpdateSmashworldManager(DeltaTime, player, Exiting);
		if (Exiting && buttonmanager.lerper.Value > 500f)
		{
			result = true;
		}
		return result;
	}

	public void DrawPlayerBoatSank_NoSmashMessage(SpriteBatch pointspritebatch)
	{
		smashworldmanager.DrawSmashworldManager(pointspritebatch);
		buttonmanager.DrawPlayerBoatSank_ButtonManager(pointspritebatch);
		sashmissmessage.DrawSmashMissMessage(pointspritebatch, lerper.Value);
	}
}

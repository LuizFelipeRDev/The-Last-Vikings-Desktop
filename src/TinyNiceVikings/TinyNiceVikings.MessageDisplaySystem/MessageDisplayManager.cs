using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Camera;
using TinyNiceVikings.ExplodingFrontParticles;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.MessageDisplaySystem;

internal class MessageDisplayManager
{
	private messageDisplayCharacter messageguy;

	private MessageButtonAndEventManager messgebuttonevents;

	public MessageDisplayManager()
	{
		Vector3 targetWorldOriginandScale = Sengine.TargetWorldOriginandScale;
		Vector2 screenOriginForThisScreenType = ScreenOriginData.GetScreenOriginForThisScreenType(MenuState.CampFire);
		CameraManager.HardSetCameraPosition(new Vector3(screenOriginForThisScreenType.X, screenOriginForThisScreenType.Y, 1f));
		ExplodingCoinsManager.instance.CancelAll();
		MessageBase mostImportantMessage = PendingMessages.GetMostImportantMessage();
		messageguy = new messageDisplayCharacter(mostImportantMessage.Message_DisplayTextForUser);
		messgebuttonevents = new MessageButtonAndEventManager(mostImportantMessage);
	}

	public void UpdateMessageDisplayManager(float DeltaTime, Player player)
	{
		MenuManager.worldmanager.UpdateWorldManager(DeltaTime, player);
		messageguy.UpdatemessageDisplayCharacter(DeltaTime, player);
		messgebuttonevents.UpdateMessageButtonAndEventManager(messageguy, player);
	}

	public void DrawMessageDisplayManager(SpriteBatch pointspritebatch)
	{
		MenuManager.worldmanager.DrawWorldManager(pointspritebatch, Vector2.Zero);
		messageguy.DrawmessageDisplayCharacter(pointspritebatch);
		messgebuttonevents.DrawMessageButtonAndEventManager(pointspritebatch);
	}
}

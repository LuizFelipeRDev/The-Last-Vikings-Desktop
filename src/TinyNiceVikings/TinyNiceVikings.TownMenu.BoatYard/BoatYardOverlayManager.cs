using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Camera;
using SEngine.Input;
using TinyNiceVikings.TownMenu.NewBoatReveal;
using TinyNiceVikings.TownMenu.Recruitment;
using TinyNiceVikings.TownMenu.Recruitment.ShopHintText;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu.BoatYard;

internal class BoatYardOverlayManager
{
	private PositionController positioncontroller;

	private BoatYardFrame boatyardframe;

	private bool Exiting;

	private ShopHintTextManager hinttextmanager;

	public BoatYardOverlayManager(Player player)
	{
		Exiting = false;
		positioncontroller = new PositionController();
		positioncontroller.LerpOffScreen(LerpOff: false);
		boatyardframe = new BoatYardFrame(player);
		hinttextmanager = new ShopHintTextManager();
		player.annalyicsSaveFlags.TappedBoatShop();
	}

	public bool UpdateBoatYardOverlayManager(float DeltaTime, TouchInput touchinput, Player player, out bool PlayerInitiatedExit, BoatYardGuy boatyardguy, WorldCharacterManager worldcharactermanager)
	{
		hinttextmanager.UpdatehopHintTextManager(DeltaTime, player, null, boatyardguy);
		if (NewBoatRevealManager.ResetCameraFromViewingNewBoat)
		{
			NewBoatRevealManager.ResetCameraFromViewingNewBoat = false;
			CameraManager.HardSetCameraPosition(new Vector3(NewBoatRevealManager.LocationOfcameraBeforeShowingBoatReveal.X, NewBoatRevealManager.LocationOfcameraBeforeShowingBoatReveal.Y, NewBoatRevealManager.LocationOfcameraBeforeShowingBoatReveal.Z));
		}
		PlayerInitiatedExit = false;
		bool result = false;
		positioncontroller.UpdatePositionController(DeltaTime);
		boatyardframe.UpdateBoatYardFrame(DeltaTime, player, positioncontroller.Offset, out var TouchedQuestion);
		if (TouchedQuestion && !ShopHintTextManager.TipTextActive)
		{
			hinttextmanager.Activate(player, worldcharactermanager, null, _IsHeroScreen: true, boatyardguy);
		}
		if (!Exiting)
		{
			if (positioncontroller.Offset.X == 0f && (touchinput.MultiTouchTapArray[0].X >= 0f || player.inputmap.BackTapped))
			{
				player.inputmap.ConsumBackButton();
				positioncontroller.LerpOffScreen();
				Exiting = true;
				PlayerInitiatedExit = true;
			}
		}
		else if (positioncontroller.Offset.X == -1024f)
		{
			result = true;
		}
		return result;
	}

	public void DrawBoatYardOverlayManager(SpriteBatch pointspritebatch)
	{
		boatyardframe.DrawBoatYardFrame(pointspritebatch, positioncontroller.Offset);
		hinttextmanager.dRAWShopHintTextManager(pointspritebatch);
	}
}

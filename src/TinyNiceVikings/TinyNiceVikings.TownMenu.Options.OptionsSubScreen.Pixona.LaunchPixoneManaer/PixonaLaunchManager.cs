using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.LaunchPixona;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.LaunchPixoneManaer;

internal class PixonaLaunchManager
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	private LaunchPixonaTextManager pixonatextmanager;

	private PixonaTwoButtonManager twobuttonmanager;

	public PixonaLaunchManager()
	{
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
		pixonatextmanager = new LaunchPixonaTextManager();
		twobuttonmanager = new PixonaTwoButtonManager();
		twobuttonmanager.SetForLaunchPixona();
	}

	public void UpdatePixonaLaunchManager(float DeltaTime, Vector2 Offset, Player player, out bool PressedBack, out bool PressedConfirmLaunchPixona)
	{
		pixonatextmanager.UpdateLaunchPixonaTextManager(DeltaTime);
		twobuttonmanager.UpdateButtonsForSignInManager(player, Offset, out PressedBack, out PressedConfirmLaunchPixona);
		if (player.player.touchinput.ReleaseTapArray[0].X > 0f)
		{
			pixonatextmanager.TryToCompleteParagraph();
		}
	}

	public void DrawPixonaLaunchManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uitiledbox.DrawFramebox(pointspritebatch, Offset + ExtraOffset);
		pixonatextmanager.DrawLaunchPixonaTextManager(pointspritebatch, Offset + ExtraOffset);
		twobuttonmanager.DrawButtonsForSignInManager(pointspritebatch, Offset);
	}
}

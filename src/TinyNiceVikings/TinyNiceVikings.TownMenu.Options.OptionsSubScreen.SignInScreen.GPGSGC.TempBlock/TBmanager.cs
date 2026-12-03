using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Localization;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.GPGSGC.TempBlock;

internal class TBmanager
{
	private MessageOnlySubScreen messagescreen;

	public TBmanager()
	{
		messagescreen = new MessageOnlySubScreen(Localization.GetText(1642));
	}

	public bool UpdateTBmanager(float DeltaTime, Player player, Vector2 LateralOffset)
	{
		return messagescreen.UpdateMessageOnlySubScreen(DeltaTime, LateralOffset, player);
	}

	public void DrawTBmanager(SpriteBatch pointspritebatch)
	{
		messagescreen.DrawMessageOnlySubScreen(pointspritebatch);
	}
}

using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.TownMenu.Options.owls;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

internal class SkipToTownButton
{
	private OwlButton owlbutton;

	public SkipToTownButton(Player player)
	{
		owlbutton = new OwlButton(7, player);
	}

	public bool UpdateSkipToTownButton(float DeltaTime, Player player)
	{
		bool result = false;
		OwlButtonType owlButtonType = owlbutton.UpdateOwlButton(DeltaTime, player.player.touchinput, player);
		if (owlButtonType != OwlButtonType.None)
		{
			result = true;
			owlbutton.FlyOff();
		}
		return result;
	}

	public void DrawSkipToTownButton(SpriteBatch pointspritebatch)
	{
		owlbutton.DrawOwlButton(pointspritebatch);
	}
}

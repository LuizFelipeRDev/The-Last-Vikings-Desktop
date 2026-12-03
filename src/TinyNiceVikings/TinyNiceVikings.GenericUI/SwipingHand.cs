using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

public class SwipingHand : GameObject
{
	public SwipingHand()
	{
		DrawRect = new Rectangle(151, 780, 15, 25);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
	}
}

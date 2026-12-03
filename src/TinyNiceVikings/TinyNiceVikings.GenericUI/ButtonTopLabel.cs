using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class ButtonTopLabel : GameObject
{
	private StringStacker strings;

	private UIButton buttonRef;

	public ButtonTopLabel(string[] description, UIButton _btnRef)
	{
		strings = new StringStacker(description.ToList(), StringStacker.ALIGNMENT.CENTER);
		buttonRef = _btnRef;
		vLocation = buttonRef.vLocation;
		vLocation.Y -= 32f * (float)description.Length * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void DrawButtonTopLabel(SpriteBatch pointspritebatch, Vector2 offset)
	{
		strings.DrawStrings(pointspritebatch, vLocation + offset);
	}
}

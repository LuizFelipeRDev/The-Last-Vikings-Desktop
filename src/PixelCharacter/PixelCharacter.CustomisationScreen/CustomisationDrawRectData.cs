using Microsoft.Xna.Framework;
using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

public class CustomisationDrawRectData
{
	public static NinePieceFrameParams customisationScreenFrameDefault = null;

	public static NinePieceFrameParams customisationScreenButtonDefault = null;

	public static Vector2 mainAndSubPieceFrameMiddleScale = Vector2.Zero;

	public static Vector2 selectablePieceFrameMiddleScale = Vector2.Zero;

	public static Vector2 subPieceButtonMiddleScale = Vector2.Zero;

	public static Vector2 confirmCancelButtonsMiddleScale = Vector2.Zero;

	public static Rectangle leftArrow = default(Rectangle);

	public static Rectangle rightArrow = default(Rectangle);
}

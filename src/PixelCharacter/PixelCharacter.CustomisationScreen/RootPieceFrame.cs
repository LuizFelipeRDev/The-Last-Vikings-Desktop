using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

internal class RootPieceFrame
{
	private NinePieceFrame frame;

	private RootPiecePicker piecePicker;

	public Vector2 vLocation;

	public RootPieceFrame(SpriteFont spriteFont)
		: this(spriteFont, null)
	{
	}

	public RootPieceFrame(SpringFont springFont)
		: this(null, springFont)
	{
	}

	private RootPieceFrame(SpriteFont spriteFont, SpringFont springFont)
	{
		frame = NinePieceFrameGenerator.GetNinePieceFrameForCharacterCreationScreen();
		frame.middleScale = CustomisationDrawRectData.mainAndSubPieceFrameMiddleScale;
		frame.middlePiece.vLocation = vLocation;
		piecePicker = new RootPiecePicker(frame.middlePiece.vLocation + new Vector2(-44f, 0f));
	}

	public void UpdateRootPieceFrame(float deltaTime, TouchInput touchInput)
	{
		frame.middlePiece.vLocation = vLocation;
		piecePicker.vLocation = vLocation;
		frame.OnUpdate(deltaTime);
		piecePicker.UpdateRootPiecePicker(deltaTime, touchInput);
	}

	public void DrawRootPieceFrame(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		frame.OnDraw(pointspritebatch, HUDCommon, offset);
		piecePicker.DrawRootPiecePicker(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
	}
}

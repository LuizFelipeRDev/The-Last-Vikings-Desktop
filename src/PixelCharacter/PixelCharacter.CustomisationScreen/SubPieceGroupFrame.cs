using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

internal class SubPieceGroupFrame
{
	private NinePieceFrame frame;

	private SubPieceGroupPicker piecePicker;

	public Vector2 vLocation;

	public SubPieceGroupFrame(SpriteFont spriteFont)
		: this(spriteFont, null)
	{
	}

	public SubPieceGroupFrame(SpringFont springFont)
		: this(null, springFont)
	{
	}

	private SubPieceGroupFrame(SpriteFont spriteFont, SpringFont springFont)
	{
		frame = NinePieceFrameGenerator.GetNinePieceFrameForCharacterCreationScreen();
		frame.middleScale = CustomisationDrawRectData.mainAndSubPieceFrameMiddleScale;
		frame.middlePiece.vLocation = vLocation;
		if (spriteFont != null)
		{
			piecePicker = new SubPieceGroupPicker(spriteFont, frame.middlePiece.vLocation + new Vector2(40f, 0f));
		}
		else
		{
			piecePicker = new SubPieceGroupPicker(springFont, frame.middlePiece.vLocation + new Vector2(40f, 0f));
		}
	}

	public void UpdateSubPieceGroupFrame(float deltaTime, TouchInput touchInput)
	{
		frame.middlePiece.vLocation = vLocation;
		piecePicker.vLocation = vLocation;
		frame.OnUpdate(deltaTime);
		piecePicker.UpdateSubPieceGroupPicker(deltaTime, touchInput, frame.middlePiece.vLocation + new Vector2(40f, 0f));
	}

	public void DrawSubPieceGroupFrame(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont spriteFont, Vector2 offset, SpringFont springFont)
	{
		frame.OnDraw(pointspritebatch, HUDCommon, offset);
		if (spriteFont != null)
		{
			piecePicker.DrawSubPieceGroupPicker(pointspritebatch, SpriteSheet, HUDCommon, spriteFont, offset, null);
		}
		else if (springFont != null)
		{
			piecePicker.DrawSubPieceGroupPicker(pointspritebatch, SpriteSheet, HUDCommon, null, offset, springFont);
		}
	}
}

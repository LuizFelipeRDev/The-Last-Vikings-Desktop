using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter.Costumes;
using SEngine;
using SEngine.Input;
using SEngine.Objects;

namespace PixelCharacter.CustomisationScreen;

internal class SelectablePieceFrame
{
	private NinePieceFrame frame;

	private SelectablePiecePicker piecePicker;

	public Vector2 vLocation;

	public SelectablePieceFrame(SpriteFont spriteFont, CostumeData cosData, SkeletonData skelData, SpringFont springFont)
	{
		frame = NinePieceFrameGenerator.GetNinePieceFrameForCharacterCreationScreen();
		frame.middleScale = CustomisationDrawRectData.selectablePieceFrameMiddleScale;
		frame.middlePiece.vLocation = new Vector2(Sengine.ReferenceScreenRes.X * 0.5f, Sengine.ReferenceScreenRes.Y - 86f);
		piecePicker = new SelectablePiecePicker(spriteFont, frame.middlePiece.vLocation, cosData, skelData, springFont);
	}

	public void UpdateSelectablePieceFrame(float deltaTime, TouchInput touchInput)
	{
		frame.middlePiece.vLocation = vLocation;
		piecePicker.vLocation = vLocation;
		frame.OnUpdate(deltaTime);
		piecePicker.UpdateSelectablePiecePicker(deltaTime, touchInput, frame.middlePiece.vLocation + new Vector2(0f, -10f));
	}

	public void DrawSelectablePieceFrame(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D CostumeSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		frame.OnDraw(pointspritebatch, HUDCommon, offset);
		piecePicker.DrawSelectablePiecePicker(pointspritebatch, SpriteSheet, CostumeSheet, HUDSheet, HUDCommon, GameFont, offset, springFont);
	}
}

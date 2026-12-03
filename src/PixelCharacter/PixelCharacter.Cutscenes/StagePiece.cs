using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class StagePiece : GameObject
{
	public bool isForeGroundPiece;

	public byte textureSheetToUse;

	public byte spriteBatchToUse;

	public StagePiece(bool drawInForeground = false)
	{
		isForeGroundPiece = drawInForeground;
	}

	public void SetRenderData(byte textureSheetIndex, byte spriteBatchIndex)
	{
		spriteBatchToUse = spriteBatchIndex;
		textureSheetToUse = textureSheetIndex;
	}

	public virtual void UpdateStagePiece(TouchInput _touchInput, float deltaTime)
	{
		base.UpdateColours(deltaTime);
	}

	public virtual void DrawStagePiece(SpriteBatch pointspritebatch, Texture2D environmentSheet, Vector2 offset)
	{
		base.Draw(pointspritebatch, environmentSheet, offset);
	}

	public virtual void WorldOffsetDrawStagePiece(SpriteBatch pointspritebatch, Texture2D environmentSheet, Vector2 offset)
	{
		base.WorldOffsetDraw(pointspritebatch, environmentSheet, vLocation + offset, scale, 0f);
	}

	public virtual void WorldOffsetDrawStagePiece(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		base.WorldOffsetDraw(spriteBatchList[spriteBatchToUse], textureList[textureSheetToUse], vLocation + offset, scale, 0f);
	}

	public virtual void DrawStagePiece(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		base.Draw(spriteBatchList[spriteBatchToUse], textureList[textureSheetToUse]);
	}

	public virtual void WorldOffsetDrawStagePiece(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		base.WorldOffsetDraw(spriteBatchList[spriteBatchToUse], textureList[textureSheetToUse], vLocation + offset, scale, 0f);
	}

	public virtual void DrawStagePiece(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		base.Draw(spriteBatchList[spriteBatchToUse], textureList[textureSheetToUse]);
	}
}

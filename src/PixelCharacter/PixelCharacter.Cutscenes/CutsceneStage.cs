using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class CutsceneStage
{
	private List<StagePiece> backgroundPieces;

	private List<StagePiece> foregroundPieces;

	private bool useWorldOffsetDraw;

	public CutsceneStage(bool _useWorldOffsetDraw)
	{
		backgroundPieces = new List<StagePiece>();
		foregroundPieces = new List<StagePiece>();
		useWorldOffsetDraw = _useWorldOffsetDraw;
	}

	public CutsceneStage(List<StagePiece> rects, bool _useWorldOffsetDraw)
	{
		useWorldOffsetDraw = _useWorldOffsetDraw;
		SetStagePieces(rects);
	}

	public void SetStagePieces(List<StagePiece> pieces)
	{
		foreach (StagePiece piece in pieces)
		{
			AddStagePiece(piece);
		}
	}

	public void AddStagePiece(StagePiece piece)
	{
		if (piece.isForeGroundPiece)
		{
			foregroundPieces.Add(piece);
		}
		else
		{
			backgroundPieces.Add(piece);
		}
	}

	public void UpdateStage(float DeltaTime, TouchInput touchInput)
	{
		if (foregroundPieces != null)
		{
			for (int i = 0; i < foregroundPieces.Count; i++)
			{
				foregroundPieces[i].UpdateStagePiece(touchInput, DeltaTime);
			}
		}
		if (backgroundPieces != null)
		{
			for (int j = 0; j < backgroundPieces.Count; j++)
			{
				backgroundPieces[j].UpdateStagePiece(touchInput, DeltaTime);
			}
		}
	}

	public void WorldOffsetDrawBackgroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset)
	{
		if (backgroundPieces != null)
		{
			for (int i = 0; i < backgroundPieces.Count; i++)
			{
				backgroundPieces[i].WorldOffsetDrawStagePiece(pointspritebatch, HUDCommon, offset);
			}
		}
	}

	public void WorldOffsetDrawForegroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset)
	{
		if (foregroundPieces != null)
		{
			for (int i = 0; i < foregroundPieces.Count; i++)
			{
				backgroundPieces[i].WorldOffsetDrawStagePiece(pointspritebatch, HUDCommon, offset);
			}
		}
	}

	public void DrawBackgroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset)
	{
		DrawBackgroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset, null);
	}

	public void DrawBackgroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpringFont springFont, Vector2 offset)
	{
		DrawBackgroundStage(pointspritebatch, SpriteSheet, HUDCommon, null, offset, springFont);
	}

	private void DrawBackgroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (backgroundPieces != null)
		{
			for (int i = 0; i < backgroundPieces.Count; i++)
			{
				backgroundPieces[i].DrawStagePiece(pointspritebatch, HUDCommon, offset);
			}
		}
	}

	public void DrawForegroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset)
	{
		DrawForegroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset, null);
	}

	public void DrawForegroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpringFont springFont, Vector2 offset)
	{
		DrawForegroundStage(pointspritebatch, SpriteSheet, HUDCommon, null, offset, springFont);
	}

	private void DrawForegroundStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (foregroundPieces != null)
		{
			for (int i = 0; i < foregroundPieces.Count; i++)
			{
				foregroundPieces[i].DrawStagePiece(pointspritebatch, HUDCommon, offset);
			}
		}
	}

	public void WorldOffsetDrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		WorldOffsetDrawBackgroundStage(spriteBatchList, textureList, spriteFontList, null, offset);
	}

	public void WorldOffsetDrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		WorldOffsetDrawBackgroundStage(spriteBatchList, textureList, null, springFontList, offset);
	}

	private void WorldOffsetDrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, List<SpringFont> springFontList, Vector2 offset)
	{
		if (spriteFontList != null)
		{
			if (backgroundPieces != null)
			{
				for (int i = 0; i < backgroundPieces.Count; i++)
				{
					backgroundPieces[i].WorldOffsetDrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
		}
		else if (springFontList != null && backgroundPieces != null)
		{
			for (int j = 0; j < backgroundPieces.Count; j++)
			{
				backgroundPieces[j].WorldOffsetDrawStagePiece(spriteBatchList, textureList, springFontList, offset);
			}
		}
	}

	public void WorldOffsetDrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		WorldOffsetDrawForegroundStage(spriteBatchList, textureList, spriteFontList, null, offset);
	}

	public void WorldOffsetDrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		WorldOffsetDrawForegroundStage(spriteBatchList, textureList, null, springFontList, offset);
	}

	public void WorldOffsetDrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, List<SpringFont> springFontList, Vector2 offset)
	{
		if (spriteFontList != null)
		{
			if (foregroundPieces != null)
			{
				for (int i = 0; i < foregroundPieces.Count; i++)
				{
					foregroundPieces[i].WorldOffsetDrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
		}
		else if (springFontList != null && foregroundPieces != null)
		{
			for (int j = 0; j < foregroundPieces.Count; j++)
			{
				foregroundPieces[j].WorldOffsetDrawStagePiece(spriteBatchList, textureList, springFontList, offset);
			}
		}
	}

	public void DrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		DrawBackgroundStage(spriteBatchList, textureList, spriteFontList, null, offset);
	}

	public void DrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		DrawBackgroundStage(spriteBatchList, textureList, null, springFontList, offset);
	}

	public void DrawBackgroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, List<SpringFont> springFontList, Vector2 offset)
	{
		if (spriteFontList != null)
		{
			if (backgroundPieces == null)
			{
				return;
			}
			if (useWorldOffsetDraw)
			{
				for (int i = 0; i < backgroundPieces.Count; i++)
				{
					backgroundPieces[i].WorldOffsetDrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
			else
			{
				for (int j = 0; j < backgroundPieces.Count; j++)
				{
					backgroundPieces[j].DrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
		}
		else
		{
			if (springFontList == null || backgroundPieces == null)
			{
				return;
			}
			if (useWorldOffsetDraw)
			{
				for (int k = 0; k < backgroundPieces.Count; k++)
				{
					backgroundPieces[k].WorldOffsetDrawStagePiece(spriteBatchList, textureList, springFontList, offset);
				}
			}
			else
			{
				for (int l = 0; l < backgroundPieces.Count; l++)
				{
					backgroundPieces[l].DrawStagePiece(spriteBatchList, textureList, springFontList, offset);
				}
			}
		}
	}

	public void DrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		DrawForegroundStage(spriteBatchList, textureList, spriteFontList, offset, null);
	}

	public void DrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		DrawForegroundStage(spriteBatchList, textureList, null, offset, springFontList);
	}

	private void DrawForegroundStage(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset, List<SpringFont> springFontList = null)
	{
		if (foregroundPieces == null)
		{
			return;
		}
		if (spriteFontList != null)
		{
			if (useWorldOffsetDraw)
			{
				for (int i = 0; i < foregroundPieces.Count; i++)
				{
					foregroundPieces[i].WorldOffsetDrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
			else
			{
				for (int j = 0; j < foregroundPieces.Count; j++)
				{
					foregroundPieces[j].DrawStagePiece(spriteBatchList, textureList, spriteFontList, offset);
				}
			}
		}
		else
		{
			if (springFontList == null)
			{
				return;
			}
			if (useWorldOffsetDraw)
			{
				for (int k = 0; k < foregroundPieces.Count; k++)
				{
					foregroundPieces[k].WorldOffsetDrawStagePiece(spriteBatchList, textureList, springFontList, offset);
				}
			}
			else
			{
				for (int l = 0; l < foregroundPieces.Count; l++)
				{
					foregroundPieces[l].DrawStagePiece(spriteBatchList, textureList, springFontList, offset);
				}
			}
		}
	}

	public void DrawStage(SpriteBatch pointspritebatch, Texture2D SpriteSheet, Texture2D HUDCommon, SpriteFont GameFont, Vector2 offset)
	{
		if (useWorldOffsetDraw)
		{
			WorldOffsetDrawBackgroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset);
			WorldOffsetDrawForegroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset);
		}
		else
		{
			DrawBackgroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset);
			DrawForegroundStage(pointspritebatch, SpriteSheet, HUDCommon, GameFont, offset);
		}
	}
}

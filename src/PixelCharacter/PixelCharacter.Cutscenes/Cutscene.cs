using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;

namespace PixelCharacter.Cutscenes;

public class Cutscene
{
	private CutsceneStage stage;

	private CutsceneCueSheet cueSheet;

	private List<SpriteBatch> spriteBatches;

	private List<Texture2D> textures;

	private List<SpriteFont> spriteFonts;

	private List<SpringFont> springFonts;

	private bool cutSceneEnded;

	public Cutscene(CutsceneStage _cutsceneStage, CutsceneCueSheet _cueSheet)
	{
		stage = _cutsceneStage;
		cueSheet = _cueSheet;
	}

	public Cutscene(CutsceneStage _cutsceneStage, CutsceneCueSheet _cueSheet, List<SpriteBatch> spriteBatchesToUseInThisCutscene, List<Texture2D> texturesToUseInThisCutscene, List<SpriteFont> spriteFontsToUseInThisCutscene)
		: this(_cutsceneStage, _cueSheet, spriteBatchesToUseInThisCutscene, texturesToUseInThisCutscene, spriteFontsToUseInThisCutscene, null)
	{
	}

	public Cutscene(CutsceneStage _cutsceneStage, CutsceneCueSheet _cueSheet, List<SpriteBatch> spriteBatchesToUseInThisCutscene, List<Texture2D> texturesToUseInThisCutscene, List<SpringFont> springFontsToUseInThisCutscene)
		: this(_cutsceneStage, _cueSheet, spriteBatchesToUseInThisCutscene, texturesToUseInThisCutscene, null, springFontsToUseInThisCutscene)
	{
	}

	private Cutscene(CutsceneStage _cutsceneStage, CutsceneCueSheet _cueSheet, List<SpriteBatch> spriteBatchesToUseInThisCutscene, List<Texture2D> texturesToUseInThisCutscene, List<SpriteFont> spriteFontsToUseInThisCutscene, List<SpringFont> springFontsToUseInThisCutscene)
	{
		stage = _cutsceneStage;
		cueSheet = _cueSheet;
		spriteBatches = spriteBatchesToUseInThisCutscene;
		textures = texturesToUseInThisCutscene;
		if (spriteFontsToUseInThisCutscene != null)
		{
			spriteFonts = spriteFontsToUseInThisCutscene;
		}
		else if (springFontsToUseInThisCutscene != null)
		{
			springFonts = springFontsToUseInThisCutscene;
		}
	}

	public void StartCutscene()
	{
		cueSheet.StartCuesheetAtEvent(0);
	}

	public bool UpdateCutscene(float DeltaTime, TouchInput touchInput)
	{
		if (stage != null)
		{
			stage.UpdateStage(DeltaTime, touchInput);
		}
		if (cueSheet != null)
		{
			cutSceneEnded = cueSheet.UpdateCueSheet(DeltaTime, touchInput);
		}
		return cutSceneEnded;
	}

	public void DrawCutscene(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpringFont springFont, Vector2 offset)
	{
		DrawCutscene(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, HUDCommon, null, offset, springFont);
	}

	public void DrawCutscene(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont gameFont, Vector2 offset)
	{
		DrawCutscene(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, HUDCommon, gameFont, offset, null);
	}

	private void DrawCutscene(SpriteBatch spriteBatch, Texture2D spriteSheet, Texture2D fullCharacterSheet, Texture2D characterPiecesSheet, Texture2D HUDSheet, Texture2D HUDCommon, SpriteFont gameFont, Vector2 offset, SpringFont springFont = null)
	{
		if (gameFont != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatch, spriteSheet, HUDCommon, gameFont, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, gameFont, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatch, spriteSheet, HUDCommon, gameFont, offset);
			}
		}
		else if (springFont != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatch, spriteSheet, HUDCommon, springFont, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatch, spriteSheet, fullCharacterSheet, characterPiecesSheet, HUDSheet, springFont, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatch, spriteSheet, HUDCommon, springFont, offset);
			}
		}
	}

	public void DrawCutscene(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset)
	{
		DrawCutscene(spriteBatchList, textureList, spriteFontList, offset, null);
	}

	public void DrawCutscene(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpringFont> springFontList, Vector2 offset)
	{
		DrawCutscene(spriteBatchList, textureList, null, offset, springFontList);
	}

	private void DrawCutscene(List<SpriteBatch> spriteBatchList, List<Texture2D> textureList, List<SpriteFont> spriteFontList, Vector2 offset, List<SpringFont> springFontList = null)
	{
		if (spriteFontList != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatchList, textureList, spriteFontList, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatchList, textureList, spriteFontList, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatchList, textureList, spriteFontList, offset);
			}
		}
		else if (springFontList != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatchList, textureList, springFontList, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatchList, textureList, springFontList, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatchList, textureList, springFontList, offset);
			}
		}
	}

	public void DrawCutscene(Vector2 offset)
	{
		if (spriteFonts != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatches, textures, spriteFonts, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatches, textures, spriteFonts, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatches, textures, spriteFonts, offset);
			}
		}
		else if (springFonts != null)
		{
			if (stage != null)
			{
				stage.DrawBackgroundStage(spriteBatches, textures, springFonts, offset);
			}
			if (cueSheet != null)
			{
				cueSheet.DrawCueSheet(spriteBatches, textures, springFonts, offset);
			}
			if (stage != null)
			{
				stage.DrawForegroundStage(spriteBatches, textures, springFonts, offset);
			}
		}
	}
}

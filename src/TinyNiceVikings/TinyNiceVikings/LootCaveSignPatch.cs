using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings;

/// <summary>
/// Repaints the lettering baked into the Loot Cave signboard sprite.
/// The Android build advertised the cave with "FREE LOOT!" to sell a rewarded
/// advert; the desktop port has no adverts, so the plank now reads
/// "LOOT CAVE". Only the lettering band is touched: the torch, the arrow tip
/// and the wood grain stay exactly as drawn, and the new letters are blended
/// over the sampled plank colour so the torch light and the shading follow the
/// original art. The sign is the <c>TunnelOfTimeSignboard</c> sprite: three
/// 40x43 frames at (0, 962) in <c>SpriteSheet</c>.
/// </summary>
internal static class LootCaveSignPatch
{
	private const int SheetX = 0;

	private const int SheetY = 962;

	private const int FrameWidth = 40;

	// AnimatedGameObject spaces animation frames by one transparent pixel
	// unless the owner calls SetToHardTileWithNoSpace, and the signboard does
	// not. The frames therefore start at x 0, 41 and 82; painting them on a
	// 40 px stride makes the lettering jump by a pixel on every animation step.
	private const int FrameSpacing = 1;

	private const int FrameCount = 3;

	// Band covered by the old "FREE LOOT!" strokes, with a small margin.
	private const int BandLeft = 13;

	private const int BandTop = 12;

	private const int BandRight = 32;

	private const int BandBottom = 27;

	private const int FirstLineTop = 13;

	private const int SecondLineTop = 19;

	private const int TextLeft = 16;

	private const int LetterWidth = 3;

	private const int LetterHeight = 5;

	private const int LetterSpacing = 1;

	// Roughly the lit plank colour, so the lettering looks carved into the wood
	// instead of painted with a flat font colour.
	private static readonly Color LetteringColour = new Color(250, 212, 160);

	private const float LetteringBlend = 0.68f;

	private static readonly Dictionary<char, string[]> Glyphs = new Dictionary<char, string[]>
	{
		{ 'A', new string[LetterHeight] { "###", "#.#", "###", "#.#", "#.#" } },
		{ 'C', new string[LetterHeight] { "###", "#..", "#..", "#..", "###" } },
		{ 'E', new string[LetterHeight] { "###", "#..", "###", "#..", "###" } },
		{ 'L', new string[LetterHeight] { "#..", "#..", "#..", "#..", "###" } },
		{ 'O', new string[LetterHeight] { "###", "#.#", "#.#", "#.#", "###" } },
		{ 'T', new string[LetterHeight] { "###", ".#.", ".#.", ".#.", ".#." } },
		{ 'V', new string[LetterHeight] { "#.#", "#.#", "#.#", "#.#", ".#." } }
	};

	internal static void Apply(Texture2D spriteSheet)
	{
		if (spriteSheet == null || spriteSheet.Format != SurfaceFormat.Color)
		{
			return;
		}
		int bandWidth = FrameWidth * FrameCount + FrameSpacing * (FrameCount - 1);
		int bandHeight = BandBottom - BandTop + 1;
		if (SheetX + bandWidth > spriteSheet.Width || SheetY + BandBottom >= spriteSheet.Height)
		{
			return;
		}
		Rectangle bandRectangle = new Rectangle(SheetX, SheetY + BandTop, bandWidth, bandHeight);
		Color[] bandPixels = new Color[bandWidth * bandHeight];
		spriteSheet.GetData(0, bandRectangle, bandPixels, 0, bandPixels.Length);
		for (int frameIndex = 0; frameIndex < FrameCount; frameIndex++)
		{
			EraseOldLettering(bandPixels, bandWidth, bandHeight, frameIndex);
			DrawWord(bandPixels, bandWidth, frameIndex, "LOOT", FirstLineTop);
			DrawWord(bandPixels, bandWidth, frameIndex, "CAVE", SecondLineTop);
		}
		spriteSheet.SetData(0, bandRectangle, bandPixels, 0, bandPixels.Length);
	}

	/// <summary>
	/// The old lettering is lighter than the plank, so every pixel of the frame
	/// band is clamped to the median of its row neighbours. Dark wood grain and
	/// the lit/dark gradient survive; only the raised strokes are flattened.
	/// </summary>
	private static void EraseOldLettering(Color[] bandPixels, int bandWidth, int bandHeight, int frameIndex)
	{
		int frameLeft = frameIndex * (FrameWidth + FrameSpacing);
		int firstColumn = BandLeft;
		int lastColumn = BandRight;
		Color[] neighbours = new Color[8];
		for (int y = 0; y < bandHeight; y++)
		{
			for (int column = firstColumn; column <= lastColumn; column++)
			{
				int x = frameLeft + column;
				int pixelIndex = y * bandWidth + x;
				Color pixel = bandPixels[pixelIndex];
				if (pixel.A < 8)
				{
					continue;
				}
				int neighbourCount = 0;
				for (int sampleColumn = column - 4; sampleColumn <= column + 4 && neighbourCount < neighbours.Length; sampleColumn++)
				{
					if (sampleColumn == column || sampleColumn < firstColumn - 2 || sampleColumn > lastColumn + 2)
					{
						continue;
					}
					Color sample = bandPixels[y * bandWidth + frameLeft + sampleColumn];
					if (sample.A >= 8)
					{
						neighbours[neighbourCount] = sample;
						neighbourCount++;
					}
				}
				if (neighbourCount < 3)
				{
					continue;
				}
				bandPixels[pixelIndex] = new Color(
					Math.Min(pixel.R, MedianChannel(neighbours, neighbourCount, 0)),
					Math.Min(pixel.G, MedianChannel(neighbours, neighbourCount, 1)),
					Math.Min(pixel.B, MedianChannel(neighbours, neighbourCount, 2)),
					pixel.A);
			}
		}
	}

	private static void DrawWord(Color[] bandPixels, int bandWidth, int frameIndex, string word, int lineTop)
	{
		int lineOffset = lineTop - BandTop;
		int frameLeft = frameIndex * (FrameWidth + FrameSpacing);
		for (int letterIndex = 0; letterIndex < word.Length; letterIndex++)
		{
			string[] glyph = Glyphs[word[letterIndex]];
			int letterLeft = frameLeft + TextLeft + letterIndex * (LetterWidth + LetterSpacing);
			for (int glyphY = 0; glyphY < LetterHeight; glyphY++)
			{
				for (int glyphX = 0; glyphX < LetterWidth; glyphX++)
				{
					if (glyph[glyphY][glyphX] != '#')
					{
						continue;
					}
					int pixelIndex = (lineOffset + glyphY) * bandWidth + letterLeft + glyphX;
					Color background = bandPixels[pixelIndex];
					bandPixels[pixelIndex] = new Color(
						Blend(background.R, LetteringColour.R),
						Blend(background.G, LetteringColour.G),
						Blend(background.B, LetteringColour.B),
						background.A);
				}
			}
		}
	}

	private static int Blend(int from, int to)
	{
		return (int)(from + (to - from) * LetteringBlend);
	}

	private static int MedianChannel(Color[] samples, int sampleCount, int channel)
	{
		int[] values = new int[sampleCount];
		for (int i = 0; i < sampleCount; i++)
		{
			values[i] = channel switch
			{
				0 => samples[i].R,
				1 => samples[i].G,
				_ => samples[i].B
			};
		}
		Array.Sort(values);
		return values[sampleCount / 2];
	}
}

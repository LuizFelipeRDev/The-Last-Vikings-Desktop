using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Credits;

internal class CreditsScroller
{
	private string[] Credits;

	private float FullTextHeight;

	private float Momentum;

	private float ScrollSpeed;

	private float CurrentDrawPosition;

	private GameObject TotalObjectAlphaAndColour;

	private float VerticalStartOffsetFromTopOfScreen;

	private List<TextObject> textobjects;

	private bool FadingOutForExit;

	public CreditsScroller(string[] _credits, SpringFont font, float NormalTextScale, float HeadingScale, float EmptyLineScale, Vector3 Colour, float _VerticalStartOffsetFromTopOfScreen, float ExtraPadWidthInScreenSpace)
	{
		FadingOutForExit = false;
		ScrollSpeed = 80f;
		VerticalStartOffsetFromTopOfScreen = _VerticalStartOffsetFromTopOfScreen;
		CurrentDrawPosition = VerticalStartOffsetFromTopOfScreen;
		TotalObjectAlphaAndColour = new GameObject();
		TotalObjectAlphaAndColour.SetDefaults();
		TotalObjectAlphaAndColour.SetAllColours(Colour.X, Colour.Y, Colour.Z);
		textobjects = new List<TextObject>();
		Credits = _credits;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Vector2 vector = SpringFontUtil.MeasureString("WPy", font);
		float num4 = 0f;
		int num5 = 0;
		for (int i = 0; i < _credits.Length; i++)
		{
			if (Credits[i] == "#")
			{
				num5 = 0;
			}
			else if (Credits[i] == "@")
			{
				num5 = 1;
			}
			else if (Credits[i] == " ")
			{
				num3++;
				num2++;
				TextObject textObject = new TextObject();
				textObject.SetText(Credits[i], font, CenterJustify: true);
				textObject.scale = EmptyLineScale;
				textObject.vLocation = new Vector2(512f, num4);
				num4 += vector.Y * EmptyLineScale;
				textobjects.Add(textObject);
			}
			else if (num5 == 0)
			{
				num2++;
				TextObject textObject = new TextObject();
				textObject.SetText(Credits[i], font, CenterJustify: true);
				textObject.scale = HeadingScale;
				textObject.vLocation = new Vector2(512f, num4);
				num4 += ExtraPadWidthInScreenSpace + vector.Y * HeadingScale;
				textobjects.Add(textObject);
			}
			else
			{
				num++;
				num2++;
				TextObject textObject = new TextObject();
				textObject.SetText(Credits[i], font, CenterJustify: true);
				textObject.scale = NormalTextScale;
				textObject.vLocation = new Vector2(512f, num4);
				num4 += ExtraPadWidthInScreenSpace + vector.Y * NormalTextScale;
				textobjects.Add(textObject);
			}
		}
		FullTextHeight = vector.Y * EmptyLineScale * (float)num3;
		FullTextHeight += vector.Y * HeadingScale * (float)num2;
		FullTextHeight += vector.Y * NormalTextScale * (float)num;
	}

	public void FadeOutForExit()
	{
		FadingOutForExit = true;
		TotalObjectAlphaAndColour.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
	}

	public void UpdateCreditsScroller(Vector2[] MultiTouchTouchLocations, float DeltaTime)
	{
		TotalObjectAlphaAndColour.UpdateColours(DeltaTime);
		if (CurrentDrawPosition < 0f - FullTextHeight + 1f * Sengine.ReferenceScreenRes.Y)
		{
			if (TotalObjectAlphaAndColour.fTargetAlpha != 0f)
			{
				TotalObjectAlphaAndColour.SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
			}
			if (TotalObjectAlphaAndColour.fAlpha == 0f)
			{
				CurrentDrawPosition = VerticalStartOffsetFromTopOfScreen;
				if (!FadingOutForExit)
				{
					TotalObjectAlphaAndColour.SetAlpha(AlphaTargetOnly: true, 0.7f, 0f, 1f);
				}
			}
			CurrentDrawPosition -= ScrollSpeed * DeltaTime;
		}
		else
		{
			CurrentDrawPosition -= ScrollSpeed * DeltaTime;
		}
	}

	public void DrawCreditsScroller(SpringFont GameFont, SpriteBatch pointspritebatch, Vector2 Offset)
	{
		foreach (TextObject textobject in textobjects)
		{
			textobject.DrawText(textobject.stringToDraw, GameFont, new Vector2(0f, CurrentDrawPosition) + Offset, textobject.scale, textobject.vLocation, TotalObjectAlphaAndColour.GetColour(), TotalObjectAlphaAndColour.fAlpha, pointspritebatch, DrawWithDropShadow: false, drawFullShadow: false);
		}
	}
}

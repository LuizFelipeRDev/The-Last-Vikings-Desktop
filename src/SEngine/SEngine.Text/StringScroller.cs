using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Text;

public class StringScroller
{
	private string TextToDisplay;

	private float MaxLength;

	private float HoldTimeBeforeScroll;

	private float HoldTimeAtEndOfScroll;

	private float ScrollSpeedPerCharacter;

	private List<string> strings;

	private bool WillScroll;

	private float FadeOutTime;

	private float FadeInTime;

	public float FAlpha;

	private float Timer;

	private int CurrentArrayIndex;

	private int State;

	public StringScroller(float _MaxLength, string _TextToDisplay, SpringFont springFont, float _HoldTimeBeforeScroll = 1f, float _HoldTimeAtEndOfScroll = 1f, float _ScrollSpeedPerCharacter = 0.2f, float _FadeOutTime = 0.2f, float _FadeInTime = 0f, string ExtraText = "...")
	{
		SetUpOnConstruct(_MaxLength, _TextToDisplay, _HoldTimeBeforeScroll, _HoldTimeAtEndOfScroll, _ScrollSpeedPerCharacter, _FadeOutTime, _FadeInTime, ExtraText, null, springFont);
	}

	public StringScroller(float _MaxLength, string _TextToDisplay, SpriteFont font, float _HoldTimeBeforeScroll = 1f, float _HoldTimeAtEndOfScroll = 1f, float _ScrollSpeedPerCharacter = 0.2f, float _FadeOutTime = 0.2f, float _FadeInTime = 0f, string ExtraText = "...")
	{
		SetUpOnConstruct(_MaxLength, _TextToDisplay, _HoldTimeBeforeScroll, _HoldTimeAtEndOfScroll, _ScrollSpeedPerCharacter, _FadeOutTime, _FadeInTime, ExtraText, font);
	}

	private void SetUpOnConstruct(float _MaxLength, string _TextToDisplay, float _HoldTimeBeforeScroll = 1f, float _HoldTimeAtEndOfScroll = 1f, float _ScrollSpeedPerCharacter = 0.2f, float _FadeOutTime = 0.2f, float _FadeInTime = 0f, string ExtraText = "...", SpriteFont font = null, SpringFont springFont = null)
	{
		FAlpha = 1f;
		FadeInTime = _FadeInTime;
		FadeOutTime = _FadeOutTime;
		TextToDisplay = _TextToDisplay;
		MaxLength = _MaxLength;
		HoldTimeBeforeScroll = _HoldTimeBeforeScroll;
		HoldTimeAtEndOfScroll = _HoldTimeAtEndOfScroll;
		ScrollSpeedPerCharacter = _ScrollSpeedPerCharacter;
		Vector2 vector = Vector2.Zero;
		if (springFont != null)
		{
			vector = SpringFontUtil.MeasureString(TextToDisplay, springFont);
		}
		else if (font != null)
		{
			vector = font.MeasureString(TextToDisplay);
		}
		if (!(vector.X > _MaxLength))
		{
			return;
		}
		WillScroll = true;
		strings = new List<string>();
		bool flag = false;
		Vector2 vector2 = Vector2.Zero;
		if (springFont != null)
		{
			vector2 = SpringFontUtil.MeasureString(ExtraText, springFont);
		}
		else if (font != null)
		{
			vector2 = font.MeasureString(ExtraText);
		}
		string text = TextToDisplay;
		int num = 0;
		while (!flag)
		{
			bool WasTrimmed = true;
			string text2 = "";
			if (font != null)
			{
				text2 = TextFunctions.TrimString(_MaxLength - vector2.X, text, font, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction: false, out WasTrimmed);
			}
			else if (springFont != null)
			{
				text2 = TextFunctions.TrimString(_MaxLength - vector2.X, text, springFont, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction: false, out WasTrimmed);
			}
			if (WasTrimmed)
			{
				text2 += "...";
			}
			strings.Add(text2);
			num++;
			text = "";
			for (int i = num; i < TextToDisplay.Length; i++)
			{
				text += TextToDisplay[i];
			}
			if (!WasTrimmed || TextToDisplay.Length == 0)
			{
				flag = true;
			}
		}
	}

	public void UpdateStringScroller(float DeltaTime)
	{
		if (!WillScroll)
		{
			return;
		}
		Timer += DeltaTime;
		if (State == 0)
		{
			if (Timer < FadeInTime)
			{
				FAlpha = Timer / FadeInTime;
			}
			else
			{
				FAlpha = 1f;
			}
			CurrentArrayIndex = 0;
			if (Timer > HoldTimeBeforeScroll + FadeInTime)
			{
				Timer = 0f;
				State = 1;
				CurrentArrayIndex = 1;
			}
		}
		else if (State == 1)
		{
			while (Timer > ScrollSpeedPerCharacter)
			{
				Timer -= ScrollSpeedPerCharacter;
				CurrentArrayIndex++;
				if (CurrentArrayIndex >= strings.Count)
				{
					CurrentArrayIndex = strings.Count - 1;
					State = 2;
					Timer = 0f;
				}
			}
		}
		else
		{
			if (State != 2)
			{
				return;
			}
			CurrentArrayIndex = strings.Count - 1;
			if (!(Timer > HoldTimeAtEndOfScroll))
			{
				return;
			}
			if (FadeOutTime > 0f)
			{
				FAlpha = Timer - HoldTimeAtEndOfScroll;
				FAlpha = 1f - FAlpha / FadeOutTime;
				if (FAlpha <= 0f)
				{
					Timer = 0f;
					State = 0;
				}
			}
			else
			{
				Timer = 0f;
				State = 0;
			}
		}
	}

	public string GetString()
	{
		if (!WillScroll)
		{
			return TextToDisplay;
		}
		return strings[CurrentArrayIndex];
	}
}

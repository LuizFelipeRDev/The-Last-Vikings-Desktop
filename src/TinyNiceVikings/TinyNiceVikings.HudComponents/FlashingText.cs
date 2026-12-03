using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;

namespace TinyNiceVikings.HudComponents;

internal class FlashingText
{
	private FlickerHandler oFlickerHandler;

	private PopLerper oTweenHandler;

	private string sDisplayString = "";

	private Color cColor = Color.White;

	private Vector2 vSpawnPosition;

	private int iState = 0;

	private float fElapsed = 0f;

	public FlashingText()
	{
		oFlickerHandler = new FlickerHandler();
		oTweenHandler = new PopLerper(0f, 0f, 0f);
	}

	public void SetColor(Color color)
	{
		cColor = color;
	}

	public bool IsFlashing()
	{
		return iState > 0;
	}

	public string GetText()
	{
		return sDisplayString;
	}

	public void Start(string text, float flickerDuration, Vector2 position, float scale = 1.4f)
	{
		oTweenHandler.Init(0f, scale * 1.2f, scale, 0.4f, 0.2f, 0f);
		sDisplayString = text;
		vSpawnPosition = position;
		oFlickerHandler.Flicker(flickerDuration, 0.1f, _endVisibility: true);
		iState = 1;
		fElapsed = 0f;
	}

	public void Stop()
	{
		fElapsed = 0f;
		iState = 0;
	}

	public void Update(float DeltaTime)
	{
		switch (iState)
		{
		case 0:
			fElapsed = 0f;
			break;
		case 1:
			oTweenHandler.OnUpdate(DeltaTime);
			fElapsed += DeltaTime;
			if (fElapsed > 0.1f)
			{
				iState = 2;
			}
			break;
		case 2:
			oTweenHandler.OnUpdate(DeltaTime);
			oFlickerHandler.Update(DeltaTime);
			if (!oFlickerHandler.IsRunning)
			{
				iState = 0;
			}
			break;
		}
	}

	private void DrawTextHelperFunc(SpriteBatch pointspritebatch, SpringFont gamefont)
	{
		TextFunctions.DrawJustifiedText(sDisplayString, oTweenHandler.CurrentValue, vSpawnPosition, cColor, 1f, gamefont, pointspritebatch, DrawWithDropShadow: true);
	}

	public void Draw(SpriteBatch pointspritebatch, SpringFont gamefont)
	{
		if (iState == 2)
		{
			if (oFlickerHandler.Visible)
			{
				DrawTextHelperFunc(pointspritebatch, gamefont);
			}
		}
		else if (iState != 0)
		{
			DrawTextHelperFunc(pointspritebatch, gamefont);
		}
	}
}

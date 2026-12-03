using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;

namespace TinyNiceVikings.HudComponents;

internal class PoppingText
{
	private string sStringToDisplay = "";

	private PopLerper oScaleLerper;

	private PopLerper oAlphaLerper;

	private Color cTextColor = Color.White;

	private Vector2 vSpawnPosition;

	public PoppingText()
	{
		oScaleLerper = new PopLerper(0f, 0f, 0f);
		oAlphaLerper = new PopLerper(0f, 0f, 0f);
	}

	public void Spawn(string displayText, Vector2 position, Vector2 minmaxScale, Color color, float fadeoutspeed = 0.02f)
	{
		sStringToDisplay = displayText;
		cTextColor = color;
		vSpawnPosition = position;
		float num = 1.25f;
		oScaleLerper.Init(minmaxScale.X, minmaxScale.Y * num, minmaxScale.Y, 0.4f, 0.2f, 0f);
		oAlphaLerper.Init(0f, 1f, 0f, 0.4f, fadeoutspeed, 0f);
	}

	public void Update(float dt)
	{
		oScaleLerper.OnUpdate(dt);
		oAlphaLerper.OnUpdate(dt);
	}

	public void Draw(SpriteBatch pointspritebatch, SpringFont font)
	{
		if (oScaleLerper.TargetValue != 0f)
		{
			TextFunctions.DrawJustifiedText(sStringToDisplay, oScaleLerper.CurrentValue, vSpawnPosition, cTextColor, oAlphaLerper.CurrentValue, font, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}

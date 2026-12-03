using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class NewRelicReveal : GameObject
{
	private float Timer;

	private float ScaleMultiplier;

	private bool ScaleisComplete;

	private bool IsBubbleShield;

	public NewRelicReveal(GameObject Parent_icon, bool IsForLandBattleBubbleShield = false)
	{
		IsBubbleShield = IsForLandBattleBubbleShield;
		DrawRect = Parent_icon.DrawRect;
		if (IsBubbleShield)
		{
			DrawRect = ItemBubbleShield.BubbleRect;
		}
		scale = Parent_icon.scale;
		SetDrawOriginToCentre();
		ScaleMultiplier = 10f;
		SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		ScaleisComplete = false;
	}

	public bool UpdateNewRelicReveal(float DeltaTime)
	{
		bool result = false;
		float num = 0.4f;
		if (Timer < num)
		{
			Timer += DeltaTime;
			if (Timer >= num)
			{
				SetAlpha(AlphaTargetOnly: true, 0.5f, 0f, 1f);
			}
		}
		else
		{
			UpdateColours(DeltaTime);
			ScaleMultiplier = 1f + (1f - fAlpha) * 10f;
			if (ScaleMultiplier < 1.05f && !ScaleisComplete)
			{
				result = true;
				ScaleisComplete = true;
			}
		}
		return result;
	}

	public void DrawNewRelicReveal(SpriteBatch pointspritebatch, Vector2 Offset, Texture2D texture, bool IsGreen)
	{
		Draw(pointspritebatch, texture, Offset, scale * ScaleMultiplier, 0f, DrawInToRectangle: true);
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BuildIcon : GameObject
{
	private float CNTR;

	private bool IsOn;

	private float Timer;

	private float LastOnTime;

	public BuildIcon(Vector2 Pos)
	{
		DrawRect = new Rectangle(0, 966, 59, 58);
		vLocation = Pos;
		SetDrawOriginToCentre();
		scale = 1f;
		bActive = false;
		LastOnTime = 0.3f;
		IsOn = true;
		Timer = LastOnTime;
	}

	public void Activate_StartTransition()
	{
		bActive = true;
	}

	public void Deactivate()
	{
		bActive = false;
	}

	public void UpdateIcon(float DeltaTime)
	{
		if (!bActive)
		{
			return;
		}
		Timer -= DeltaTime;
		if (Timer < 0f)
		{
			if (IsOn)
			{
				IsOn = false;
				Timer = LastOnTime * 0.5f;
			}
			else
			{
				IsOn = true;
				Timer = LastOnTime;
			}
			LastOnTime *= 0.8f;
			if (LastOnTime < 0.1f)
			{
				LastOnTime = 0.1f;
			}
		}
	}

	public void DrawIcon(SpriteBatch pointspritebatch)
	{
		if (bActive && IsOn)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.UISheet);
		}
	}
}

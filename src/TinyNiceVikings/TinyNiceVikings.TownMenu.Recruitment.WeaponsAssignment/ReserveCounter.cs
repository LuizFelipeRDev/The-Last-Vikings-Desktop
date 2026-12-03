using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;

internal class ReserveCounter : GameObject
{
	private int NumberInReserve;

	private LerpHandler_Float lerper;

	public ReserveCounter(int StartingCount)
	{
		NumberInReserve = StartingCount;
		lerper = new LerpHandler_Float();
		SetCounterColours(IsAtStart: true);
		scale = 2f;
		vLocation = new Vector2(60f, 25f);
		if (StartingCount == -1)
		{
			bActive = false;
		}
		else
		{
			bActive = true;
		}
	}

	public void SetNewCount(int NewTotalInReserve)
	{
		if (NewTotalInReserve != NumberInReserve)
		{
			NumberInReserve = NewTotalInReserve;
			lerper.SetLerp(SetStartingSize: true, 1f, 0f, 2f, ForceResetSpeed: true);
			SetCounterColours(IsAtStart: false);
			if (NewTotalInReserve == -1)
			{
				bActive = false;
			}
			else
			{
				bActive = true;
			}
		}
	}

	private void SetCounterColours(bool IsAtStart)
	{
		if (NumberInReserve > 0)
		{
			SetColours(!IsAtStart, 0.1f, 0.4f, 1f, 0.2f, 0.4f, 1f, 0.2f);
		}
		else
		{
			SetColours(!IsAtStart, 0.1f, 1f, 0.2f, 0.2f, 1f, 0.2f, 0.2f);
		}
	}

	public void UpdateReserveCounter(float DeltaTime)
	{
		if (bActive)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			UpdateColours(DeltaTime);
		}
	}

	public void DrawReserveCounter(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (bActive)
		{
			TextFunctions.DrawTextWithDropShadow(NumberInReserve.ToString() ?? "", scale + lerper.Value, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: true);
		}
	}
}

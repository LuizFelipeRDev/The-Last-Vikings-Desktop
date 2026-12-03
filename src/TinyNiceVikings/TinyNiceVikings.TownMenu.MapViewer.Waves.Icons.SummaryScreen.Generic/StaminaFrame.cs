using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

internal class StaminaFrame : GameObject
{
	private Vector2 vscale;

	public int Capacity;

	public int CurrentContentsOnCreate;

	private GameObject LeftEnd;

	private GameObject RightEnd;

	private List<StaminaFilling> staminafillings;

	public StaminaFrame(int Length, int Capacity, int Held, float StainaNibblitWidth, int ExtraNiblitsForReveal)
	{
		LeftEnd = new GameObject();
		LeftEnd.DrawRect = new Rectangle(677, 257, 3, 12);
		LeftEnd.scale = 3f * Sengine.ScreenRationReductionMultiplier.Y;
		LeftEnd.SetDrawOriginToCentre();
		LeftEnd.DrawOrigin.X = 2f;
		LeftEnd.vLocation.X = (float)(-Length) * 0.5f;
		RightEnd = new GameObject();
		RightEnd.DrawRect = new Rectangle(684, 257, 3, 12);
		RightEnd.scale = 3f * Sengine.ScreenRationReductionMultiplier.Y;
		RightEnd.SetDrawOriginToCentre();
		RightEnd.DrawOrigin.X = 1f;
		RightEnd.vLocation.X = (float)Length * 0.5f;
		DrawRect = new Rectangle(681, 257, 1, 12);
		SetDrawOriginToCentre();
		vscale = new Vector2(Length, 3f);
		staminafillings = new List<StaminaFilling>();
		int num = Capacity;
		if (Held > num)
		{
			num = Held;
		}
		for (int i = 0; i < num; i++)
		{
			StaminaFilling item = new StaminaFilling(StainaNibblitWidth, i, i < Held || ExtraNiblitsForReveal > 0, num);
			staminafillings.Add(item);
		}
		if (ExtraNiblitsForReveal > 0)
		{
			for (int num2 = staminafillings.Count - 1; num2 > -1; num2--)
			{
				if (ExtraNiblitsForReveal > 0)
				{
					ExtraNiblitsForReveal--;
					staminafillings[num2].SetForBonus();
				}
			}
		}
		if (Held > Capacity)
		{
			int num3 = Held - Capacity;
			for (int num4 = staminafillings.Count - 1; num4 > -1; num4--)
			{
				if (num3 > 0)
				{
					num3--;
					staminafillings[num4].SetForOverCap();
				}
			}
		}
		CurrentContentsOnCreate = Held;
	}

	internal static void ConstructStaminaBar(ref StaminaFrame frame, int Capacity, int Fullness)
	{
		float num = 10f;
		float num2 = (float)Capacity * num + 6f;
		frame = new StaminaFrame((int)num2, Capacity, Fullness, num, 0);
	}

	public void SetForStaminaBonusScreen(int StaminaGiven)
	{
		for (int num = staminafillings.Count - 1; num > -1; num--)
		{
			if (StaminaGiven > 0 && staminafillings[num].IsActive)
			{
				StaminaGiven--;
				staminafillings[num].SetForBonus();
			}
		}
	}

	public void SetDisabled()
	{
		RightEnd.SetAllColours(ColourData.MainRed);
		LeftEnd.SetAllColours(ColourData.MainRed);
		SetAllColours(ColourData.MainRed);
		for (int i = 0; i < staminafillings.Count; i++)
		{
			staminafillings[i].SetToZeroStamina();
		}
	}

	public void UpdateStaminaFrame(float DeltaTime)
	{
		for (int i = 0; i < staminafillings.Count; i++)
		{
			staminafillings[i].UpdateStaminaFilling(DeltaTime);
		}
	}

	public void DrawStaminaFrame(SpriteBatch pointspritebatch, Vector2 Offset, float AlphaMultiplierForNiblets)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, vscale);
		RightEnd.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		LeftEnd.Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		for (int i = 0; i < staminafillings.Count; i++)
		{
			staminafillings[i].DrawStaminaFilling(pointspritebatch, Offset, AlphaMultiplierForNiblets);
		}
	}
}

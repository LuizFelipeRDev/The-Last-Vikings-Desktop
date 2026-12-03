using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.LandBattles.BattleBar.ChainIcons;

internal class ChainIcon : GameObject
{
	private PopLerper lerper;

	private float FlashTimer;

	private bool Ending;

	private int EndCounter;

	public ChainIcon(int Index)
	{
		Reset();
		scale = 2f;
		vLocation.Y = (float)Index * 20f * scale * Sengine.ScreenRatioUpwardsMultiplier.Y;
		SetDrawOriginToCentre();
		Ending = false;
	}

	public void Reset()
	{
		if (lerper == null)
		{
			lerper = new PopLerper();
			lerper.m_peakValue = 1f;
		}
		DrawRect = GetRectForZone(TargetZone.None);
		Ending = false;
	}

	public void Activate(TargetZone targetzone)
	{
		DrawRect = GetRectForZone(targetzone);
		lerper = new PopLerper();
		DrawRect = GetRectForZone(targetzone);
		Ending = false;
	}

	public void CompletedChain()
	{
		Ending = true;
		FlashTimer = 0.1f;
		EndCounter = 6;
	}

	public void UpdateChainIcon(float DeltaTime)
	{
		lerper.OnUpdate(DeltaTime);
		if (Ending)
		{
			FlashTimer -= DeltaTime;
			if (FlashTimer < -0.05f)
			{
				FlashTimer = 0.1f;
				EndCounter--;
			}
			if (EndCounter <= 0)
			{
				Reset();
			}
		}
	}

	public void DrawChainIcon(SpriteBatch pointsoritebatch, Vector2 Offset)
	{
		if (!Ending || !(FlashTimer < 0f))
		{
			scale = 2f * lerper.CurrentValue;
			Draw(pointsoritebatch, AssetContainer.UISheetThree, Offset);
		}
	}

	private static Rectangle GetRectForZone(TargetZone targetzone)
	{
		Rectangle result = new Rectangle(237, 339, 17, 16);
		switch (targetzone)
		{
		case TargetZone.LandBattle_ExtraAttack:
			result = new Rectangle(255, 339, 17, 16);
			break;
		case TargetZone.LandBattle_ExtraEvade:
			result = new Rectangle(273, 339, 17, 16);
			break;
		case TargetZone.LandBattle_ExtraCritical:
			result = new Rectangle(291, 339, 17, 16);
			break;
		case TargetZone.LandBattle_ReplenishATroop:
			result = new Rectangle(309, 339, 17, 16);
			break;
		case TargetZone.LandBattle_ExtraBarSpeed:
			result = new Rectangle(327, 339, 17, 16);
			break;
		}
		return result;
	}
}

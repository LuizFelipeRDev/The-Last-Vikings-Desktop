using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.XPDisplay;

internal class XPBar_UIBar
{
	private UI_Bar uibar;

	private float RawPercent;

	private float StartingXP;

	private float NewXPToBeAdded;

	private float XPCut_DueTpWrapping;

	private float TotaTargetlXP;

	public bool IsFull_AndIsAtCap;

	private bool WillgetFull;

	private int HeroIndex;

	private int SubAssencion_XPLevel;

	private int AsscensionLevel;

	private bool IsAtFullMax_CanNeverLevelAgain;

	private int NumberOfTimersBarWillGetFull;

	private XPWrapCalculator xpwrapcalculator;

	public XPBar_UIBar(Player player, int _HeroIndex, float CenterPoint)
	{
		xpwrapcalculator = new XPWrapCalculator(player, _HeroIndex);
		XPCut_DueTpWrapping = 0f;
		HeroIndex = _HeroIndex;
		uibar = new UI_Bar(6f, new Vector2(54f, 12f), Game1.WHitePixelRect, new Vector2(CenterPoint, Sengine.ReferenceScreenRes.Y * 0.65f), IsVertical: true);
		RawPercent = 0f;
		AsscensionLevel = player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel();
		SubAssencion_XPLevel = player.herostatusinfo.herostatuses[HeroIndex].SubAssencion_XPLevel;
		IsAtFullMax_CanNeverLevelAgain = false;
		StartingXP = player.herostatusinfo.herostatuses[HeroIndex].XP;
		if (player.stats.IsUsingAutoFire)
		{
			NewXPToBeAdded = (int)((float)player.livestats.CurrentDistainceForRun * 0.5f);
		}
		else
		{
			NewXPToBeAdded = player.livestats.CurrentDistainceForRun;
		}
		TotaTargetlXP = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out var CurrentlyAtTopeLevel);
		ColourData.SetGreenBar(uibar);
		float percentageFull_ZeroToOne = StartingXP / TotaTargetlXP;
		NumberOfTimersBarWillGetFull = 0;
		if (CurrentlyAtTopeLevel)
		{
			IsFull_AndIsAtCap = true;
		}
		if (player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel() >= HeroData.MaximumHeroLevel_StartsAtZero)
		{
			IsFull_AndIsAtCap = true;
			IsAtFullMax_CanNeverLevelAgain = true;
		}
		else if (NewXPToBeAdded + StartingXP >= TotaTargetlXP)
		{
			float num = StartingXP;
			float num2 = NewXPToBeAdded;
			float num3 = HeroXPData.GetXPTarget_ForNextLevel(SubAssencion_XPLevel, AsscensionLevel, out CurrentlyAtTopeLevel);
			while (num2 > 0f)
			{
				if (num > 0f)
				{
					num3 -= num;
					num = 0f;
				}
				if (num2 > 0f)
				{
					if (num2 > num3)
					{
						num2 -= num3;
						NumberOfTimersBarWillGetFull++;
						num3 = HeroXPData.GetXPTarget_ForNextLevel(player.herostatusinfo.herostatuses[HeroIndex].SubAssencion_XPLevel + NumberOfTimersBarWillGetFull, player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel(), out CurrentlyAtTopeLevel);
					}
					else
					{
						num2 = 0f;
					}
				}
			}
			WillgetFull = true;
		}
		uibar.SetFullness(percentageFull_ZeroToOne);
	}

	public bool UpdateXPBar_UIBar(float RawPercentageThroughEntireLerp, float DeltaTime, Player player)
	{
		bool result = false;
		if (true)
		{
			result = xpwrapcalculator.UpdateXPWrapCalculator(RawPercentageThroughEntireLerp, player);
			uibar.SetFullness(xpwrapcalculator.CurrentValue);
		}
		uibar.BarContents.UpdateColours(DeltaTime);
		return result;
	}

	private void AtMax()
	{
		uibar.BarContents.SetColours(TargetColoursOnly: false, 0.1f, 0.8f, 0.1f, 0.1f, uibar.BarContents.fTargetRed, uibar.BarContents.fTargetGreen, uibar.BarContents.fTargetBlue);
		IsFull_AndIsAtCap = true;
		uibar.BarContents.AlphaCycle(0.2f, 1f, 0.4f);
		uibar.SetFullness(1f);
	}

	public void DrawXPBar_UIBar(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uibar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
	}
}

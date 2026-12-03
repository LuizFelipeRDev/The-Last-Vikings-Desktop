using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Economy;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;

internal class AttackPanelBars
{
	private UI_Bar[] uibars;

	private UI_Bar[] BaseUnituibars;

	public int Troops;

	private GameObject TroopObj;

	internal static float Height = 5f;

	internal static float FullLengthRecruitment = 45f;

	private string[] Stats;

	private bool DrawBonusBar0;

	private bool DrawBonusBar1;

	private bool DrawBonusBar2;

	public bool DrawText;

	private bool SkipDrawFrame;

	private Color[] TextColours;

	public AttackPanelBars(Army army, bool IfForPVPBattleScreen = false, int TroopCountToDisplay = -1, bool UsePVPArmy = false, bool _DrawText = true, bool DooNotDrawFrameBG = false, bool IsForWeaponsPanel = false)
	{
		SkipDrawFrame = DooNotDrawFrameBG;
		DrawText = _DrawText;
		GenericAttackUnit primaryUnit = army.PrimaryUnit;
		if (UsePVPArmy)
		{
			army.PrimaryUnit = army.PVP_PrimaryUnit;
		}
		Troops = TroopCountToDisplay;
		uibars = new UI_Bar[3];
		BaseUnituibars = new UI_Bar[3];
		Stats = new string[3];
		Stats[0] = " ";
		Stats[1] = " ";
		Stats[2] = " ";
		int num = 45;
		int num2 = 6;
		if (IfForPVPBattleScreen)
		{
			num2 = 5;
			num = 50;
		}
		else
		{
			num = 45;
			num2 = 5;
		}
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(num, num2), Game1.WHitePixelRect, Vector2.Zero);
			BaseUnituibars[i] = new UI_Bar(SceneData.PixelScale, new Vector2(num, num2), Game1.WHitePixelRect, Vector2.Zero);
			ColourData.SetGreyBar(BaseUnituibars[i]);
		}
		ColourData.SetRedBar(uibars[0]);
		ColourData.SetGreenBar(uibars[1]);
		ColourData.SetOrangeBar(uibars[2]);
		if (IfForPVPBattleScreen)
		{
			uibars[1].vLocation.Y += ((float)num2 + 2.5f) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			uibars[2].vLocation.Y += ((float)num2 * 2f + 4.5f) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		}
		else
		{
			uibars[1].vLocation.Y += (float)(num2 + 2) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			uibars[2].vLocation.Y += (float)(num2 * 2 + 4) * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		}
		float num3 = 1f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num3 = 10f;
		}
		BaseUnituibars[0].SetFullness(army.BasicUnit.AttackDmg / ((float)EconomyData.MaximumInAnyArmyBar * num3));
		BaseUnituibars[1].SetFullness(army.BasicUnit.Evade / ((float)EconomyData.MaximumInAnyArmyBar * num3));
		BaseUnituibars[2].SetFullness(army.BasicUnit.Critical / ((float)EconomyData.MaximumInAnyArmyBar * num3));
		BaseUnituibars[1].vLocation.Y = uibars[1].vLocation.Y;
		BaseUnituibars[2].vLocation.Y = uibars[2].vLocation.Y;
		DrawBonusBar0 = false;
		DrawBonusBar1 = false;
		DrawBonusBar2 = false;
		if (army.PrimaryUnit.AttackDmg > army.BasicUnit.AttackDmg)
		{
			uibars[0].SetFullness(EnsurePercentBigger(army.BasicUnit.AttackDmg, army.PrimaryUnit.AttackDmg, 2f, (float)EconomyData.MaximumInAnyArmyBar * num3));
			DrawBonusBar0 = true;
		}
		if (army.PrimaryUnit.Evade > army.BasicUnit.Evade)
		{
			uibars[1].SetFullness(EnsurePercentBigger(army.BasicUnit.Evade, army.PrimaryUnit.Evade, 2f, (float)EconomyData.MaximumInAnyArmyBar * num3));
			DrawBonusBar1 = true;
		}
		if (army.PrimaryUnit.Critical > army.BasicUnit.Critical)
		{
			uibars[2].SetFullness(EnsurePercentBigger(army.BasicUnit.Critical, army.PrimaryUnit.Critical, 2f, (float)EconomyData.MaximumInAnyArmyBar * num3));
			DrawBonusBar2 = true;
		}
		float num4 = 10f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num4 = 1f;
		}
		Stats[0] = (int)(army.PrimaryUnit.AttackDmg * num4) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		Stats[1] = (int)(army.PrimaryUnit.Evade * num4) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		Stats[2] = (int)(army.PrimaryUnit.Critical * num4) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		TroopObj = new GameObject();
		TroopObj.vLocation = new Vector2(-77f, 15f + 36f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TroopObj.SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
		army.PrimaryUnit = primaryUnit;
		TextColours = new Color[3];
		for (int j = 0; j < TextColours.Length; j++)
		{
			TextColours[j] = Color.Gray;
		}
	}

	public void OverrideArmyText(GenericAttackUnit PrimaryUnit, bool SetDamageToGreen, bool SetCriticalToGreem, bool SetEvadeToGreen, GenericAttackUnit PrimaryUnitWIthoutModifiers)
	{
		float num = 10f;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			num = 1f;
		}
		Stats[0] = (int)(PrimaryUnit.AttackDmg * num) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		Stats[1] = (int)(PrimaryUnit.Evade * num) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		Stats[2] = (int)(PrimaryUnit.Critical * num) + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		if (SetDamageToGreen)
		{
			TextColours[0] = Color.YellowGreen;
			int num2 = (int)(PrimaryUnitWIthoutModifiers.AttackDmg * num);
			int num3 = (int)(PrimaryUnit.AttackDmg * num);
			num3 -= num2;
			Stats[0] = num2 + "+" + num3 + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		}
		if (SetCriticalToGreem)
		{
			TextColours[2] = Color.YellowGreen;
			int num4 = (int)(PrimaryUnitWIthoutModifiers.Critical * num);
			int num5 = (int)(PrimaryUnit.Critical * num);
			num5 -= num4;
			Stats[2] = num4 + "+" + num5 + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		}
		if (SetEvadeToGreen)
		{
			TextColours[1] = Color.YellowGreen;
			int num6 = (int)(PrimaryUnitWIthoutModifiers.Evade * num);
			int num7 = (int)(PrimaryUnit.Evade * num);
			num7 -= num6;
			Stats[1] = num6 + "+" + num7 + "/" + EconomyData.MaximumInAnyArmyBar * 10;
		}
	}

	public void SetForBonusGreen()
	{
		for (int i = 0; i < uibars.Length; i++)
		{
			ColourData.SetSuperGreenBar(uibars[i]);
		}
	}

	private float EnsurePercentBigger(float BaseStat, float StatWithWeapons, float Percent, float fullBarLength)
	{
		float num = BaseStat / fullBarLength;
		float num2 = StatWithWeapons / fullBarLength;
		if (num2 < num + Percent * 0.01f)
		{
			num2 = num + Percent * 0.01f;
		}
		return num2;
	}

	public void UpdateAttackPanelBars()
	{
	}

	public void DrawAttackPanelManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		for (int i = 0; i < uibars.Length; i++)
		{
			uibars[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet, SkipDrawFrame);
			BaseUnituibars[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet, SkipDrawFrame: true);
			if (DrawText)
			{
				TextFunctions.DrawJustifiedText(Stats[i], 3f * Sengine.ScreenRationReductionMultiplier.Y, uibars[i].vLocation + Offset, TextColours[i], 1f, AssetContainer.PixelFont, pointspritebatch);
			}
		}
		if (Troops > -1)
		{
			TextFunctions.DrawTextWithDropShadow(Troops.ToString() ?? "", AssetContainer.TextScaleFour * Sengine.UltraWideSreenDownardsMultiplier, Offset + TroopObj.vLocation, TroopObj.GetColour(), TroopObj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
		}
	}
}

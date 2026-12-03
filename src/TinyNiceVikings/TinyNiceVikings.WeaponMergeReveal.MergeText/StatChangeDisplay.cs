using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.TownMenu.Recruitment;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.WeaponMergeReveal.MergeText;

internal class StatChangeDisplay
{
	private StatUIBars_Wpn statbars;

	private StatUIBars_Wpn statbarsOld;

	private bool Active;

	private LerpHandler_Float lerper;

	public StatChangeDisplay(Weapon weapon, Player player, bool MergeWasSuccess, int CurrentUpgradeLevel)
	{
		Active = MergeWasSuccess;
		if (Active && CurrentUpgradeLevel > 0)
		{
			statbars = new StatUIBars_Wpn(weapon, player, ViewType.Forge, CurrentUpgradeLevel, 2f);
			statbarsOld = new StatUIBars_Wpn(weapon, player, ViewType.Forge, CurrentUpgradeLevel - 1, 2f);
			lerper = new LerpHandler_Float();
			lerper.SetLerp(SetStartingSize: true, 512f, 0f, 3f, ForceResetSpeed: true);
			statbars.SetDiff(statbarsOld);
		}
	}

	public void UpdateStatChangeDisplay(float DeltaTime)
	{
		if (Active)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
	}

	public void DrawStatChangeDisplay(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			float num = 824f + lerper.Value;
			float num2 = 200f - lerper.Value;
			float y = 390f;
			float y2 = 460f;
			TextFunctions.DrawJustifiedText(Localization.GetText(2613), AssetContainer.TextScaleFour, new Vector2(num, y), Color.YellowGreen, 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
			statbars.DrawStatUIBars(pointspritebatch, new Vector2(num - 30f, y2));
			TextFunctions.DrawJustifiedText(Localization.GetText(2614), AssetContainer.TextScaleFour, new Vector2(num2, y), StatUIBars_Wpn.textcolor, 1f, AssetContainer.RevisedPixelFont, pointspritebatch);
			statbarsOld.DrawStatUIBars(pointspritebatch, new Vector2(num2 - 30f, y2));
		}
	}
}

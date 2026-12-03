using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment;

internal class StatUIBars_Wpn
{
	private float ScaleMultiplier;

	public UI_Bar[] uibars;

	private bool HasBeenDiscovered;

	internal static float BarLength = 10f;

	private bool Blocked;

	internal static Vector2 OffsetForText;

	internal static Color textcolor;

	internal static float HeightOffsetFromMainIcon = -29f;

	private bool DrawStats;

	private string[] TextStats;

	public StatUIBars_Wpn(Weapon weapontype, Player player, ViewType viewtpe, int LevelOverride = -1, float _ScaleMultiplier = 1f)
	{
		ScaleMultiplier = _ScaleMultiplier;
		bool flag = true;
		textcolor = new Color(ColourData.GreyBrownTextColour.X, ColourData.GreyBrownTextColour.Y, ColourData.GreyBrownTextColour.Z);
		OffsetForText = new Vector2(-30f, 0f) * _ScaleMultiplier;
		if (weapontype < Weapon.BattleAxe)
		{
			Blocked = true;
		}
		else if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapontype].NumberHeldInReserve < 0)
		{
			Blocked = true;
		}
		if (Blocked && menuStateManager.menustate == MenuState.ReturnFromRaid)
		{
			for (int i = 0; i < player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred.Count; i++)
			{
				if (player.inventory.weaponsInventory.WeaponsEarned_ButNotTransferred[i] == (int)weapontype)
				{
					Blocked = false;
				}
			}
		}
		if (Blocked)
		{
			return;
		}
		HasBeenDiscovered = false;
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapontype].NumberHeldInReserve >= 0)
		{
			HasBeenDiscovered = true;
		}
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapontype].NumberHeldInReserve == 0)
		{
			flag = false;
		}
		uibars = new UI_Bar[3];
		for (int j = 0; j < 3; j++)
		{
			uibars[j] = new UI_Bar(SceneData.PixelScale, new Vector2(BarLength * ScaleMultiplier, 5f * ScaleMultiplier), Game1.WHitePixelRect, new Vector2(48f, HeightOffsetFromMainIcon + (float)(j * 18) * ScaleMultiplier));
		}
		if (!Blocked)
		{
			if (LevelOverride == -1)
			{
				LevelOverride = player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapontype].CurrentUpgradeLevel;
			}
			GenericAttackUnit weaponPower = WeaponData.getWeaponPower(weapontype, LevelOverride);
			float num = 1f;
			if (FlagSettings.UseNewRoundingForAttackUnits)
			{
				num = 10f;
			}
			uibars[0].SetFullness(weaponPower.AttackDmg * 5f / (WeaponData.MaximumDamageStrengthForWeapon * num));
			uibars[1].SetFullness(weaponPower.Evade * 5f / (WeaponData.MaximumShieldStrengthForWeapon * num));
			uibars[2].SetFullness(weaponPower.Critical * 5f / (WeaponData.MaximumAccuracyStrengthForWeapon * num));
			TextStats = new string[3];
			float num2 = 10f;
			if (FlagSettings.UseNewRoundingForAttackUnits)
			{
				num2 = 1f;
			}
			TextStats[0] = ((int)(weaponPower.AttackDmg * num2)).ToString() ?? "";
			TextStats[1] = ((int)(weaponPower.Evade * num2)).ToString() ?? "";
			TextStats[2] = ((int)(weaponPower.Critical * num2)).ToString() ?? "";
			DrawStats = true;
			SetUpColours(viewtpe, player.inventory, (int)weapontype);
		}
	}

	public void SetDiff(StatUIBars_Wpn LowerBars)
	{
		if (LowerBars.uibars == null)
		{
			return;
		}
		for (int i = 0; i < LowerBars.uibars.Length; i++)
		{
			if (LowerBars.uibars[i] != null && LowerBars.uibars[i].Fullness < uibars[i].Fullness)
			{
				ColourData.SetGreenBar(uibars[i]);
			}
		}
	}

	public void SetUpColours(ViewType viewtpe, PlayerInventory inventory, int weapontype)
	{
		if (!Blocked)
		{
			bool flag = true;
			if (inventory.weaponsInventory.WeaponInventoryStatus[weapontype].NumberHeldInReserve == 0)
			{
				flag = false;
			}
			if (flag || viewtpe == ViewType.ActiveWeaponsGrid)
			{
				ColourData.SetRedBar(uibars[0]);
				ColourData.SetGreenBar(uibars[1]);
				ColourData.SetOrangeBar(uibars[2]);
			}
			else
			{
				ColourData.SetTanBar(uibars[0]);
				ColourData.SetTanBar(uibars[1]);
				ColourData.SetTanBar(uibars[2]);
			}
		}
	}

	public void UpdateStatUIBars()
	{
		if (Blocked)
		{
		}
	}

	public void DrawStatUIBars(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		StaticDrawUIBars(pointspritebatch, Offset, Blocked, uibars, DrawStats, TextStats, ScaleMultiplier);
	}

	internal static void StaticDrawUIBars(SpriteBatch pointspritebatch, Vector2 Offset, bool Blocked, UI_Bar[] uibars, bool DrawStats, string[] Stats, float _ScaleMultiplier = 1f)
	{
		if (Blocked)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			uibars[i].DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
			string stringToDraw = "ATK";
			switch (i)
			{
			case 1:
				stringToDraw = "EVA";
				break;
			case 2:
				stringToDraw = "CRT";
				break;
			}
			TextFunctions.DrawJustifiedText(stringToDraw, 2f * _ScaleMultiplier, uibars[i].vLocation + OffsetForText + Offset, textcolor, 1f, AssetContainer.PixelFont, pointspritebatch);
			if (DrawStats)
			{
				TextFunctions.DrawJustifiedText(Stats[i], 2f * _ScaleMultiplier, uibars[i].vLocation + Offset, textcolor, 1f, AssetContainer.PixelFont, pointspritebatch);
			}
		}
	}
}

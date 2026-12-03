using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class HerosAndSTuff
{
	private List<BarryItemSet> items;

	private Vector2 DragOffset;

	private float FullHeight_WithSCreenHeightRemoved;

	private LerpHandler_Float lerper;

	public HerosAndSTuff(Player player)
	{
		WeaponGachaListt.CreateWeapons();
		HeroGachaList.CreateHeros();
		RarityDropType raritytype = RarityDropType.Normal;
		HeroGachaList.getHeroFromRareGachaList(RarityDropType.Rare, ref raritytype);
		items = new List<BarryItemSet>();
		items.Add(new BarryItemSet(HeroGachaList.UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2739)));
		for (int i = 0; i < HeroGachaList.UltraRareheroesThatCanBeFoundInTheBlackHandGacha.Count; i++)
		{
			items[items.Count - 1].AddHeroList(HeroGachaList.UltraRareheroesThatCanBeFoundInTheBlackHandGacha[i], player, i);
		}
		items.Add(new BarryItemSet(HeroGachaList.VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2738)));
		for (int j = 0; j < HeroGachaList.VeryRareheroesThatCanBeFoundInTheBlackHandGacha.Count; j++)
		{
			items[items.Count - 1].AddHeroList(HeroGachaList.VeryRareheroesThatCanBeFoundInTheBlackHandGacha[j], player, j);
		}
		items.Add(new BarryItemSet(HeroGachaList.RareheroesThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2737)));
		for (int k = 0; k < HeroGachaList.RareheroesThatCanBeFoundInTheBlackHandGacha.Count; k++)
		{
			items[items.Count - 1].AddHeroList(HeroGachaList.RareheroesThatCanBeFoundInTheBlackHandGacha[k], player, k);
		}
		items.Add(new BarryItemSet(WeaponGachaListt.UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2742)));
		for (int l = 0; l < WeaponGachaListt.UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count; l++)
		{
			items[items.Count - 1].AddWeaponToList(WeaponGachaListt.UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha[l], player, l);
		}
		items.Add(new BarryItemSet(WeaponGachaListt.VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2741)));
		for (int m = 0; m < WeaponGachaListt.VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count; m++)
		{
			items[items.Count - 1].AddWeaponToList(WeaponGachaListt.VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha[m], player, m);
		}
		items.Add(new BarryItemSet(WeaponGachaListt.RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count, Localization.GetText(2740)));
		for (int n = 0; n < WeaponGachaListt.RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count; n++)
		{
			items[items.Count - 1].AddWeaponToList(WeaponGachaListt.RareWeaopnsThatCanBeFoundInTheBlackHandGacha[n], player, n);
		}
		for (int num = 0; num < items.Count; num++)
		{
			FullHeight_WithSCreenHeightRemoved += items[num].Height;
			FullHeight_WithSCreenHeightRemoved += items[num].TextHeight;
		}
		FullHeight_WithSCreenHeightRemoved -= 500f - 50f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f, ForceResetSpeed: true);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 1f, 1f, 3f, ForceResetSpeed: true);
	}

	public void UpdteHerosAndSTuff(Player player, float DeltaTime)
	{
		DragOffset.Y += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.Y, 100f, 0f - FullHeight_WithSCreenHeightRemoved, 0f, DragOffset.Y);
		lerper.UpdateLerpHandler(DeltaTime);
	}

	public void DrawHerosAndSTuff()
	{
		Vector2 vector = new Vector2(0f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		for (int i = 0; i < items.Count; i++)
		{
			items[i].DrawBarryItemSet(vector + DragOffset + new Vector2(lerper.Value * 1024f, 0f));
			vector.Y += items[i].Height;
			vector.Y += items[i].TextHeight;
		}
	}
}

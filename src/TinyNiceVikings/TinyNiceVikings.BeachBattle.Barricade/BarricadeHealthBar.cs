using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeHealthBar
{
	private UI_Bar uibar;

	private string Text;

	private GameObject TextOBJ;

	private Vector2 Position;

	private int MaxHealth;

	public int Health;

	internal static List<int> DamagesForHits;

	private GameObject Block;

	private Vector2 BlockScale;

	private bool Active;

	private int Wave;

	private int ThisTownName;

	public BarricadeHealthBar(Player player, TownName townname, int _Wave)
	{
		Wave = _Wave;
		ThisTownName = (int)townname;
		Active = false;
		DamagesForHits = new List<int>();
		Health = player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[ThisTownName].BarricadeHealthRemaining;
		MaxHealth = BarricadeSmashData.GetDefaultBarricadeSmashCounter(townname, Wave);
		uibar = new UI_Bar(3f, new Vector2(50f, 8f), Game1.WHitePixelRect, Vector2.Zero);
		uibar.SetFullness((float)Health / (float)MaxHealth);
		ColourData.SetGreenBar(uibar);
		BarricadeLifeRemainingCounter.BarricadeHealth = Health;
		TextOBJ = new GameObject();
		TextOBJ.SetAllColours(new Vector3(0.9f, 0.9f, 0.9f));
		TextOBJ.scale = AssetContainer.TextScaleFour;
		TextOBJ.vLocation.Y = 25f;
		Block = new GameObject();
		Block.DrawRect = Game1.WHitePixelRect;
		Block.SetDrawOriginToCentre();
		Block.SetAllColours(ColourData.StandardDarkBGCenter);
		Block.SetAlpha(0.7f);
		BlockScale = new Vector2(165f, 70f);
		TextOBJ.vLocation.Y = 35f;
		Block.vLocation.Y = 15f;
	}

	public void GameSTart()
	{
		Active = true;
	}

	public void HitBarricadeBar(Player player)
	{
		CameraShake.BeginCameraShake(Game1.Rnd, 0.5f, 0.5f);
		if (DamagesForHits.Count > 0)
		{
			player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[ThisTownName].HitBarricade(DamagesForHits[0]);
			Health -= DamagesForHits[0];
			DamagesForHits.RemoveAt(0);
		}
		if (Health < 0)
		{
			Health = 0;
			TextOBJ.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
			uibar.FadeOut(0.2f);
			Block.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		}
		BarricadeLifeRemainingCounter.BarricadeHealth = Health;
		uibar.SetFullness((float)Health / (float)MaxHealth);
		TextOBJ.SetColours(TargetColoursOnly: false, 0.2f, 1f, 0f, 0f, TextOBJ.fTargetRed, TextOBJ.fTargetGreen, TextOBJ.fTargetBlue);
	}

	public void UpdateBarricadeHealthBar(float DeltaTime)
	{
		if (Active)
		{
			TextOBJ.UpdateColours(DeltaTime);
			uibar.UpdateColoursForBar(DeltaTime);
			Block.UpdateColours(DeltaTime);
		}
	}

	public void DrawBarricadeHealthBar(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			Position = new Vector2(BarricadeObject.Xpos - 100f, -300f);
			Position = RenderMath.TranslateWorldSpaceToScreenSpace(Position);
			Block.Draw(pointspritebatch, AssetContainer.SpriteSheet, Position, BlockScale);
			uibar.DrawUI_Bar(pointspritebatch, Position, AssetContainer.SpriteSheet);
			TextFunctions.DrawJustifiedText(Health + "/" + MaxHealth, TextOBJ.scale, TextOBJ.vLocation + Position, TextOBJ.GetColour(), TextOBJ.fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		}
	}
}

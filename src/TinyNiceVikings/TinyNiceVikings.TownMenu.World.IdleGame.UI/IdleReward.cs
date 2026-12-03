using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.World.IdleGame.UI;

internal class IdleReward : GameObject
{
	private LootType loottype;

	private Texture2D texture;

	private HackSilver hacksilver;

	private string Text;

	private bool DrawHackSil;

	private Vector2 ExtraOffset;

	private float FlipTimer;

	private bool Flipping;

	public IdleReward(Player player)
	{
		loottype = LootType.None;
		hacksilver = new HackSilver(3f);
		Text = "";
		ExtraOffset.X = 45f;
		vLocation = new Vector2(IdleGameUIManager.XPos, 100f);
		SetNewType(player);
		FlipTimer = 0f;
	}

	public void UpdateIdleReward(Player player, float DeltaTime)
	{
		if (loottype != player.idlegamestate.NextLootType)
		{
			if (!Flipping)
			{
				FlipTimer = 10f;
				Flipping = true;
			}
			FlipTimer -= DeltaTime * 2f;
			if (FlipTimer <= 0f)
			{
				SetNewType(player);
			}
		}
		hacksilver.UpdateHackSilver(DeltaTime);
	}

	public void SetNewType(Player player)
	{
		loottype = player.idlegamestate.NextLootType;
		Text = "GET " + player.idlegamestate.NextReward;
		if (loottype != LootType.Wool_HackSilverInIdleGame)
		{
			DrawHackSil = false;
			texture = AssetContainer.UISheet;
			DrawRect = GashaponData.GetDrawRectForGashapon(loottype);
			SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
			Text = Text + " " + LootTypes.GetLootTypeToString(loottype);
			scale = 2f;
		}
		else
		{
			DrawHackSil = true;
			Text += " HACKSILVER";
			hacksilver.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
		}
	}

	public void DrawIdleReward(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		bool flag = true;
		if (Flipping)
		{
			int num = (int)(FlipTimer * 10f);
			if (num % 10 > 7)
			{
				flag = false;
			}
		}
		if (flag)
		{
			scale = 2f;
			if (DrawHackSil)
			{
				hacksilver.DrawHackSilver(pointspritebatch, Offset + vLocation);
			}
			else
			{
				Draw(pointspritebatch, texture, Offset);
			}
			TextFunctions.DrawTextWithDropShadow(Text, AssetContainer.TextBoxTextSize, Offset + vLocation + ExtraOffset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: true, RightJustified: false);
		}
	}
}

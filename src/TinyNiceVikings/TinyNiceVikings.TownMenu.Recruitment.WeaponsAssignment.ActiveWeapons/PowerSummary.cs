using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

internal class PowerSummary : GameObject
{
	private CremeHoleFiller holefiller;

	private PowerSummaryUIBars powerUiBars;

	internal static Vector2 HeightForPowerBars;

	public PowerSummary(float ParentScale, Player player)
	{
		SetUpPowerBarPositions();
		vLocation = new Vector2(0f, 61f);
		DrawRect = new Rectangle(863, 778, 73, 176);
		vLocation.Y += DrawRect.Height;
		vLocation *= ParentScale;
		DrawOrigin.Y = DrawRect.Height;
		scale = ParentScale;
		holefiller = new CremeHoleFiller(ParentScale);
		player.playerarmy.VallidateArmy(player);
		powerUiBars = new PowerSummaryUIBars(player.playerarmy.armyinBoat);
	}

	internal static void SetUpPowerBarPositions()
	{
		HeightForPowerBars.Y = Sengine.ReferenceScreenRes.Y - SceneData.PixelScale * SceneData.FloorHeight;
		HeightForPowerBars.Y -= 157f * SceneData.PixelScale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
		HeightForPowerBars.X = 41f * SceneData.PixelScale;
	}

	public void NewWeaponAssigned(Player player)
	{
		powerUiBars.NewWeaponAssignemntMade(player);
	}

	public void UpdatePowerSummary(float DeltaTime)
	{
		powerUiBars.UpdatePowerSummaryUIBars();
	}

	public void PreDrawPowerSummary(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		holefiller.DrawCremeHoleFiller(pointspritebatch, vLocation + Offset);
	}

	public void DrawPowerSummary(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(scale, scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier), fAlpha);
		powerUiBars.DrawPowerSummaryUIBars(pointspritebatch, Offset + HeightForPowerBars);
	}
}

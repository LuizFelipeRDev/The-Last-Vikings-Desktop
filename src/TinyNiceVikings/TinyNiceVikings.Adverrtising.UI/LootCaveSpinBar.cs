using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen.Generic;

namespace TinyNiceVikings.Adverrtising.UI;

/// <summary>
/// Top-of-screen bar shown in the Loot Cave. It reuses the stamina bar
/// segments: one segment per stored spin, up to twelve.
/// </summary>
internal class LootCaveSpinBar
{
	private const float SegmentWidth = 10f;

	private const float LabelPadding = 6f;

	private const float EndCapWidth = 12f;

	private readonly Vector2 Centre;

	private readonly int Capacity;

	private StaminaFrame frame;

	private GameObject labelObject;

	private string labelText = "";

	private int shownSpins = -1;

	public LootCaveSpinBar(Vector2 centre)
	{
		Centre = centre;
		Capacity = TunnelOfTimeDesktopRules.MaxChargedSpins;
		labelObject = new GameObject();
		labelObject.scale = AssetContainer.TextScaleFour;
		labelObject.SetAllColours(ColourData.GoldTextColour);
	}

	public void Update(float deltaTime, Player player)
	{
		if (player == null)
		{
			return;
		}
		int spins = System.Math.Clamp(player.stats.LootCaveChargedSpins, 0, Capacity);
		if (spins != shownSpins)
		{
			shownSpins = spins;
			Rebuild(spins);
		}
		if (frame != null)
		{
			frame.UpdateStaminaFrame(deltaTime);
		}
	}

	public void Draw(SpriteBatch pointspritebatch)
	{
		if (frame == null)
		{
			return;
		}
		float barVisualWidth = Capacity * SegmentWidth + 6f + EndCapWidth;
		float labelWidth = SpringFontUtil.MeasureString(labelText, AssetContainer.PixelFont).X * labelObject.scale;
		float groupWidth = labelWidth + LabelPadding + barVisualWidth;
		// Centre the text-plus-bar group on Centre.X, matching StaminaBar.
		Vector2 barCentre = new Vector2(Centre.X + groupWidth * 0.5f - barVisualWidth * 0.5f, Centre.Y);
		Vector2 labelLocation = new Vector2(Centre.X - groupWidth * 0.5f, Centre.Y - 10f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		frame.DrawStaminaFrame(pointspritebatch, barCentre, 1f);
		TextFunctions.DrawTextWithDropShadow(labelText, labelObject.scale, labelLocation, labelObject.GetColour(), labelObject.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}

	private void Rebuild(int spins)
	{
		float barWidth = Capacity * SegmentWidth + 6f;
		frame = new StaminaFrame((int)barWidth, Capacity, spins, SegmentWidth, 0);
		labelText = "SPINS: " + spins + "/" + Capacity;
		if (spins <= 0)
		{
			frame.SetDisabled();
			labelObject.SetAllColours(ColourData.MainRed);
		}
		else
		{
			labelObject.SetAllColours(ColourData.GoldTextColour);
		}
	}
}

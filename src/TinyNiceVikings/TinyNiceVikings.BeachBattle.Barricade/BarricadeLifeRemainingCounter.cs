using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeLifeRemainingCounter : GameObject
{
	public int NumberOfLivesLeftOnBarricade;

	internal static int BarricadeHealth;

	private GameObject Frame;

	public BarricadeLifeRemainingCounter(Player player, TownName townname, int Wave)
	{
		Frame = new GameObject();
		Frame.DrawRect = new Rectangle(385, 173, 29, 29);
		Frame.scale = 3f;
		Frame.SetDrawOriginToCentre();
		SetAllColours(ColourData.GoldTextColour);
		vLocation = new Vector2(BarricadeObject.Xpos, -400f);
		NumberOfLivesLeftOnBarricade = player.trophy_andworldprogress.trophiesandprogress_FullWave[Wave].relicstatuses[(int)townname].BarricadeHealthRemaining;
		BarricadeHealth = NumberOfLivesLeftOnBarricade;
		Frame.SetAlpha(0.5f);
	}

	public void HitBarricade()
	{
		NumberOfLivesLeftOnBarricade--;
		if (!FlagSettings.UsenewTapBarricadeMode)
		{
			BarricadeHealth = NumberOfLivesLeftOnBarricade;
		}
		CameraShake.BeginCameraShake(Game1.Rnd, 0.5f, 0.5f);
		Frame.SetColours(TargetColoursOnly: false, 0.5f, 1f, 0f, 0f, 1f, 1f, 1f);
	}

	public void UpdateNumerOfLivesLeftOnBarricade(float DeltaTime)
	{
		Frame.UpdateColours(DeltaTime);
	}

	public void DrawNumerOfLivesLeftOnBarricade(SpriteBatch pointspritebatch)
	{
		if (NumberOfLivesLeftOnBarricade > 0)
		{
			Frame.scale = 3f;
			vLocation = new Vector2(BarricadeObject.Xpos - 100f, -300f);
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(vLocation);
			Frame.Draw(pointspritebatch, AssetContainer.UISheet, vector);
			TextFunctions.DrawJustifiedText(NumberOfLivesLeftOnBarricade.ToString() ?? "", AssetContainer.TextScaleSix, vector, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true);
		}
	}
}

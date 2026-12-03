using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.HeroSpecials.TeleportEffect;

internal class TeleportLogoManager : GameObject
{
	private string Name;

	public bool IsComplete;

	private CrashLerper crashlerper;

	private float Timer;

	public TeleportLogoManager()
	{
		IsComplete = false;
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
		scale = 7f;
		Name = "WARP TO NEAREST TOWN";
		SetAllColours(ColourData.HeroSpecialPurpleTextColour.X, ColourData.HeroSpecialPurpleTextColour.Y, ColourData.HeroSpecialPurpleTextColour.Z);
		crashlerper = new CrashLerper();
		crashlerper.SetCrashLerper();
	}

	public void UpdateTeleportLogoManager(float DeltaTIme)
	{
		Timer += DeltaTIme;
		if (Timer > 0.6f)
		{
			crashlerper.UpdateCrashLerper(DeltaTIme);
			if (crashlerper.CurrentValue == crashlerper.TargetValue && Timer > 2.2f)
			{
				if (crashlerper.TargetValue != 2f)
				{
					crashlerper.SetCrashLerper(SetStartingPosition: true, 50f, 1f, 2f);
				}
				else if (crashlerper.TargetValue == crashlerper.CurrentValue)
				{
					IsComplete = true;
				}
			}
		}
		AlphaCycle(0.1f, 1f, 0.5f);
		UpdateColours(DeltaTIme);
	}

	public void DrawTeleportLogoManager(SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Name, scale, vLocation + new Vector2(1024f - crashlerper.CurrentValue * 1024f, 0f), GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}

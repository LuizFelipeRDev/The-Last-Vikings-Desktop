using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD.AttackPanel;

internal class AllyDisplay : GameObject
{
	private LerpHandler_Float lerper;

	private bool Active;

	private GameObject allynameobj;

	private string AllyName;

	public AllyDisplay(Player player)
	{
		if (player.playerpvpinfo.HasAlly)
		{
			vLocation.Y = 400f;
			vLocation.X = 100f;
			Active = true;
			lerper = new LerpHandler_Float();
			lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
			DrawRect = new Rectangle(129, 636, 46, 13);
			scale = 2f;
			SetDrawOriginToCentre();
			allynameobj = new GameObject();
			allynameobj.scale = AssetContainer.TextScaleFour;
			allynameobj.SetAllColours(ColourData.MainGreen);
			AllyName = player.playerpvpinfo.AllyName;
			AllyName = TextFunctions.TrimString(200f, AllyName, AssetContainer.PixelFont, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction: true, out var WasTrimmed);
			if (WasTrimmed)
			{
				AllyName += "-";
			}
		}
	}

	public void UpdateAllyDisplay(float DeltaTime)
	{
		if (Active)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			allynameobj.AlphaCycle(0.3f, 1f, 0.5f);
			allynameobj.UpdateColours(DeltaTime);
		}
	}

	public void DrawAllyDisplay(SpriteBatch pointspritebatch, Vector2 ExtraOffset)
	{
		if (Active)
		{
			vLocation.Y = 40f;
			vLocation.X = 70f;
			Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(lerper.Value, 0f) + ExtraOffset);
			TextFunctions.DrawTextWithDropShadow(AllyName, allynameobj.scale, vLocation + new Vector2(lerper.Value + 60f, -16f) + ExtraOffset, allynameobj.GetColour(), allynameobj.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, RightJustified: false);
		}
	}
}

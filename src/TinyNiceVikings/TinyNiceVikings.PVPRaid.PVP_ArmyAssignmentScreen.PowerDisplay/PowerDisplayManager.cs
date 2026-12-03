using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.PowerDisplay;

internal class PowerDisplayManager
{
	private ArmyPowerDisplayBars recruitmentdisplay;

	private GameObject TextThing;

	private GameObject BGBox;

	private Vector2 Vscale;

	private LerpHandler_Float lerper;

	public Vector2 ExitOffset;

	private Vector2 RecruitPos;

	private string Heading;

	private string AllyName;

	private float AllynameScale;

	private bool IsAlly;

	private float LongestBarOverride;

	public PowerDisplayManager(Player player, int MaxSeats, int BuiltSeats, bool _IsAlly = false, float LargestBar = -1f, bool IsBoatArmy = false)
	{
		LongestBarOverride = LargestBar;
		IsAlly = _IsAlly;
		Heading = Localization.GetText(1413);
		recruitmentdisplay = new ArmyPowerDisplayBars(player, MaxSeats, BuiltSeats, _IsAlly, LongestBarOverride, IsBoatArmy);
		TextThing = new GameObject();
		TextThing.scale = AssetContainer.TextScaleFour;
		TextThing.vLocation = new Vector2(120f, 170f);
		TextThing.SetAllColours(ColourData.GoldTextColour);
		BGBox = new GameObject();
		BGBox.vLocation = new Vector2(120f, 200f);
		BGBox.SetAllColours(13f / 85f, 9f / 85f, 0.07450981f);
		BGBox.DrawRect = Game1.WHitePixelRect;
		BGBox.SetDrawOriginToCentre();
		Vscale = new Vector2(240f, 120f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		lerper = new LerpHandler_Float();
		RecruitPos = new Vector2(120f, 200f);
		if (IsAlly)
		{
			Heading = Localization.GetText(1414);
			BGBox.vLocation.X = 1024f - BGBox.vLocation.X;
			TextThing.vLocation.X = 1024f - TextThing.vLocation.X;
			RecruitPos.X = 1024f - RecruitPos.X;
			Vscale.Y += 30f;
			BGBox.vLocation.Y -= 15f;
			AllyName = player.playerpvpinfo.AllyName;
			AllyName = TextFunctions.TrimString(70f, AllyName, AssetContainer.PixelFont, IfTrimRemoveOneExtraCharacterSoYouCanAddADashOrSomethingOutsideOfThisFunction: true, out var WasTrimmed);
			if (WasTrimmed)
			{
				AllyName += "-";
			}
			AllynameScale = AssetContainer.TextBoxTextSize;
		}
	}

	public void LerpOn(bool LerpOn = true)
	{
		if (LerpOn)
		{
			lerper.SetLerp(SetStartingSize: true, -1024f, 0f, 3f);
		}
		else
		{
			lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
		}
	}

	public void SetUpPoeerDisplaybars()
	{
		recruitmentdisplay.UpdateArmyPowerDisplayBars();
	}

	public void UpdatePowerDisplayManager(float DeltaTime, bool PlayerChangedAssignenet, Player player, int MaxSeats, int BuiltSeats, bool IsBoatArmy)
	{
		if (PlayerChangedAssignenet)
		{
			recruitmentdisplay = new ArmyPowerDisplayBars(player, MaxSeats, BuiltSeats, IsAlly, LongestBarOverride, IsBoatArmy);
		}
		recruitmentdisplay.UpdateArmyPowerDisplayBars();
		lerper.UpdateLerpHandler(DeltaTime);
		ExitOffset = new Vector2(lerper.Value, 0f);
	}

	public void UpdateAllyPowerBars(float DeltaTime)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		ExitOffset = new Vector2(lerper.Value, 0f);
	}

	public void Exit()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, -1024f, 3f);
	}

	public void DrawPowerDisplayBars(SpriteBatch pointspritebatch)
	{
		BGBox.Draw(pointspritebatch, AssetContainer.SpriteSheet, ExitOffset, Vscale);
		if (IsAlly)
		{
			TextFunctions.DrawJustifiedText(AllyName, AllynameScale, TextThing.vLocation + ExitOffset + new Vector2(0f, -40f), TextThing.GetColour(), TextThing.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		}
		TextFunctions.DrawJustifiedText(Heading, AssetContainer.TextScaleFour, TextThing.vLocation + ExitOffset, TextThing.GetColour(), TextThing.fAlpha, AssetContainer.PixelFont, pointspritebatch);
		recruitmentdisplay.DrawArmyPowerDisplayBars(pointspritebatch, RecruitPos + ExitOffset);
	}
}

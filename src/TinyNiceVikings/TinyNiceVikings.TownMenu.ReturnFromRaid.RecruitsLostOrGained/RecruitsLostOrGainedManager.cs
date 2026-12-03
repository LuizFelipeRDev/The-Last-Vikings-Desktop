using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.RecruitsLostOrGained;

internal class RecruitsLostOrGainedManager
{
	public Vector2 Offset;

	private LerpHandler_Float lerper;

	private bool Exiting;

	private WavesFrame frame;

	private RecruitsHeading mainHeadingmanager;

	public RecruitsLostOrGainedManager(Player player)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		Exiting = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			RaidCharacterManager.RecruitGachaCount = 0;
			if ((player.livestats.WasNemesisLoss || player.livestats.WasPVPLoss) && !player.livestats.WasPVPDraw)
			{
				RaidCharacterManager.ArmyUnitsAlive = 0;
				RaidCharacterManager.ArmyUnitsAtStartOfBattle = PVPBattleBoatArmyManager.TotalStandardVikingsUsedInPlaerArmy;
			}
			else
			{
				RaidCharacterManager.ArmyUnitsAlive = RaidCharacterManager.ArmyUnitsAtStartOfBattle;
			}
		}
		else if (!Game1.IsPlayingLandBattle && RaidCharacterManager.ArmyUnitsAlive <= 0)
		{
			RaidCharacterManager.ArmyUnitsAlive++;
		}
		frame = new WavesFrame(RETURNFROMRAID_STATE.Frame_Recruits, player);
		mainHeadingmanager = new RecruitsHeading(player);
	}

	public bool UpdateRecruitsLostOrGainedManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		mainHeadingmanager.UpdateRecruitsHeading(DeltaTime);
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		frame.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, Offset, DeltaTime, ref PressedPlayLandBattle);
		if ((PressedBack || PressedPlay) && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1200f, 3f);
			RaidCharacterManager.RecruitGachaCount = 0;
		}
		if (Exiting && lerper.Value > 768f)
		{
			result = true;
		}
		return result;
	}

	public void DrawRecruitsLostOrGainedManager(SpriteBatch pointspritebatch)
	{
		frame.PreDrawWavesFrame(pointspritebatch, Offset);
		mainHeadingmanager.DrawRecruitsHeading(pointspritebatch, Offset);
		frame.DrawWavesFrame(pointspritebatch, Offset);
	}
}

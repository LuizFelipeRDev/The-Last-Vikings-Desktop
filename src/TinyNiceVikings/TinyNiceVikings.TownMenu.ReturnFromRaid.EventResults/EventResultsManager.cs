using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.MapViewer;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;

internal class EventResultsManager
{
	public Vector2 Offset;

	private LerpHandler_Float lerper;

	private bool Exiting;

	private WavesFrame frame;

	private EventResultsContents eventsresuktscontainer;

	private TimeError timeeror;

	private bool usingTimeError;

	public EventResultsManager(Player player)
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, Sengine.ReferenceScreenRes.Y, 0f, 3f);
		Offset = new Vector2(0f, lerper.Value);
		Exiting = false;
		frame = new WavesFrame(RETURNFROMRAID_STATE.EventsResults, player);
		if (player.livestats.EventScoreNotSavedDueToTimeOutException)
		{
			usingTimeError = true;
			PersistentNetworkManager.GetEvent = true;
			timeeror = new TimeError();
		}
		else
		{
			eventsresuktscontainer = new EventResultsContents(player);
		}
	}

	public bool UpdateEventResultsManager(float DeltaTime, Player player)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		Offset = new Vector2(0f, lerper.Value);
		bool PressedPlay = false;
		bool PressedBack = false;
		bool PressedPlayLandBattle = false;
		frame.UpdateWavesFrame(player, ref PressedPlay, ref PressedBack, Offset, DeltaTime, ref PressedPlayLandBattle, SkipUpdatingNonBackButtons: true);
		if (!usingTimeError)
		{
			eventsresuktscontainer.UpdateEventResultsContents(DeltaTime);
		}
		bool flag = false;
		if (PressedBack && !Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: false, 0f, 1200f, 3f);
		}
		if (Exiting && lerper.Value > 768f)
		{
			result = true;
		}
		return result;
	}

	public void DrawEventResultsManager(SpriteBatch pointspritebatch)
	{
		frame.PreDrawWavesFrame(pointspritebatch, Offset);
		if (!usingTimeError)
		{
			eventsresuktscontainer.DrawEventResultsContents(pointspritebatch, Offset);
		}
		else
		{
			timeeror.DrawTimeError(pointspritebatch, Offset);
		}
		frame.DrawWavesFrame(pointspritebatch, Offset);
	}
}

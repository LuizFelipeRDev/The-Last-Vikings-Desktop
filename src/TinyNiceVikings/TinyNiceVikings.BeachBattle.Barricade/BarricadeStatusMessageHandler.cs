using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.BeachBattle.Barricade;

internal class BarricadeStatusMessageHandler
{
	private bool IsDisplayingMessage;

	private DarkeBar darkbar;

	private int PhaseOfIntro;

	private BarricadeStatsMessageContent barricademessage;

	private int BarricadeHealthRemaining;

	private TownName currenttown;

	private int CurrentWave;

	public BarricadeStatusMessageHandler()
	{
		PhaseOfIntro = 0;
		IsDisplayingMessage = false;
		darkbar = new DarkeBar();
		barricademessage = new BarricadeStatsMessageContent();
	}

	public void ActivateDestroyedMessage(int _BarricadeHealthRemaining, TownName _currenttown, int _CurrentWave)
	{
		BarricadeHealthRemaining = _BarricadeHealthRemaining;
		currenttown = _currenttown;
		CurrentWave = _CurrentWave;
		IsDisplayingMessage = true;
	}

	public void ActivateAllAttacksComplete(int _BarricadeHealthRemaining, TownName _currenttown, int _CurrentWave)
	{
		if (!IsDisplayingMessage)
		{
			currenttown = _currenttown;
			CurrentWave = _CurrentWave;
			BarricadeHealthRemaining = _BarricadeHealthRemaining;
			IsDisplayingMessage = true;
		}
	}

	public void UpdateBarricadeStatusMessageHandler(float DeltaTime, Player player)
	{
		if (!IsDisplayingMessage)
		{
			return;
		}
		int phaseOfIntro = PhaseOfIntro;
		if (darkbar.Active)
		{
			darkbar.UpdateDarkeBar(DeltaTime, ref PhaseOfIntro);
			if (!darkbar.Active)
			{
				BarricadeRenderManager.BarricadeAttacksAreComplete = true;
			}
		}
		if (phaseOfIntro != PhaseOfIntro && PhaseOfIntro == 1)
		{
			barricademessage.ActivateMessage(BarricadeHealthRemaining, currenttown, CurrentWave);
		}
		if (barricademessage.UpdateBarricadeStatsMessageContent(DeltaTime, player))
		{
			darkbar.LerpOff(_MultiplySpeed: true);
		}
	}

	public void DrawBarricadeStatusMessageHandler(SpriteBatch pointspritebatch)
	{
		darkbar.DrawDarkeBar(pointspritebatch, Vector2.Zero, ExtraBig: true);
		barricademessage.DrawBarricadeStatsMessageContent(pointspritebatch);
	}
}

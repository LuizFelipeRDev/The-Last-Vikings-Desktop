using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.BarricadeTargetGame;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu.TextBoxBuutons;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class ElementsContainer
{
	private BouncingArrowManager bouncingarrowmanager;

	private AttackSwordsManager attackswords;

	private Relic relic;

	private TextHandler texthandler;

	private TownAttackIconStarManager starmanager;

	public bool IsBlockedForTutorial;

	private bool UsingSpinnyTarget;

	private TargetRenderableObject targetrenderableobject;

	public bool UsingTackerIcon;

	private BarricadeHint barricadehint;

	public bool Usingbarricadehint;

	private static TapReminder tapreminder;

	private static bool HasUpdatedTapReminder = false;

	public ElementsContainer()
	{
		UsingTackerIcon = false;
		if (StaticElementsStuff.trackerhint == null)
		{
			StaticElementsStuff.trackerhint = new TreasureTrackerHint();
			tapreminder = new TapReminder();
		}
		bouncingarrowmanager = new BouncingArrowManager();
		attackswords = new AttackSwordsManager();
		starmanager = new TownAttackIconStarManager();
		relic = new Relic();
		texthandler = new TextHandler();
		Usingbarricadehint = false;
		barricadehint = new BarricadeHint();
		IsBlockedForTutorial = false;
	}

	public void SetUp(TownName townname, bool HasBeenEarned, Player player)
	{
		if (!player.checkInSystem.TreasureTrackerHasBeenClaimedToday && WaveWrapManager.CurrentWave == player.checkInSystem.WaveOfTresureTracks && townname == (TownName)player.checkInSystem.LocationOfTreasureTracker)
		{
			UsingTackerIcon = true;
		}
		else
		{
			UsingTackerIcon = false;
		}
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave.Count < WaveWrapManager.CurrentWave + 1)
		{
			player.trophy_andworldprogress.AddWaves(WaveWrapManager.CurrentWave);
		}
		if (player.trophy_andworldprogress.trophiesandprogress_FullWave[WaveWrapManager.CurrentWave].relicstatuses[(int)townname].BarricadeHealthRemaining > 0)
		{
			Usingbarricadehint = true;
		}
		else
		{
			Usingbarricadehint = false;
		}
		if (GameTutorialChecker.GameTutorialState == GameTutorialState.TeachSkipFirstCheckPoint && townname == TownName.England1)
		{
			IsBlockedForTutorial = true;
		}
		else
		{
			IsBlockedForTutorial = false;
		}
		relic.SetUp(townname, HasBeenEarned, IsBlockedForTutorial, UsingTackerIcon, Usingbarricadehint);
		attackswords.Activate(HasBeenEarned, Usingbarricadehint, UsingTackerIcon);
		starmanager.SetUp(townname, player);
		bouncingarrowmanager.Activate();
		texthandler.SetUpNewTextHandler(townname, starmanager.ActiveStars, IsBlockedForTutorial, HasBeenEarned, Usingbarricadehint, UsingTackerIcon);
		UsingSpinnyTarget = false;
		if ((!HasBeenEarned || Usingbarricadehint) && !IsBlockedForTutorial)
		{
			targetrenderableobject = new TargetRenderableObject();
			targetrenderableobject.SetForOcean(Usingbarricadehint);
			UsingSpinnyTarget = true;
		}
	}

	public void UpdateElementsContainer(float DeltaTime, bool HasBeenEarned)
	{
		bouncingarrowmanager.UpdateBouncingArrowManager(DeltaTime);
		attackswords.UpdateAttackSwordsManager(DeltaTime);
		starmanager.UpdateTownAttackIconStarManager(DeltaTime);
		if (UsingSpinnyTarget)
		{
			targetrenderableobject.UpdateTargetRenderableObjectForOceanRaid(DeltaTime);
		}
		relic.UpdateRelic(DeltaTime, HasBeenEarned);
		if (!HasUpdatedTapReminder)
		{
			HasUpdatedTapReminder = true;
			tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Vector2.Zero);
		}
	}

	public void DrawElementsContainer(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha, float AlphaCycle)
	{
		bouncingarrowmanager.DrawBouncingArrowManager(pointspritebatch, CenterOfBox, BoxAlpha);
		if (!IsBlockedForTutorial)
		{
			attackswords.DrawAttackSwordsManager(pointspritebatch, CenterOfBox, BoxAlpha, AlphaCycle);
		}
		if (UsingSpinnyTarget)
		{
			targetrenderableobject.DrawTargetRenderableObjectInOCean(pointspritebatch, relic.vLocation + CenterOfBox, BoxAlpha);
		}
		relic.DrawRelic(pointspritebatch, CenterOfBox, BoxAlpha);
		starmanager.DrawTownAttackIconStarManager(pointspritebatch, CenterOfBox, BoxAlpha);
		texthandler.DrawTextHandler(pointspritebatch, CenterOfBox);
		if (UsingTackerIcon)
		{
			StaticElementsStuff.trackerhint.DrawTreasureTrackerHint(pointspritebatch, CenterOfBox);
		}
		if (Usingbarricadehint)
		{
			barricadehint.DrawBarricadeHint(pointspritebatch, CenterOfBox);
		}
		if (TownAttackIcon_O.ForceShowTapDueToCollosus)
		{
			HasUpdatedTapReminder = false;
			tapreminder.Position = CenterOfBox + new Vector2(0f, -50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
			tapreminder.DrawTapReminder(pointspritebatch);
		}
	}
}

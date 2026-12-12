using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Game.World;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TownAttackIcon_O : GameObject
{
	public TownName townname;

	public Vector2 TownX;

	public WhiteLine whiteline;

	private Vector2 Height;

	private bool Deactivating;

	private bool HasBeenEarned;

	private ElementsContainer elementscontainer;

	public bool CheckedColosus;

	internal static TownName LatestTownToSpawnFromTownIcons;

	private bool BlockThisIcon;

	internal static bool ForceShowTapDueToCollosus = false;

	public TownAttackIcon_O()
	{
		elementscontainer = new ElementsContainer();
		DrawRect = new Rectangle(0, 108, 99, 101);
		bActive = false;
		whiteline = new WhiteLine();
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		Deactivating = false;
		Height = new Vector2(0f, -100f);
		Height.Y -= (float)DrawRect.Height * scale * 0.5f;
		CheckedColosus = false;
	}

	public void SetNewAttackIconc(TownName _townname, Player player)
	{
		BlockThisIcon = false;
		if (_townname == TownAttackIconSpawnManager.BlockedTown)
		{
			BlockThisIcon = true;
			TownAttackIconSpawnManager.BlockedTown = TownName.None;
		}
		townname = _townname;
		elementscontainer.SetUp(townname, HasBeenEarned, player);
		CheckedColosus = false;
	}

	public bool TryToSpawn(TownName _townname, Player player)
	{
		bool result = false;
		if (!bActive)
		{
			HasBeenEarned = player.trophy_andworldprogress.HasThisThisCityComplete(RouteSelectionManager.currentlyselectedRoute, _townname, WaveWrapManager.CurrentWave);
			Deactivating = false;
			result = true;
			TownX.X = WorldLayoutData.GetTownLocation((int)_townname);
			TownX.Y = -100f;
			SetZDepth(WorldData.ClosestVillageLineZDepthMax);
			bActive = true;
			townname = _townname;
			BlockThisIcon = false;
			if (townname == TownAttackIconSpawnManager.BlockedTown)
			{
				BlockThisIcon = true;
				TownAttackIconSpawnManager.BlockedTown = TownName.None;
			}
			LatestTownToSpawnFromTownIcons = townname;
			elementscontainer.SetUp(townname, HasBeenEarned, player);
			CheckedColosus = false;
			if (HasBeenEarned && !elementscontainer.UsingTackerIcon && !elementscontainer.Usingbarricadehint)
			{
				SetAllColours(0.6f, 0.6f, 0.6f);
				SetAlpha(0.7f);
			}
			else
			{
				SetAlpha(1f);
				SetAllColours(1f, 1f, 1f);
			}
		}
		return result;
	}

	public bool UpdateTownAttackIcon(float DeltaTime, out bool ZoomOutNow, TouchInput touchinput, out bool PlayerTappedIcon, bool GameIsOver, Player player)
	{
		ZoomOutNow = false;
		PlayerTappedIcon = false;
		bool result = false;
		if (bActive)
		{
			if ((GameTutorialChecker.GameTutorialState == GameTutorialState.SelectFirstPortToBattle || GameTutorialChecker.GameTutorialState == GameTutorialState.TeachSkipFirstCheckPoint) && fAlpha != 1f)
			{
				SetAlpha(AlphaTargetOnly: false, 1f, 1f, 1f);
			}
			elementscontainer.UpdateElementsContainer(DeltaTime, HasBeenEarned);
			vLocation = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(TownX, ZDepth_Inverted, XOnly: true);
			if (vLocation.X < 900f && !whiteline.bActive && !GameIsOver)
			{
				elementscontainer.SetUp(townname, HasBeenEarned, player);
				whiteline.ActivateIcon();
				EnemyProjectilesWaveData.NewTownHasSpawned(townname);
				ZoomOutNow = true;
				SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
			}
			if (vLocation.X < 150f && !Deactivating)
			{
				Deactivate();
			}
			if (whiteline.bActive)
			{
				if (touchinput.MultiTouchTapArray[0].X >= 0f)
				{
					PlayerTappedIcon = MathStuff.CheckPointCollision(CollisionFromCentre: true, vLocation + Height, scale, DrawRect.Width, (float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.MultiTouchTapArray[0]);
					if (elementscontainer.IsBlockedForTutorial)
					{
						PlayerTappedIcon = false;
					}
					BeachBattleManager.townnameUnderAttack = townname;
					if (BlockThisIcon)
					{
						PlayerTappedIcon = false;
					}
				}
				whiteline.UpdateWhiteLine(DeltaTime);
				if (whiteline.IsFullyExtended)
				{
					UpdateColours(DeltaTime);
				}
				bActive = whiteline.bActive;
				if (!bActive)
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal bool CanBeEnteredWithKeyboard()
	{
		return bActive
			&& whiteline.bActive
			&& !BlockThisIcon
			&& !elementscontainer.IsBlockedForTutorial
			&& vLocation.X > 0f
			&& vLocation.X < 900f;
	}

	internal void EnterTownWithKeyboard()
	{
		BeachBattleManager.townnameUnderAttack = townname;
	}

	public void Deactivate()
	{
		Deactivating = true;
		whiteline.Deactivate();
		SetAlpha(AlphaTargetOnly: true, 0.3f, 1f, 0f);
	}

	public void DrawTownAttackIcon(SpriteBatch pointspritebatch, float AlphaCycle)
	{
		if (whiteline.bActive && !BlockThisIcon)
		{
			whiteline.DrawWhiteLine(pointspritebatch, vLocation);
			Draw(pointspritebatch, AssetContainer.UISheet, Height);
			elementscontainer.DrawElementsContainer(pointspritebatch, vLocation + Height, fAlpha, AlphaCycle);
		}
	}
}

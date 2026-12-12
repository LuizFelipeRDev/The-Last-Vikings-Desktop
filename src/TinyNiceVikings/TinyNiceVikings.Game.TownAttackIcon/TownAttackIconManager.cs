using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Pets;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TownAttackIconManager
{
	private float DeltaTimeGhost;

	private List<TownAttackIcon_O> townattackicons;

	private TownAttackIconSpawnManager spawnmanager;

	private bool GameWasOverLastFrame;

	private GameObject AlphaCycle;

	private bool DrawHand;

	internal static bool SaviourForceTownSelectNow;

	private static TutorialHandForAttachIcon handicon;

	private bool Active;

	public TownAttackIconManager()
	{
		SaviourForceTownSelectNow = false;
		Active = true;
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			Active = false;
		}
		DrawHand = false;
		if (handicon == null)
		{
			handicon = new TutorialHandForAttachIcon();
		}
		AlphaCycle = new GameObject();
		spawnmanager = new TownAttackIconSpawnManager();
		townattackicons = new List<TownAttackIcon_O>();
		for (int i = 0; i < 3; i++)
		{
			TownAttackIcon_O item = new TownAttackIcon_O();
			townattackicons.Add(item);
		}
	}

	public void DoNewWave()
	{
		spawnmanager.DoNewWave();
	}

	public bool UpdateTownAttackManager(float DeltaTime, RevisedCameraManager gamecameramanager, Player player, bool GameIsOver)
	{
		bool result = false;
		if (Active)
		{
			if (GameTutorialChecker.GameTutorialState == GameTutorialState.SelectFirstPortToBattle || GameTutorialChecker.GameTutorialState == GameTutorialState.TeachSkipFirstCheckPoint)
			{
				if (DeltaTime == 0f)
				{
					DeltaTime = DeltaTimeGhost;
					DrawHand = true;
					handicon.UpdateTutorialHandForAttachIcon(DeltaTime);
				}
			}
			else
			{
				DeltaTimeGhost = DeltaTime;
				DrawHand = false;
			}
			if (SaviourForceTownSelectNow)
			{
				handicon.UpdateTutorialHandForAttachIcon(DeltaTime);
			}
			TownName townName = spawnmanager.UpdateTownAttackIconSpawnManager();
			if (!GameWasOverLastFrame && GameIsOver)
			{
				for (int i = 0; i < townattackicons.Count; i++)
				{
					townattackicons[i].Deactivate();
				}
			}
			GameWasOverLastFrame = GameIsOver;
			if (!GameIsOver)
			{
				AlphaCycle.AlphaCycle(0.1f, 1f, 0.3f);
				AlphaCycle.UpdateColours(DeltaTime);
				if (townName != TownName.None)
				{
					int num = RouteSelectionManager.GetIndexForTown();
					if (num > 0 && FlagSettings.SkipBackToEarlierLevelFromCheckPoint)
					{
						num--;
					}
					if (RouteSelectionManager.SkipThisIconFromSpawning && (int)townName <= num)
					{
						for (int j = 0; j < townattackicons.Count; j++)
						{
							townattackicons[j].bActive = false;
						}
					}
					else
					{
						bool flag = false;
						for (int k = 0; k < townattackicons.Count; k++)
						{
							if (!flag)
							{
								flag = townattackicons[k].TryToSpawn(townName, player);
							}
						}
					}
				}
			}
			if (InGamePetManager.SaviourIsActive)
			{
				for (int l = 0; l < townattackicons.Count; l++)
				{
					if (townattackicons[l].bActive && townattackicons[l].whiteline.bActive && townattackicons[l].vLocation.X < 800f && townattackicons[l].vLocation.X > 450f && townattackicons[l].fAlpha >= 0.99f && (townattackicons[l].townname != TownName.England1 || WaveWrapManager.CurrentWave != 0))
					{
						SaviourForceTownSelectNow = true;
						gamecameramanager.ZoomOutForTownIcon();
					}
				}
			}
			for (int m = 0; m < townattackicons.Count; m++)
			{
				if (townattackicons[m].bActive && townattackicons[m].whiteline.bActive && !townattackicons[m].CheckedColosus && townattackicons[m].vLocation.X < 700f && townattackicons[m].fAlpha >= 0.99f)
				{
					townattackicons[m].CheckedColosus = true;
					ColosusManager.CheckColosus(townattackicons[m].townname, WaveWrapManager.CurrentWave);
				}
			}
			bool flag2 = false;
			for (int n = 0; n < townattackicons.Count; n++)
			{
				bool ZoomOutNow;
				bool PlayerTappedIcon;
				bool flag3 = townattackicons[n].UpdateTownAttackIcon(DeltaTime, out ZoomOutNow, player.player.touchinput, out PlayerTappedIcon, GameIsOver, player);
				if (PlayerTappedIcon)
				{
					result = true;
					if (GameTutorialChecker.GameTutorialState == GameTutorialState.SelectFirstPortToBattle)
					{
						player.annalyicsSaveFlags.TappedTownAttackIcon();
					}
				}
				if (ZoomOutNow)
				{
					gamecameramanager.ZoomOutForTownIcon();
				}
				if (flag3)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				for (int num2 = 0; num2 < townattackicons.Count; num2++)
				{
					if (townattackicons[num2].bActive)
					{
						flag2 = false;
					}
				}
			}
			if (flag2)
			{
				gamecameramanager.CancelZoomOutForTownIcon();
			}
			// Keyboard-only sailing: E enters the city that is currently in the
			// clickable area, using the same target as a tap. The icon closest
			// to the centre of the screen is chosen when several are available.
			if (!GameIsOver && PC_KeyState.E_PressedThisFrame)
			{
				TownAttackIcon_O closestIcon = null;
				float closestDistance = float.MaxValue;
				for (int num3 = 0; num3 < townattackicons.Count; num3++)
				{
					if (townattackicons[num3].CanBeEnteredWithKeyboard())
					{
						float distance = Math.Abs(townattackicons[num3].vLocation.X - 512f);
						if (distance < closestDistance)
						{
							closestDistance = distance;
							closestIcon = townattackicons[num3];
						}
					}
				}
				if (closestIcon != null)
				{
					closestIcon.EnterTownWithKeyboard();
					result = true;
					if (GameTutorialChecker.GameTutorialState == GameTutorialState.SelectFirstPortToBattle)
					{
						player.annalyicsSaveFlags.TappedTownAttackIcon();
					}
				}
			}
		}
		return result;
	}

	public void DrawTownAttackManager(SpriteBatch pointspritebatch)
	{
		if (!Active)
		{
			return;
		}
		for (int i = 0; i < townattackicons.Count; i++)
		{
			townattackicons[i].DrawTownAttackIcon(pointspritebatch, AlphaCycle.fAlpha);
			if (SaviourForceTownSelectNow)
			{
				handicon.DrawTutorialHandForAttachIcon(pointspritebatch, townattackicons[i].vLocation);
			}
		}
		if (DrawHand || SaviourForceTownSelectNow)
		{
			handicon.DrawTutorialHandForAttachIcon(pointspritebatch, townattackicons[0].vLocation);
		}
	}
}

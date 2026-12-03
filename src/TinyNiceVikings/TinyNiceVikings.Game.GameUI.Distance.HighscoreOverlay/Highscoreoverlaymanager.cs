using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Game.GameUI.Distance.HighscoreOverlay;

internal class Highscoreoverlaymanager
{
	public bool Active;

	private string CurrentFreindNameToDraw;

	private LerpHandler_Float lerper;

	private float Timer;

	private GameObject TextHandler;

	private bool LerpingOff;

	private List<NamePair> NamesList;

	public Highscoreoverlaymanager()
	{
		TextHandler = new GameObject();
		TextHandler.SetAllColours(ColourData.MainGreen);
		TextHandler.vLocation = new Vector2(512f, 200f);
		TextHandler.scale = 7f;
		TextHandler.fAlpha = 0.8f;
	}

	public void Reset()
	{
		NamesList = new List<NamePair>();
		lerper = new LerpHandler_Float();
	}

	public void ActivateNewBest(string NameOfBeatenPlayer, bool IsPlayer)
	{
		if (Active)
		{
			NamesList.Add(new NamePair(NameOfBeatenPlayer, IsPlayer));
		}
		else
		{
			lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
			Timer = 0f;
			if (IsPlayer)
			{
				CurrentFreindNameToDraw = "NEW BEST!";
			}
			else
			{
				CurrentFreindNameToDraw = NameOfBeatenPlayer + " BEATEN!";
			}
			LerpingOff = false;
		}
		Active = true;
	}

	public void UpdateHighscoreoverlaymanager(float DeltaTime)
	{
		if (!Active)
		{
			return;
		}
		TextHandler.AlphaCycle(0.3f, 1f, 0.5f);
		TextHandler.UpdateColours(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f && !LerpingOff)
		{
			Timer += DeltaTime;
			if (Timer > 1.5f)
			{
				LerpingOff = true;
				lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 4f, ForceResetSpeed: true);
			}
		}
		else if (LerpingOff && lerper.Value < -1000f)
		{
			Active = false;
			if (NamesList.Count > 0)
			{
				ActivateNewBest(NamesList[0].Name, NamesList[0].IsPlayer);
				NamesList.RemoveAt(0);
			}
		}
	}

	public void DrawHighscoreoverlaymanager(SpriteBatch pointspritebatch)
	{
		if (Active)
		{
			TextFunctions.DrawJustifiedText(CurrentFreindNameToDraw, TextHandler.scale, TextHandler.vLocation + new Vector2(lerper.Value, 0f), TextHandler.GetColour(), TextHandler.fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: true, Uppercase: true);
		}
	}
}

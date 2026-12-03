using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatHolder
{
	public Boat Oldboat;

	public Boat Newboat;

	private bool IsSeat;

	private Vector2 BoatLocation;

	private ThrowBoatController boatbouncer;

	private bool StartedBoatThrow;

	public float FadeAlpha;

	private bool CrossFadeBoatsBeingUpdated;

	private BuildIcon buildicon;

	private bool OldBoatIsSailingAway;

	private float OldBoatSailSpeed;

	public BoatHolder(PlayerBoatData botdata, bool IsNewBoat, Player player)
	{
		OldBoatIsSailingAway = false;
		StartedBoatThrow = false;
		Newboat = new Boat(botdata);
		Newboat.BoatPosition = new Vector2(4150f + Newboat.FullBoatLength, 0f);
		Vector2 pos = Newboat.BoatPosition + new Vector2(Newboat.FullBoatLength * -0.5f, -20f);
		if (!IsNewBoat)
		{
			PlayerBoatData playerBoatData = new PlayerBoatData(botdata.ThisBoatType)
			{
				SeatsBuilt = botdata.SeatsBuilt,
				boatdeco = new List<BoatDeco>()
			};
			for (int i = 0; i < botdata.boatdeco.Count - 1; i++)
			{
				playerBoatData.boatdeco.Add(botdata.boatdeco[i]);
			}
			if (playerBoatData.SeatsBuilt > 1)
			{
				playerBoatData.SeatsBuilt--;
			}
			Oldboat = new Boat(playerBoatData);
			IsSeat = true;
			Newboat.SetAlphaForWholeBoat(0f);
			Oldboat.BoatPosition = Newboat.BoatPosition;
		}
		else
		{
			PlayerBoatData playerBoatData = player.boatdatamanager.playerboatdata[(int)(botdata.ThisBoatType - 1)];
			IsSeat = false;
			Oldboat = new Boat(playerBoatData);
			Oldboat.BoatPosition = Newboat.BoatPosition;
			Oldboat.BoatPosition = new Vector2(4150f + Oldboat.FullBoatLength, 0f);
			Oldboat.BoatPosition.Y = 40f;
		}
		BoatLocation = Newboat.BoatPosition;
		boatbouncer = new ThrowBoatController();
		FadeAlpha = 0f;
		CrossFadeBoatsBeingUpdated = false;
		buildicon = new BuildIcon(pos);
	}

	public void SailAway()
	{
		OldBoatIsSailingAway = true;
	}

	public void UpdateBoatHolder(float DeltaTime, bool BoatManIsAtTargetLocation, bool StartFadeNow, bool ThrowBoatNow)
	{
		Newboat.BoatPosition.Y = boatbouncer.UpdatehrowBoatController(DeltaTime, out var XDiff);
		Newboat.BoatPosition.X += XDiff;
		if (IsSeat)
		{
			if (StartFadeNow)
			{
				StartedBoatThrow = true;
				CrossFadeBoatsBeingUpdated = true;
				buildicon.Activate_StartTransition();
			}
			if (ThrowBoatNow)
			{
				boatbouncer.ActivateBounce();
				buildicon.Deactivate();
			}
			if (CrossFadeBoatsBeingUpdated)
			{
				FadeAlpha += DeltaTime * 0.6f;
				if (FadeAlpha > 1f)
				{
					FadeAlpha = 1f;
					CrossFadeBoatsBeingUpdated = false;
				}
				Newboat.SetAlphaForWholeBoat(FadeAlpha);
				Oldboat.SetAlphaForWholeBoat(1f - FadeAlpha);
			}
			Oldboat.BoatPosition = Newboat.BoatPosition;
			buildicon.UpdateIcon(DeltaTime);
		}
		else
		{
			if (OldBoatIsSailingAway)
			{
				Oldboat.BoatPosition.X += OldBoatSailSpeed * DeltaTime;
				OldBoatSailSpeed += DeltaTime * 100f;
			}
			if (ThrowBoatNow)
			{
				boatbouncer.ActivateBounce();
			}
		}
	}

	public void PreDrawBoatHolder(SpriteBatch pointspritebatch)
	{
		if (!IsSeat)
		{
			Newboat.PreDrawBoat(pointspritebatch);
			Newboat.DrawBoat(pointspritebatch);
			Oldboat.PreDrawBoat(pointspritebatch);
		}
	}

	public void DrawBoatHolder(SpriteBatch pointspritebatch)
	{
		if (IsSeat)
		{
			Oldboat.PreDrawBoat(pointspritebatch);
			Oldboat.DrawBoat(pointspritebatch);
			Newboat.PreDrawBoat(pointspritebatch);
			Newboat.DrawBoat(pointspritebatch);
			buildicon.DrawIcon(pointspritebatch);
		}
		else
		{
			Oldboat.DrawBoat(pointspritebatch);
		}
		boatbouncer.DrawBoatBounce(pointspritebatch, Newboat.BoatPosition, Newboat);
	}
}

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class RouteProgressManager
{
	private RouteProgressBGFrame routeBG;

	private Vector2 VerticalDropInOffset;

	private LerpHandler_Float lerper;

	private Vector2 Position;

	private bool LerpHasStarted;

	public ProgressHeader header;

	private BarHolder barholder;

	private bool IsNewBest;

	public bool LerpOnIsComplete;

	private XPBonusBanner xpbonusbanner;

	private bool ShowXPBonus;

	public RouteProgressManager(Player player)
	{
		IsNewBest = false;
		if (player.livestats.CurrentDistainceForRun > player.stats.GetBestDistance_DisplayInt())
		{
			IsNewBest = true;
		}
		routeBG = new RouteProgressBGFrame();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -200f, 0f, 3f);
		LerpHasStarted = false;
		VerticalDropInOffset = new Vector2(0f, lerper.Value);
		Position = new Vector2(512f, 190f);
		barholder = new BarHolder(player, IsNewBest);
		header = new ProgressHeader(IsNewBest, player);
		LerpOnIsComplete = false;
		ShowXPBonus = !player.stats.IsUsingAutoFire;
		if (ShowXPBonus)
		{
			xpbonusbanner = new XPBonusBanner();
		}
	}

	public void UpdateRouteProgressManager(Vector2 Offset, float DeltaTime, XPStateManager xpstatemanager)
	{
		if (!LerpHasStarted)
		{
			if (Math.Abs(Offset.Y) < 1f)
			{
				LerpHasStarted = true;
			}
			return;
		}
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f)
		{
			LerpOnIsComplete = true;
		}
		VerticalDropInOffset = new Vector2(0f, lerper.Value);
		if (LerpOnIsComplete)
		{
			header.UpdateProgressHeader(DeltaTime, xpstatemanager);
		}
		barholder.UpdateBarHolder(DeltaTime, header.Percentage);
	}

	public void DrawRouteProgressManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (LerpHasStarted)
		{
			Offset += VerticalDropInOffset + Position;
			routeBG.DrawRouteProgressBGFrame(pointspritebatch, Offset);
			barholder.DrawBarHolder(pointspritebatch, Offset);
			header.DrawProgressHeader(pointspritebatch, Offset);
			if (ShowXPBonus)
			{
				xpbonusbanner.DrawXPBonusBanner(Offset, pointspritebatch);
			}
		}
	}
}

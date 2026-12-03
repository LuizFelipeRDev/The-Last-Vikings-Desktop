using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat.VideoPortal;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

internal class VideoPortalManager
{
	private Vector2 EntireThingWidth;

	private List<GlowyBits> glowybits;

	private PortalBG portalBG;

	private PortalEdges portalEdges;

	private Vector2 Position;

	private bool IsActive;

	private VideoButtonTextHandler texthandler;

	public VideoPortalManager()
	{
		IsActive = true;
		float parentScale = 2f;
		EntireThingWidth = new Vector2(0f, 1f);
		glowybits = new List<GlowyBits>();
		int num = Game1.Rnd.Next(4, 7);
		for (int i = 0; i < num; i++)
		{
			GlowyBits item = new GlowyBits();
			glowybits.Add(item);
		}
		portalBG = new PortalBG(parentScale);
		portalEdges = new PortalEdges(parentScale);
		Position = new Vector2(612f, 650f);
		texthandler = new VideoButtonTextHandler();
	}

	public bool UpdateVideoPortalManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (IsActive)
		{
			if (EntireThingWidth.X < 1f)
			{
				EntireThingWidth.X += DeltaTime * 4f;
				if (EntireThingWidth.X > 1f)
				{
					EntireThingWidth.X = 1f;
				}
			}
			if (EntireThingWidth.X >= 1f && player.player.touchinput.MultiTouchTapArray[0].X >= 0f && MathStuff.CheckPointCollision(CollisionFromCentre: true, Position, portalBG.scale, portalBG.DrawRect.Width, portalBG.DrawRect.Height, player.player.touchinput.MultiTouchTapArray[0]))
			{
				result = true;
			}
			texthandler.UpdateVideoButtonTextHandler(DeltaTime);
			for (int i = 0; i < glowybits.Count; i++)
			{
				glowybits[i].UpdateGlowyBits(DeltaTime);
			}
			portalBG.UpdatePortalBG(DeltaTime, EntireThingWidth);
			portalEdges.UpdatePortalEdges(DeltaTime, EntireThingWidth);
		}
		return result;
	}

	public void DrawVideoPortalManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			portalBG.DrawPortalBG(pointspritebatch, Position, EntireThingWidth);
			for (int i = 0; i < glowybits.Count; i++)
			{
				glowybits[i].DrawGlowyBits(pointspritebatch, Position, EntireThingWidth);
			}
			portalEdges.DrawPortalEdges(pointspritebatch, Position, EntireThingWidth);
		}
	}
}

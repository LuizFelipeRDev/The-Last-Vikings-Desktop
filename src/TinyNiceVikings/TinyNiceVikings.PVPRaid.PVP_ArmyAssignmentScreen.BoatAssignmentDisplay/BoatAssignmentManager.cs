using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class BoatAssignmentManager
{
	private Boatback boatback;

	private BoatFront boatfront;

	private Vector2 PositionOfBoatFront;

	private Vector2 DragOffset;

	public BoatAssignerPortraitFrame heroframe;

	public bool CanDragLaterally;

	private float DragXMin;

	private float DragXMax;

	private bool CanDrag;

	public bool IsDraggingHorizontally;

	public bool CanDragHorizontally;

	private BoatAssignmentManagerBackFrame bgframe;

	private bool IsForBoat;

	public BoatAssignmentManager(Player player, BoatType boattype, int SetaBuilt, int MaxSeats, bool _IsForBoat)
	{
		IsForBoat = _IsForBoat;
		boatfront = new BoatFront(boattype);
		heroframe = new BoatAssignerPortraitFrame(player, SetaBuilt, MaxSeats, _IsForBoat);
		boatback = new Boatback(boattype);
		PositionOfBoatFront = new Vector2(512f + heroframe.WidthOfIcons * 0.5f, Sengine.ReferenceScreenRes.Y);
		PositionOfBoatFront.Y -= 20f;
		DragOffset = Vector2.Zero;
		DragXMin = 0f;
		DragXMax = 0f;
		IsDraggingHorizontally = false;
		CanDragHorizontally = false;
		bgframe = new BoatAssignmentManagerBackFrame(heroframe.WidthOfIcons);
		if (heroframe.WidthOfIcons > 800f)
		{
			CanDragLaterally = true;
			DragOffset.X = 0f - (heroframe.WidthOfIcons - 800f) * 0.5f;
			DragXMin = DragOffset.X;
			DragXMax = heroframe.WidthOfIcons - 800f;
			CanDrag = true;
			CanDragHorizontally = true;
		}
	}

	public void ResetIcons(Player player, int MaxSeats, int SeatsBuilt)
	{
		heroframe.ResetIcons(player, MaxSeats, SeatsBuilt, IsForBoat);
	}

	public int UpdateBoatAssignmentManager(float DeltaTime, Player player, bool IsDraggingVertically)
	{
		int result = heroframe.UpdateBoatAssignerPortraitFrame(PositionOfBoatFront + DragOffset, player, DeltaTime);
		if (CanDrag)
		{
			if (!IsDraggingVertically && Math.Abs(player.player.touchinput.DragVector.X) > 10f && player.player.touchinput.TouchStartLocation.Y >= 500f)
			{
				IsDraggingHorizontally = true;
			}
			if (IsDraggingHorizontally)
			{
				DragOffset.X += SpringDrag.UpdateSpringyDrag(player.player.touchinput.DragActive, player.player.touchinput.DragVectorThisFrame.X, 100f, DragXMin, DragXMax, DragOffset.X);
			}
			if (!player.player.touchinput.DragActive)
			{
				IsDraggingHorizontally = false;
			}
		}
		return result;
	}

	public void DrawBoatAssignmentManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		bgframe.DrawBoatAssignmentManagerBackFrame(pointspritebatch, PositionOfBoatFront + DragOffset + Offset);
		if (IsForBoat)
		{
			boatfront.DrawBoatFront(pointspritebatch, PositionOfBoatFront + DragOffset + Offset);
		}
		heroframe.DrawBoatAssignerPortraitFrame(PositionOfBoatFront + DragOffset + Offset, pointspritebatch);
		if (IsForBoat)
		{
			boatback.DrawBoatback(pointspritebatch, PositionOfBoatFront + DragOffset + Offset + new Vector2(0f - heroframe.WidthOfIcons, 0f));
		}
	}
}

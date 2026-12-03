using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.HeroSpecials.SweepAttack;

internal class SweepObject
{
	private Boat boat;

	private bool UsingBoat;

	private TYPEOFTHINGToDraw typeofthingtpdraw;

	private AnimatedGameObject StandardItem;

	private float RotationSpeed;

	private bool PostDraw;

	private Vector2 HeightOffset;

	public SweepObject(HEROSKILL heroskill, int Level)
	{
		typeofthingtpdraw = TYPEOFTHINGToDraw.None;
		RotationSpeed = 0f;
		switch (heroskill)
		{
		case HEROSKILL.MerchantSUpport_Barry__SWEEP:
			boat = new Boat(BoatType.BlackHand, 2 + Level * 2);
			typeofthingtpdraw = TYPEOFTHINGToDraw.boat;
			PostDraw = false;
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			StandardItem = new AnimatedGameObject();
			StandardItem.DrawRect = new Rectangle(890, 403, 73, 74);
			StandardItem.scale = SceneData.PixelScale;
			StandardItem.IsAnimating = false;
			typeofthingtpdraw = TYPEOFTHINGToDraw.StandardItem;
			StandardItem.SetDrawOriginToCentre();
			HeightOffset.Y = -100f;
			RotationSpeed = 11f;
			PostDraw = true;
			break;
		}
	}

	public bool UpdateSweepObject(Vector2 positionInWorldSpace, float DeltaTime)
	{
		bool result = false;
		if (typeofthingtpdraw == TYPEOFTHINGToDraw.boat)
		{
			positionInWorldSpace += new Vector2(0f, 100f);
			boat.UpdateBoat(DeltaTime);
			boat.BoatPosition = positionInWorldSpace;
			if (RenderMath.TranslateWorldSpaceToScreenSpace(positionInWorldSpace + new Vector2((0f - boat.FullBoatLength) * boat.boatpieces[0].scale, 0f)).X > 1024f)
			{
				result = true;
			}
		}
		else if (typeofthingtpdraw == TYPEOFTHINGToDraw.StandardItem)
		{
			StandardItem.UpdateAnimation(DeltaTime);
			StandardItem.vLocation = positionInWorldSpace + HeightOffset;
			if (RenderMath.TranslateWorldSpaceToScreenSpace(positionInWorldSpace + new Vector2(-StandardItem.DrawRect.Width * StandardItem.DrawRect.Height, 0f)).X > 1024f)
			{
				result = true;
			}
			StandardItem.Rotation += RotationSpeed * DeltaTime;
		}
		return result;
	}

	public void DrawSweepObject(SpriteBatch pointspritebatch)
	{
		if (!PostDraw)
		{
			if (typeofthingtpdraw == TYPEOFTHINGToDraw.boat)
			{
				boat.PreDrawBoat(pointspritebatch);
				boat.DrawBoat(pointspritebatch);
			}
			else if (typeofthingtpdraw == TYPEOFTHINGToDraw.StandardItem)
			{
				StandardItem.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2);
			}
		}
	}

	public void PostDrawSweepObject(SpriteBatch pointspritebatch)
	{
		if (PostDraw)
		{
			if (typeofthingtpdraw == TYPEOFTHINGToDraw.boat)
			{
				boat.PreDrawBoat(pointspritebatch);
				boat.DrawBoat(pointspritebatch);
			}
			else if (typeofthingtpdraw == TYPEOFTHINGToDraw.StandardItem)
			{
				StandardItem.WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet);
			}
		}
	}
}

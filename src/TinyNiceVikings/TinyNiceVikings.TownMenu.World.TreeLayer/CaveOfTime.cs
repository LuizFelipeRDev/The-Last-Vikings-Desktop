using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using SpringAdvert;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class CaveOfTime : GameObject
{
	private Rectangle BaseRect;

	private GameObject AnimatedCaveBack;

	internal static Vector2 CaveOfTimeLocation;

	internal static Rectangle CaveOfTimeDrawRect = new Rectangle(625, 409, 61, 41);

	private static bool HasCheckForAdvertsAtLeastOnce = false;

	private TapReminder tapreminder;

	public CaveOfTime()
	{
		BaseRect = CaveOfTimeDrawRect;
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -3360f;
		vLocation.Y = 0f;
		SetZDepth(SceneData.ZDepthOfCaveOfTime);
		DrawOrigin.Y = DrawRect.Height;
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref vLocation, GetZDepth());
		CaveOfTimeLocation = vLocation;
		AnimatedCaveBack = new GameObject();
		AnimatedCaveBack.DrawRect = DrawRect;
		AnimatedCaveBack.DrawRect.X = 687;
		AnimatedCaveBack.scale = scale;
		AnimatedCaveBack.DrawOrigin = DrawOrigin;
		AnimatedCaveBack.vLocation = vLocation;
		AnimatedCaveBack.SetZDepth(SceneData.ZDepthOfBarrel);
	}

	internal Rectangle GetFocusScreenRect()
	{
		RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this, out var topLeft, out var bottomRight);
		return new Rectangle((int)topLeft.X, (int)topLeft.Y, (int)(bottomRight.X - topLeft.X), (int)(bottomRight.Y - topLeft.Y));
	}

	public bool CheckForTaps(TouchInput touchinput)
	{
		bool result = false;
		if (!HasCheckForAdvertsAtLeastOnce && !AdvertManager.IsCheckingForAvailableAds())
		{
			HasCheckForAdvertsAtLeastOnce = true;
		}
		if (touchinput.ReleaseTapArray[0].X >= 0f || OptionsManager.ForceActivateTunnelOfTume)
		{
			Vector2 vector = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(this);
			float num = 110f;
			result = MathStuff.CheckPointCollision(CollisionFromCentre: false, vector - (DrawOrigin * scale + new Vector2(num, 0f)), scale, DrawRect.Width + (int)(num / scale), DrawRect.Height, touchinput.ReleaseTapArray[0]);
			if (OptionsManager.ForceActivateTunnelOfTume && vector.X > 40f && vector.X < 700f)
			{
				result = true;
				OptionsManager.ForceActivateTunnelOfTume = false;
				MenuPositionHandler.BlockMenuDrag = false;
			}
		}
		return result;
	}

	public void UpdateCaveOfTime(float DeltaTime)
	{
		AlphaCycle(1.8f, 1f, 0f);
		UpdateColours(DeltaTime);
	}

	public void DrawCaveOfTime(SpriteBatch pointspritebatch)
	{
		AnimatedCaveBack.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}

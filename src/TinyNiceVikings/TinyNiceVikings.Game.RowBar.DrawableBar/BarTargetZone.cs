using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.RowBar.RowBarIcons;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class BarTargetZone : GameObject
{
	public Vector2 VScale;

	public TargetZone tgtzonetype;

	public RowBarIconManager rowbaricon;

	public int PowerLevel;

	private float DefaultAlpha;

	private Texture2D TextureForTargetZone;

	public BarTargetZone(TargetZone _tgtzonetype, int _powerlevel, bool IsForLandBattle)
	{
		if (IsForLandBattle)
		{
			TextureForTargetZone = AssetContainer.UISheetThree;
		}
		else
		{
			TextureForTargetZone = AssetContainer.UISheet;
		}
		PowerLevel = _powerlevel;
		bActive = false;
		tgtzonetype = _tgtzonetype;
		bActive = false;
		DrawRect = new Rectangle(1, 304, 1, 9);
		SetDrawOriginToCentre();
		DrawOrigin.X = 0f;
		VScale.Y = SceneData.PixelScale;
		rowbaricon = new RowBarIconManager(_tgtzonetype, IsForLandBattle);
		DefaultAlpha = 0.5f;
		if (tgtzonetype == TargetZone.Miss)
		{
			DefaultAlpha = 0.2f;
		}
		else
		{
			DefaultAlpha = 0.4f;
		}
	}

	public void PlayerCompletedStroke(TargetZone targetzonebarlandedon)
	{
		if (tgtzonetype != targetzonebarlandedon)
		{
			rowbaricon.PlayerJustCompletedStroke(WasCorrectZone: false);
		}
		else
		{
			rowbaricon.PlayerJustCompletedStroke(WasCorrectZone: true);
		}
	}

	public void SetTargetZone(float StartPoint, float EndPoint)
	{
		bActive = true;
		DrawRect = TargetZoneInfo.GetRectForTargetZone(tgtzonetype);
		vLocation.X = StartPoint;
		VScale.X = EndPoint - StartPoint;
		rowbaricon.SetUpWithNewBar(VScale.X * 0.5f);
	}

	public void UpdateBarTargetZone(float DeltaTime)
	{
		rowbaricon.UpdateRowBarIconManager(DeltaTime);
	}

	public void DrawBarTargetZone(SpriteBatch pointspritebatch, Vector2 Offset, float XScaleMultiplier, float AlphaMultiplier)
	{
		if (bActive && VScale.X > 0f)
		{
			if (tgtzonetype == TargetZone.Miss)
			{
				XScaleMultiplier = 1f;
			}
			fAlpha = DefaultAlpha * XScaleMultiplier;
			Draw(pointspritebatch, TextureForTargetZone, vLocation + Offset, new Vector2(VScale.X, VScale.Y * XScaleMultiplier), 0f, DrawRect, fAlpha * AlphaMultiplier, GetColour());
			rowbaricon.DrawRowBarIconManager(pointspritebatch, Offset + vLocation);
		}
	}
}

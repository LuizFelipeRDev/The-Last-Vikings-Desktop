using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class Bar_Route
{
	private UI_Bar uibar;

	private float RawPercent;

	private float StartingBasdPercent;

	public Bar_Route(float FullLengthForPerfect, float ActualLength, bool IsNewBest)
	{
		uibar = new UI_Bar(3f, new Vector2(FullLengthForPerfect, 9f), Game1.WHitePixelRect, new Vector2(0f, 30f));
		if (IsNewBest)
		{
			ColourData.SetGreenBar(uibar);
		}
		else
		{
			ColourData.SetTanBar(uibar);
		}
		StartingBasdPercent = ActualLength / FullLengthForPerfect;
		uibar.SetFullness(StartingBasdPercent);
		RawPercent = 1f;
	}

	public void UpdateBar_Route(float DeltaTime, float RewPercentage)
	{
		if (RawPercent != RewPercentage)
		{
			RawPercent = RewPercentage;
			uibar.SetFullness(RawPercent * StartingBasdPercent);
		}
	}

	public void DrawBar_Route(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		uibar.DrawUI_Bar(pointspritebatch, Offset, AssetContainer.SpriteSheet);
	}
}

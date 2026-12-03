using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView.UIStuff.RouteProgress;

internal class BarHolder
{
	private float Best;

	private float FullBarLength;

	private float Current;

	private bool IsNewBest;

	private Bar_Route barrout;

	public BarHolder(Player player, bool _IsNewBest)
	{
		FullBarLength = 150f;
		Best = player.stats.GetBestDistance_DisplayInt();
		Current = player.livestats.CurrentDistainceForRun;
		if (Current > Best)
		{
			IsNewBest = true;
			Best = Current;
		}
		Current = Current / Best * FullBarLength;
		barrout = new Bar_Route(FullBarLength, Current, IsNewBest);
	}

	public void UpdateBarHolder(float DeltaTime, float RewPercentage)
	{
		barrout.UpdateBar_Route(DeltaTime, RewPercentage);
	}

	public void DrawBarHolder(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		barrout.DrawBar_Route(Offset, pointspritebatch);
	}
}

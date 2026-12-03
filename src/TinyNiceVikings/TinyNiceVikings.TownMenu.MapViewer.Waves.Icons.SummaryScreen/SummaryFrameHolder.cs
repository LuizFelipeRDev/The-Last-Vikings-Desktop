using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.SummaryScreen;

internal class SummaryFrameHolder
{
	public GenericFrame_Revised genericframe;

	private GameObject BackGround;

	public SummaryFrameHolder()
	{
		BackGround = new GameObject();
		BackGround.SetAllColours(0f, 0f, 0f);
		BackGround.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 0.7f);
		BackGround.DrawRect = Game1.WHitePixelRect;
		genericframe = new GenericFrame_Revised(659f, 900f, new Vector2(512f, 80f), 1024f, 0f, MiddleIsBlack: true);
		genericframe.SetHeading(WorldLayoutData.GetRouteName(RouteSelectionManager.SelectedWaveFromMapScreen) + ": " + WorldLayoutData.GetTownName(RouteSelectionManager.GetIndexForTown()));
	}

	public void Exit()
	{
		BackGround.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		genericframe.LerpOff(1200f, 1024f);
	}

	public bool UpdateSummaryFrameHolder(float DeltaTime)
	{
		BackGround.UpdateColours(DeltaTime);
		bool flag = genericframe.UpdateGenericFrame_Revised(DeltaTime);
		if (!flag || BackGround.fAlpha != 0f)
		{
			flag = false;
		}
		return flag;
	}

	public void DrawSummaryFrameHolder(SpriteBatch pointspritebatch)
	{
		BackGround.Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
		genericframe.DrawGenericFrame_Revised(pointspritebatch);
	}
}

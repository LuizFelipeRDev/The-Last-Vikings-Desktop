using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame;
using TinyNiceVikings.TownMenu.BoatYard.BYardFrame.RevisedBYFrame;

namespace TinyNiceVikings.TownMenu.BoatYard;

internal class BoatYardFrame : GameObject
{
	private GameObject MockUpFrame;

	private BoatYardPanel boatyardpanel;

	private RevisedBYframemanager revisedpanel;

	public BoatYardFrame(Player player)
	{
		fAlpha = 0.5f;
		SetAllColours(0f, 0f, 0f);
		MockUpFrame = new GameObject();
		MockUpFrame.DrawRect = new Rectangle(177, 768, 342, 256);
		MockUpFrame.scale = SceneData.PixelScale;
		MockUpFrame.DrawOrigin.Y = MockUpFrame.DrawRect.Height - (int)SceneData.FloorHeight;
		MockUpFrame.vLocation.Y = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
		if (FlagSettings.UseAlchemist)
		{
			revisedpanel = new RevisedBYframemanager(player);
		}
		else
		{
			boatyardpanel = new BoatYardPanel(player);
		}
	}

	public void UpdateBoatYardFrame(float DeltaTime, Player player, Vector2 Offset, out bool TouchedQuestion)
	{
		if (FlagSettings.UseAlchemist)
		{
			revisedpanel.UpdateRevisedBYframemanager(DeltaTime, Offset, player, out TouchedQuestion);
		}
		else
		{
			boatyardpanel.UpdateBoatYardFrame(DeltaTime, player, Offset, out TouchedQuestion);
		}
	}

	public void DrawBoatYardFrame(SpriteBatch pointsopritebatch, Vector2 Offset)
	{
		Draw(pointsopritebatch, AssetContainer.SpriteSheet, Offset, Sengine.ReferenceScreenRes);
		MockUpFrame.Draw(pointsopritebatch, AssetContainer.UISheet, Offset, new Vector2(MockUpFrame.scale, MockUpFrame.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
		if (FlagSettings.UseAlchemist)
		{
			revisedpanel.DrawRevisedBYframemanager(pointsopritebatch, Offset);
		}
		else
		{
			boatyardpanel.DrawBoatYardFrame(Offset, pointsopritebatch);
		}
	}
}

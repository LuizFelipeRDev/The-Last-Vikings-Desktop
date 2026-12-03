using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment;

internal class RecruitmentFrame : GameObject
{
	public GameObject FrontLayerOfRoom;

	public GameObject BackLayerOfRoom;

	private Vector2 MainOffsetToAllignTextureWithWorldFloor;

	private List<GameObject> TabsDent;

	public RecruitmentFrame()
	{
		MainOffsetToAllignTextureWithWorldFloor.Y = Sengine.ReferenceScreenRes.Y - SceneData.FloorHeight * SceneData.PixelScale;
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
		FrontLayerOfRoom = new GameObject();
		FrontLayerOfRoom.DrawRect = new Rectangle(520, 511, 342, 256);
		FrontLayerOfRoom.scale = SceneData.PixelScale;
		FrontLayerOfRoom.DrawOrigin.Y = (float)FrontLayerOfRoom.DrawRect.Height - SceneData.FloorHeight;
		BackLayerOfRoom = new GameObject();
		BackLayerOfRoom.DrawRect = new Rectangle(520, 768, 342, 256);
		BackLayerOfRoom.scale = SceneData.PixelScale;
		BackLayerOfRoom.DrawOrigin.Y = (float)BackLayerOfRoom.DrawRect.Height - SceneData.FloorHeight;
		TabsDent = new List<GameObject>();
		for (int i = 0; i < 3; i++)
		{
			float num = Sengine.ReferenceScreenRes.Y - 57f - 510f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier;
			GameObject gameObject = new GameObject
			{
				DrawRect = new Rectangle(415, 120, 70, 59),
				vLocation = 
				{
					X = 954f
				}
			};
			gameObject.vLocation.Y += num + ((float)gameObject.DrawRect.Height * scale * (float)i * Sengine.ScreenRatioUpwardsMultiplier.Y + (float)(15 * i));
			TabsDent.Add(gameObject);
		}
	}

	public void DrawRecruitmentFrameBackLayer(SpriteBatch pointsopritebatch, Vector2 Offset)
	{
		Draw(pointsopritebatch, AssetContainer.SpriteSheet, Offset, Sengine.ReferenceScreenRes * new Vector2(1f, Sengine.UltraWideSreenDownardsMultiplier));
		BackLayerOfRoom.Draw(pointsopritebatch, AssetContainer.UISheet, Offset + MainOffsetToAllignTextureWithWorldFloor, new Vector2(BackLayerOfRoom.scale, BackLayerOfRoom.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
	}

	public void DrawRecruitmentFrameFrontLayer(SpriteBatch pointsopritebatch, Vector2 Offset)
	{
		FrontLayerOfRoom.Draw(pointsopritebatch, AssetContainer.UISheet, Offset + MainOffsetToAllignTextureWithWorldFloor, new Vector2(FrontLayerOfRoom.scale, FrontLayerOfRoom.scale * Sengine.UltraWideSreenDownardsMultiplier * Sengine.ScreenRatioUpwardsMultiplier.Y));
		DrawRect = new Rectangle(0, 0, 1024, 1024);
		SetAllColours(1f, 1f, 1f);
		foreach (GameObject item in TabsDent)
		{
			item.Draw(pointsopritebatch, AssetContainer.UISheetTwo, Offset);
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.BeachBattle.EnvironmentData;
using TinyNiceVikings.Game.World.Data;

namespace TinyNiceVikings.Game.World.Sky.SkyGradient;

internal class SkyGradientManager : GameObject
{
	private Vector2 VScale;

	private Vector2 PositionInWorldSpace;

	private GameSkyType currentskytype;

	public bool TransitionIsActive;

	private GameObject BlendingSky;

	internal static float DefaultBlendTime = 1.5f;

	private TEXTUREToDrawWith texturetouseForBase;

	private TEXTUREToDrawWith texturetouseForBlend;

	private bool SkyIsFullScreen;

	public SkyGradientManager(GameSkyType skytype)
	{
		currentskytype = WorldLayoutData.CurrentlyActtive_Skytype;
		SkyIsFullScreen = false;
		DrawRect = SkyData.GetSkyRectangle(skytype, ref texturetouseForBase);
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		VScale = new Vector2(Sengine.ReferenceScreenRes.X, 2f);
		SetZDepth(1f);
		vLocation = new Vector2(512f, 768f);
		currentskytype = skytype;
		BlendingSky = new GameObject();
		BlendingSky.DrawRect = SkyData.GetSkyRectangle(skytype, ref texturetouseForBlend);
		BlendingSky.DrawOrigin.Y = DrawRect.Height;
		BlendingSky.SetZDepth(1f);
		BlendingSky.DrawOrigin.X = 0.5f;
		CheckFullScreen();
	}

	private void CheckFullScreen()
	{
		if (currentskytype == GameSkyType.EV_Space)
		{
			SkyIsFullScreen = true;
		}
		else
		{
			SkyIsFullScreen = false;
		}
	}

	public void UpdateSkyGradientManager(float DeltaTime)
	{
		if (WorldLayoutData.CurrentlyActtive_Skytype != currentskytype)
		{
			TransitionIsActive = true;
			currentskytype = WorldLayoutData.CurrentlyActtive_Skytype;
			BlendingSky.DrawRect = SkyData.GetSkyRectangle(currentskytype, ref texturetouseForBlend);
			BlendingSky.SetAlpha(AlphaTargetOnly: false, DefaultBlendTime, 0f, 1f);
			CheckFullScreen();
		}
		if (TransitionIsActive)
		{
			BlendingSky.UpdateColours(DeltaTime);
			if (BlendingSky.fAlpha == BlendingSky.fTargetAlpha)
			{
				TransitionIsActive = false;
				DrawRect = SkyData.GetSkyRectangle(currentskytype, ref texturetouseForBase);
				TransitionIsActive = false;
			}
		}
		if (SkyIsFullScreen)
		{
			vLocation = new Vector2(0f, Sengine.ReferenceScreenRes.Y);
		}
		else
		{
			vLocation = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(new Vector2(0f, WorldData.OceanHorizonHeight), 0.1f, XOnly: true);
		}
		vLocation.X = 512f;
		BlendingSky.vLocation = vLocation;
	}

	public void DrawSkyGradientManager(SpriteBatch pointspritebatch)
	{
		switch (texturetouseForBase)
		{
		case TEXTUREToDrawWith.Tex_VikingIslands:
			Draw(pointspritebatch, AssetContainer.vikingIslands, Vector2.Zero, VScale);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands2:
			Draw(pointspritebatch, AssetContainer.vikingIslands2, Vector2.Zero, VScale);
			break;
		case TEXTUREToDrawWith.EV_Tex_EventSheet:
			Draw(pointspritebatch, AssetContainer.EventSheet1, Vector2.Zero, VScale);
			break;
		case TEXTUREToDrawWith.Tex_VikingIslands3:
			Draw(pointspritebatch, AssetContainer.vikingIslands3, Vector2.Zero, VScale);
			break;
		}
		if (TransitionIsActive)
		{
			switch (texturetouseForBlend)
			{
			case TEXTUREToDrawWith.Tex_VikingIslands:
				BlendingSky.Draw(pointspritebatch, AssetContainer.vikingIslands, Vector2.Zero, VScale);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands2:
				BlendingSky.Draw(pointspritebatch, AssetContainer.vikingIslands2, Vector2.Zero, VScale);
				break;
			case TEXTUREToDrawWith.EV_Tex_EventSheet:
				BlendingSky.Draw(pointspritebatch, AssetContainer.EventSheet1, Vector2.Zero, VScale);
				break;
			case TEXTUREToDrawWith.Tex_VikingIslands3:
				BlendingSky.Draw(pointspritebatch, AssetContainer.vikingIslands3, Vector2.Zero, VScale);
				break;
			case TEXTUREToDrawWith.Tex_LandBattle:
				break;
			}
		}
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Vallhalla.VallhalaCharcters;

namespace TinyNiceVikings.SmashFriendRelic.SmashWorld;

internal class SkullPlinth : GameObject
{
	private GameObject Cycler;

	private LerpHandler_Float lerper;

	private static RelicExploder relicexploder;

	private bool Exploding;

	private float ExplodingTimer;

	private bool IsDrawingExplosion;

	private SkullPlinthRelicSmash skullplinthrelic;

	public SkullPlinth(float Y, Player player, bool HasShield)
	{
		skullplinthrelic = new SkullPlinthRelicSmash(player);
		DrawRect = new Rectangle(420, 41, 91, 77);
		Cycler = new GameObject();
		Cycler.DrawRect = new Rectangle(512, 41, 91, 77);
		scale = 3f;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(724f, Y);
		relicexploder = new RelicExploder(new Vector2(vLocation.X, vLocation.Y - 100f), _UseWorldSpace: false, 768f, HasShield);
		Cycler.scale = scale;
		Cycler.DrawOrigin = DrawOrigin;
		Cycler.vLocation = vLocation;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 1024f, 0f, 3f);
	}

	public void StartSmashRelic()
	{
		ExplodingTimer = 1f;
		Exploding = true;
	}

	public void LerpOff()
	{
		lerper.SetLerp(SetStartingSize: false, 0f, 1024f, 3f);
	}

	public void UpdateSkullPlinth(float DeltaTime)
	{
		Cycler.AlphaCycle(1f, 1f, 0f);
		Cycler.UpdateColours(DeltaTime);
		lerper.UpdateLerpHandler(DeltaTime);
		skullplinthrelic.UpdateSkullPlinthRelicSmash(DeltaTime);
		if (Exploding)
		{
			if (ExplodingTimer > 0f)
			{
				ExplodingTimer -= DeltaTime;
				return;
			}
			IsDrawingExplosion = true;
			skullplinthrelic.DoSmash();
			relicexploder.UpdateRelicExploder(DeltaTime * 1.8f);
		}
	}

	public void DrawSkullPlinth(SpriteBatch pointspritebatch, Vector2 LerpOffset)
	{
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		LerpOffset.X = 0f - LerpOffset.X;
		LerpOffset.X += lerper.Value;
		Draw(pointspritebatch, AssetContainer.UISheetThree, LerpOffset);
		Cycler.Draw(pointspritebatch, AssetContainer.UISheetThree, LerpOffset);
		skullplinthrelic.DrawSkullPlinthRelicSmash(pointspritebatch, LerpOffset + vLocation);
		if (IsDrawingExplosion)
		{
			relicexploder.DrawRelicExploder(pointspritebatch);
		}
	}
}

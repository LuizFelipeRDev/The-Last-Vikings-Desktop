using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class Mercenary_RoutIconDetail : GameObject
{
	private float DeltaTime;

	private GameObject SpinningThing;

	private int Counter;

	private int MaxCounter;

	private float Timer;

	private Vector2 ExtraOffset;

	private Texture2D TexturetoDraw;

	private float SpinSpeed;

	public Mercenary_RoutIconDetail()
	{
		ExtraOffset = new Vector2(124f, -10f);
		MaxCounter = 8;
		Counter = Game1.Rnd.Next(0, MaxCounter);
		scale = 3f;
		SetIcon();
		SpinningThing = new GameObject();
		SpinningThing.DrawRect = new Rectangle(535, 0, 64, 64);
		SpinningThing.SetDrawOriginToCentre();
		SpinningThing.scale = 1f;
		SpinSpeed = 1f;
	}

	private void SetIcon()
	{
		Counter++;
		if (Counter == MaxCounter)
		{
			Counter = 0;
		}
		scale = 3f;
		switch (Counter)
		{
		case 0:
			DrawRect = new Rectangle(745, 321, 16, 16);
			TexturetoDraw = AssetContainer.SpriteSheet;
			break;
		case 1:
			DrawRect = new Rectangle(200, 51, 12, 12);
			TexturetoDraw = AssetContainer.UISheet;
			break;
		case 2:
			DrawRect = new Rectangle(213, 52, 20, 12);
			TexturetoDraw = AssetContainer.UISheet;
			break;
		case 3:
			DrawRect = new Rectangle(271, 0, 12, 13);
			TexturetoDraw = AssetContainer.UISheet;
			break;
		case 4:
			DrawRect = new Rectangle(203, 767, 26, 30);
			TexturetoDraw = AssetContainer.PeopleSheet;
			scale = 2f;
			break;
		case 5:
			DrawRect = new Rectangle(688, 232, 17, 27);
			TexturetoDraw = AssetContainer.SpriteSheet2;
			scale = 2f;
			break;
		case 6:
			DrawRect = new Rectangle(660, 184, 19, 24);
			TexturetoDraw = AssetContainer.SpriteSheet2;
			scale = 2f;
			break;
		case 7:
			DrawRect = new Rectangle(557, 591, 26, 31);
			TexturetoDraw = AssetContainer.PeopleSheet;
			scale = 2f;
			break;
		}
		SetDrawOriginToCentre();
		SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 1f);
		Timer = 0f;
	}

	public void UpdateMercenary_RoutIconDetail(float DeltaTime)
	{
		SpinningThing.Rotation += SpinSpeed * DeltaTime;
		UpdateColours(DeltaTime);
		Timer += DeltaTime;
		if (Timer > 1.5f && fTargetAlpha != 0f)
		{
			SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
		}
		if (fTargetAlpha == 0f && fAlpha == 0f)
		{
			SetIcon();
		}
		SpinningThing.fAlpha = fAlpha;
	}

	public void DrawMercenary_RoutIconDetail(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		SpinningThing.Draw(pointspritebatch, AssetContainer.UISheet, Offset + ExtraOffset);
		Draw(pointspritebatch, TexturetoDraw, Offset + ExtraOffset);
	}
}

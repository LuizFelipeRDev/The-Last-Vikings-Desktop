using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class BossLogo : GameObject
{
	private LerpHandler_Float lerper;

	private PopLerper poplerper;

	private float Timer;

	private bool IsFading;

	public BossLogo()
	{
		DrawRect = new Rectangle(60, 966, 104, 24);
		scale = 0f;
		SetDrawOriginToCentre();
		poplerper = new PopLerper();
		vLocation = new Vector2(512f, 400f);
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 0f, -1024f, 3f);
	}

	public void UpdateBossLogo(float DeltaTime, bool StartFightNow)
	{
		poplerper.OnUpdate(DeltaTime);
		scale = 6f * poplerper.CurrentValue;
		Timer += DeltaTime;
		Timer += DeltaTime;
		if (!IsFading && (StartFightNow || Timer > 1.5f))
		{
			IsFading = true;
		}
		if (IsFading)
		{
			lerper.UpdateLerpHandler(DeltaTime);
		}
		UpdateColours(DeltaTime);
	}

	public void DrawBossLogo(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, new Vector2(lerper.Value, 0f));
	}
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Gashapon;

internal class GashaponMiniFrame : GameObject
{
	private GachaSpinnerManager gachaspinmanager;

	private static int OffsetFromCenter = 134;

	private PopLerper poplerper;

	public GameObject BigFrame;

	private bool HasCompletedPopping;

	private MiniFrameTextHandler miniframetexthandler;

	private bool IsForIAP;

	public GashaponMiniFrame(GashaponCategories gachaponCategory, GachaGen gachagen)
	{
		IsForIAP = false;
		miniframetexthandler = new MiniFrameTextHandler(gachaponCategory, gachagen);
		HasCompletedPopping = false;
		DrawRect = new Rectangle(185, 0, 41, 50);
		SetDrawOriginToCentre();
		gachaspinmanager = new GachaSpinnerManager(gachaponCategory, gachagen);
		scale = SceneData.PixelScale;
		vLocation = new Vector2(0f, 12f);
		if (gachaponCategory == GashaponCategories.Gold)
		{
			vLocation.X -= OffsetFromCenter;
		}
		else if (gachaponCategory == GashaponCategories.Recruits || gachaponCategory == GashaponCategories.LandBattle_HeroeAndPets)
		{
			vLocation.X += OffsetFromCenter;
		}
		BigFrame = new GameObject();
		BigFrame.DrawRect = new Rectangle(227, 0, 43, 51);
		BigFrame.scale = SceneData.PixelScale;
		BigFrame.SetDrawOriginToCentre();
		BigFrame.vLocation = vLocation;
		BigFrame.bActive = false;
		BigFrame.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
		poplerper = new PopLerper(0.8f, 1.1f);
		if (gachaponCategory == GashaponCategories.LandBattle_HeroeAndPets)
		{
			SetAllColours(new Vector3(0.7f, 1f, 0.7f));
		}
	}

	public bool UpdateMiniFrame(float DeltaTime, Vector2 MainFramePosition, bool OverrideAndStopNow = false)
	{
		bool flag = false;
		if (BigFrame.bActive)
		{
			BigFrame.UpdateColours(DeltaTime);
			poplerper.OnUpdate(DeltaTime);
			BigFrame.scale = SceneData.PixelScale * poplerper.CurrentValue;
			if (poplerper.HasCompleted && !HasCompletedPopping)
			{
				HasCompletedPopping = true;
				flag = true;
				miniframetexthandler.RevealActivated();
			}
		}
		if (OverrideAndStopNow)
		{
			flag = true;
		}
		gachaspinmanager.UpdateGachaSpinnerManager(flag, DeltaTime, vLocation + MainFramePosition);
		miniframetexthandler.UpdateMiniFrameTextHandler(DeltaTime);
		return flag;
	}

	public void ForceStopForIAP()
	{
		scale *= 1.5f;
		gachaspinmanager.objectsetting.ForceStop(isForIAP: true);
		miniframetexthandler.RevealActivated();
		miniframetexthandler.SwicthScaleForIAP();
		IsForIAP = true;
	}

	public void ActivateAppearance()
	{
		BigFrame.bActive = true;
	}

	public void DrawMiniFrame(SpriteBatch pointspritebatch, Vector2 MainFramePosition)
	{
		if (!IsForIAP)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, MainFramePosition);
		}
		if (BigFrame.bActive)
		{
			BigFrame.Draw(pointspritebatch, AssetContainer.UISheet, MainFramePosition);
		}
		gachaspinmanager.DrawGachaSpinnerManager(pointspritebatch, vLocation + MainFramePosition);
		miniframetexthandler.DrawMiniFrameTextHandler(pointspritebatch, vLocation + MainFramePosition, BigFrame.fAlpha);
	}

	public void postdraw(SpriteBatch pointspritebatch, Vector2 MainFramePosition)
	{
		gachaspinmanager.PostDraw(pointspritebatch);
	}
}

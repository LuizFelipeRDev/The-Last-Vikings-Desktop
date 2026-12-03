using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class ButtonRenderer : GameObject
{
	public ButtonRendererMainIcon buttonrenderericon;

	public bool IsReady;

	private ButtonRendererFrame frame;

	public HEROSKILL heroSkill;

	public int heroLevel;

	public int CostOfAttack;

	private GameObject MiniIcon;

	private bool IsNowReady;

	public ButtonRenderer(int ButtonIndex, HEROSKILL _heroskill, int _heroLevel)
	{
		heroLevel = _heroLevel;
		heroSkill = _heroskill;
		CostOfAttack = HeroSpecialsLandBattle.GetCostForSpecial(heroSkill);
		if (staticbuttonbits.buttonglow == null)
		{
			staticbuttonbits.buttonglow = new ButtonGlowForReadyPower();
		}
		buttonrenderericon = new ButtonRendererMainIcon(heroSkill);
		vLocation = new Vector2(100 + ButtonIndex * 100, 0f);
		frame = new ButtonRendererFrame();
		if (_heroskill != HEROSKILL.None && !HeroSpecialsLandBattle.IsThisHeroSkillPassiveLandBattle(_heroskill))
		{
			MiniIcon = new GameObject();
			Vector3 Clr = Vector3.Zero;
			landBattlePowerUpData.GetDescriptorForThisPowerUp(_heroskill, _heroLevel, ref Clr, ref MiniIcon.DrawRect);
			MiniIcon.scale = 2f;
			MiniIcon.SetDrawOriginToCentre();
			MiniIcon.DrawOrigin += buttonrenderericon.DrawOrigin;
			SetMiniIcon(IsReady: false);
		}
	}

	private void SetMiniIcon(bool IsReady)
	{
		if (MiniIcon != null)
		{
			IsNowReady = IsReady;
			if (IsReady)
			{
				MiniIcon.SetColours(TargetColoursOnly: true, 0.1f, 1f, 1f, 1f, 1f, 1f, 1f);
				MiniIcon.SetAlpha(AlphaTargetOnly: true, 0.2f, 0.4f, 1f);
			}
			else
			{
				MiniIcon.SetAllColours(0.8f, 0.8f, 0.8f);
				MiniIcon.SetAlpha(0.4f);
			}
		}
	}

	public bool UpdateButtonRenderer(float DeltaTime, Player player, int CurrentBarContents, Vector2 Offset, bool IsLerpedOn)
	{
		buttonrenderericon.UpdateColours(DeltaTime);
		if (MiniIcon != null)
		{
			MiniIcon.UpdateColours(DeltaTime);
		}
		if (CurrentBarContents >= CostOfAttack)
		{
			if (!IsReady && heroSkill != HEROSKILL.None)
			{
				IsReady = true;
				frame.SetActive(IsReady);
				buttonrenderericon.SetActive(IsReady);
				SetMiniIcon(IsReady);
			}
		}
		else if (IsReady)
		{
			IsReady = false;
			frame.SetActive(IsReady);
			buttonrenderericon.SetActive(IsReady);
			SetMiniIcon(IsReady);
		}
		if (!staticbuttonbits.HasBeenUpdated)
		{
			staticbuttonbits.HasBeenUpdated = true;
			staticbuttonbits.buttonglow.UpdateButtonGlowForReadyPower(DeltaTime);
		}
		bool result = false;
		if (SpecialAttackManager.SpecialAttackLerperForAllUI == 0f)
		{
			result = buttonrenderericon.UpdateButtonRendererMainIcon(player, DeltaTime, Offset + vLocation, IsLerpedOn);
		}
		return result;
	}

	public void DrawButtonRenderer(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		staticbuttonbits.HasBeenUpdated = false;
		Offset += vLocation;
		frame.DrawButtonRendererFrame(pointspritebatch, Offset);
		if (IsReady)
		{
		}
		buttonrenderericon.DrawButtonRendererMainIcon(pointspritebatch, Offset);
		if (IsReady)
		{
		}
		if (MiniIcon != null)
		{
			MiniIcon.Draw(pointspritebatch, AssetContainer.UISheetThree, Offset);
		}
	}
}

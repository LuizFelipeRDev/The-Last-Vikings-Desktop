using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Lerp;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.GenericUI.UIData;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Pets.InGame;
using TinyNiceVikings.Pets.InGame.PetDataStuff;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.Chest.ItemGet;

internal class ItemGFX : GameObject
{
	public float TargetScale;

	private PopLerper plerper;

	public PopLerper plerperPosition;

	private Vector2 VerticalOffset;

	private Texture2D ReffedTexture;

	internal static Rectangle BagOfoldRectangle = new Rectangle(271, 0, 12, 13);

	private HeroSoulSpinner HeroSpinner;

	private bool UseLerp;

	public bool SpinnerIsGo;

	public ItemGFX(GachaPair gachapair)
	{
		UseLerp = true;
		TargetScale = 12f;
		plerper = new PopLerper();
		plerperPosition = new PopLerper();
		VerticalOffset = Vector2.Zero;
		switch (gachapair.GetGachaType())
		{
		case GACHATYPE.Weapon:
			ReffedTexture = AssetContainer.SpriteSheet2;
			DrawRect = WeaponData.GetWeaponRect((Weapon)gachapair.CountOrIndex);
			break;
		case GACHATYPE.Hero:
			if (gachapair.HSo > 0)
			{
				HeroSpinner = new HeroSoulSpinner(gachapair.HSo);
				SpinnerIsGo = true;
			}
			ReffedTexture = AssetContainer.PeopleSheet;
			DrawRect = HeroData.GetHeroPortraitRectangle((HEROTYPE)gachapair.CountOrIndex, ref ReffedTexture);
			break;
		case GACHATYPE.PetToken:
			ReffedTexture = AssetContainer.UISheet;
			DrawRect = PetData.GetPetTokenRectangle((PETTYPE)gachapair.CountOrIndex);
			break;
		case GACHATYPE.Resource:
			ReffedTexture = AssetContainer.UISheet;
			DrawRect = GashaponData.GetDrawRectForGashapon(gachapair.loottype);
			break;
		case GACHATYPE.Gold:
			ReffedTexture = AssetContainer.UISheet;
			DrawRect = BagOfoldRectangle;
			break;
		case GACHATYPE.PremiumCurrency:
			ReffedTexture = AssetContainer.UISheet;
			DrawRect = new Rectangle(329, 0, 12, 12);
			break;
		}
		SetDrawOriginToCentre();
	}

	public void AutoCompeyePopLerp()
	{
		UseLerp = false;
	}

	public void updateItemGFX(float DeltaTime)
	{
		if (UseLerp)
		{
			plerper.OnUpdate(DeltaTime);
			plerperPosition.OnUpdate(DeltaTime * 0.5f);
			if (fTargetAlpha > 0.5f)
			{
				scale = plerper.CurrentValue * TargetScale;
			}
			VerticalOffset.Y = -40f * (1f - plerperPosition.CurrentValue);
		}
		else
		{
			scale = TargetScale;
		}
		if (!SpinnerIsGo)
		{
			return;
		}
		if (HeroSpinner.UpdateHeroSoulSpinner(DeltaTime))
		{
			SetAlpha(AlphaTargetOnly: false, 0.5f, 1f, 0f);
		}
		if (fTargetAlpha < 0.5f)
		{
			scale -= DeltaTime * 45f;
			if (scale < 0f)
			{
				scale = 0f;
			}
		}
		UpdateColours(DeltaTime);
	}

	public void DrawItemGFX(SpriteBatch pointspritebatch, Vector2 Position)
	{
		Draw(pointspritebatch, ReffedTexture, Position + VerticalOffset);
		if (SpinnerIsGo)
		{
			if (Position.X > 370f)
			{
				HeroSpinner.StartTransition();
			}
			HeroSpinner.DrawHeroSoulSpinner(pointspritebatch, Position + VerticalOffset);
		}
	}
}

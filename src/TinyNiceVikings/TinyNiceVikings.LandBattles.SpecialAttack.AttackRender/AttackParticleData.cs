using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender;

internal class AttackParticleData
{
	internal static void SetParticle(AttackParticle particle, PARTICLETYPE particletype)
	{
		particle.Reset();
		int num = Game1.Rnd.Next(0, 2);
		switch (particletype)
		{
		case PARTICLETYPE.FireBall_Exp:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(693, 721, 24, 21);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 5, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Random, Game1.Rnd, 1f, 3f);
			particle.SetLife(1f);
			particle.PlayOnlyOnce = true;
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.FireBall_Loop:
			particle.scale = 4f;
			particle.DrawRect = new Rectangle(627, 718, 21, 24);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 3, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(4f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffBotton);
			break;
		case PARTICLETYPE.FireBallLoop_SmokeTrail:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(818, 717, 22, 25);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 9, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
			particle.PlayOnlyOnce = true;
			particle.SetLife(1f);
			particle.SetDeath(0.5f, 0f);
			particle.SetAlpha(0.6f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetUpRandomMovement(310, 20, 50f, 100f, 0f, Game1.Rnd);
			particle.SetAutoKillPosition(AutoKillPosition.OffBotton);
			break;
		case PARTICLETYPE.Shield:
			particle.scale = 5f;
			particle.DrawRect = new Rectangle(458, 691, 13, 19);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(2f);
			particle.SetDeath(0.5f, 0f);
			particle.SetAlpha(0.8f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffTop);
			break;
		case PARTICLETYPE.Shield_Trail:
			particle.scale = 5f;
			particle.DrawRect = new Rectangle(458, 691, 13, 19);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(0.3f);
			particle.SetDeath(0.2f, 0f);
			particle.SetAlpha(1f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffTop);
			break;
		case PARTICLETYPE.WindsOfNjord:
			particle.scale = MathStuff.getRandomFloat(2f, 3f, Game1.Rnd);
			particle.DrawRect = new Rectangle(620, 672, 44, 44);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 9, StartOnRandomFrame: false, 0.1f, 0.2f, Game1.Rnd);
			particle.SetLife(1.3f);
			particle.SetDeath(0f, 0.4f);
			particle.SetBirth_CallAfterSettingScaleAndAlpha(0.3f, 0f);
			particle.SetAlpha(0.8f);
			particle.PlayOnlyOnce = false;
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			break;
		case PARTICLETYPE.Wind_Trail:
			particle.scale = 2f;
			switch (Game1.Rnd.Next(0, 6))
			{
			case 0:
				particle.DrawRect = new Rectangle(758, 632, 77, 7);
				break;
			case 1:
				particle.DrawRect = new Rectangle(751, 640, 84, 8);
				break;
			case 2:
				particle.DrawRect = new Rectangle(763, 649, 72, 5);
				break;
			case 3:
				particle.DrawRect = new Rectangle(759, 655, 76, 6);
				break;
			default:
				particle.DrawRect = new Rectangle(760, 662, 84, 9);
				break;
			}
			particle.SetDrawOriginToPoint(DrawOriginPosition.CenterRight);
			particle.SetUpRandomMovement(270, 33, 20f, 40f, 1f, Game1.Rnd);
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: false, 0.1f, 0.2f, Game1.Rnd);
			particle.SetLife(0.4f);
			particle.SetDrawOriginToPoint(DrawOriginPosition.CenterRight);
			particle.SetUpRandomMovement(270, 45, 2f, 30f, 0f, Game1.Rnd);
			particle.SetDeath(0.3f, 0f);
			particle.SetAlpha(0.4f);
			particle.PlayOnlyOnce = false;
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetUpRandomStart(0f, 100f, Game1.Rnd);
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			break;
		case PARTICLETYPE.WaterWavePiece:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(570, 725, 18, 17);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 3, StartOnRandomFrame: true, 0.1f, 0.2f, Game1.Rnd);
			particle.SetLife(1.7f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			break;
		case PARTICLETYPE.WaterSplashResidue:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(845, 659, 35, 12);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 5, StartOnRandomFrame: true, 0.1f, 0.2f, Game1.Rnd);
			particle.SetLife(0.3f);
			particle.SetDeath(0.3f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			break;
		case PARTICLETYPE.Flowers:
			particle.scale = 2f;
			particle.DrawRect = new Rectangle(339, 711, 32, 31);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 7, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(3f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffScreen);
			break;
		case PARTICLETYPE.GiantFlower:
			particle.scale = 2f;
			particle.DrawRect = new Rectangle(963, 575, 55, 51);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 1f, 1f);
			particle.SetBirth_CallAfterSettingScaleAndAlpha(0f, 1f);
			particle.SetLife(2f);
			particle.SetDeath(0f, 0.5f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.Petals:
			particle.scale = 1f;
			particle.DrawRect = new Rectangle(920, 627, 34, 31);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 3, StartOnRandomFrame: true, 0.1f, 0.2f, Game1.Rnd);
			particle.PlayOnlyOnce = true;
			particle.SetLife(2f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetUpRandomMovement(0, 360, 70f, 100f, 1f, Game1.Rnd);
			break;
		case PARTICLETYPE.trident:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(453, 674, 30, 12);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.2f, Game1.Rnd);
			particle.SetLife(1.8f);
			particle.SetDeath(0.7f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			particle.SetDrawOriginToPoint(DrawOriginPosition.CentreLeft);
			break;
		case PARTICLETYPE.tridenTrail:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(540, 688, 19, 22);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 4, StartOnRandomFrame: true, 0.12f, 0.12f, Game1.Rnd);
			particle.PlayOnlyOnce = true;
			particle.SetAlpha(0.5f);
			particle.SetLife(2f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.SpinningAxe:
			particle.scale = 3f;
			particle.SetAutoKillPosition(AutoKillPosition.OffRight);
			particle.DrawRect = new Rectangle(518, 688, 21, 22);
			particle.DrawOrigin = new Vector2(9f, 10f);
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 3f, 3f);
			particle.SetLife(2f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.SpinningAxeTrail:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(496, 688, 21, 22);
			particle.DrawOrigin = new Vector2(9f, 10f);
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 3f, 3f);
			particle.SetLife(0.4f);
			particle.SetDeath(0.1f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.TheMoon:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(381, 48, 146, 145);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(2f);
			particle.SetBirth_CallAfterSettingScaleAndAlpha(0.2f, 0f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.vikingIslands3;
			break;
		case PARTICLETYPE.CanonStrike:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(856, 628, 15, 30);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(2f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffBotton);
			break;
		case PARTICLETYPE.Rock_Trail:
			particle.scale = 2f;
			particle.DrawRect = new Rectangle(836, 623, 19, 35);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(0.2f);
			particle.SetDeath(0.4f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetUpRandomMovement(0, 20, 50f, 100f, 0f, Game1.Rnd);
			break;
		case PARTICLETYPE.Spider:
			particle.scale = 5f;
			particle.DrawRect = new Rectangle(608, 680, 11, 7);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetLife(0.5f);
			particle.SetDeath(0.5f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetBirth_CallAfterSettingScaleAndAlpha(0.2f, 0f);
			particle.SetAutoKillPosition(AutoKillPosition.OffBotton);
			break;
		case PARTICLETYPE.Cobweb_Trail:
			particle.scale = 6f;
			particle.DrawRect = new Rectangle(472, 687, 23, 23);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Random, Game1.Rnd, 0f, 0.1f);
			particle.SetLife(0.2f);
			particle.SetDeath(0.8f, 0f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.VortexParticle:
			particle.scale = 1f;
			particle.DrawRect = new Rectangle(877, 540, 85, 86);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 0.5f, 1f);
			particle.SetLife(0.5f);
			particle.SetAlpha(0.8f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			particle.SetAutoKillPosition(AutoKillPosition.OffScreen);
			break;
		case PARTICLETYPE.VortexTrail:
			particle.scale = 1f;
			particle.DrawRect = new Rectangle(877, 540, 85, 86);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 0.2f, 0.8f);
			particle.SetLife(0.1f);
			particle.SetAlpha(0.5f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		case PARTICLETYPE.FireWave_LB:
			particle.scale = 2f;
			particle.DrawRect = new Rectangle(827, 217, 32, 27);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 6, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Forwards, Game1.Rnd, 0f, 0f);
			particle.PlayOnlyOnce = true;
			particle.SetLife(0.5f);
			particle.SetAlpha(0.8f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.SpriteSheet2;
			break;
		case PARTICLETYPE.Dragon:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(676, 662, 45, 44);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 4, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(0.5f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.SpriteSheet2;
			break;
		case PARTICLETYPE.Nordicalypse_LB:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(215, 76, 30, 29);
			particle.DrawOrigin = new Vector2(15f, 17f);
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(0.5f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.UISheetTwo;
			break;
		case PARTICLETYPE.Nordicalypse_Trail:
			particle.scale = 6f;
			if (Game1.Rnd.Next(0, 2) == 0)
			{
				particle.DrawRect = new Rectangle(24, 450, 7, 7);
			}
			else
			{
				particle.DrawRect = new Rectangle(425, 429, 7, 7);
			}
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Random, Game1.Rnd, 0.5f, 0.7f);
			particle.SetLife(0.5f);
			particle.SetDeath(0.5f, 0.5f);
			particle.SetAlpha(0.4f);
			particle.textureToDrawWith = AssetContainer.SpriteSheet2;
			break;
		case PARTICLETYPE.CrossOver_LB:
			particle.scale = 3f;
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				particle.DrawRect = new Rectangle(303, 92, 14, 11);
				break;
			case 1:
				particle.DrawRect = new Rectangle(343, 35, 15, 16);
				break;
			case 2:
				particle.DrawRect = new Rectangle(359, 35, 20, 18);
				break;
			case 3:
				particle.DrawRect = new Rectangle(402, 68, 9, 12);
				break;
			default:
				particle.DrawRect = new Rectangle(326, 35, 16, 16);
				break;
			}
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(1f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.CreepSheet;
			particle.SetAutoKillPosition(AutoKillPosition.OffScreen);
			break;
		case PARTICLETYPE.DiceTrail:
			particle.scale = 1f;
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				particle.DrawRect = new Rectangle(0, 673, 33, 29);
				break;
			case 1:
				particle.DrawRect = new Rectangle(0, 634, 34, 25);
				break;
			case 2:
				particle.DrawRect = new Rectangle(2, 599, 30, 33);
				break;
			case 3:
				particle.DrawRect = new Rectangle(0, 562, 34, 35);
				break;
			default:
				particle.DrawRect = new Rectangle(0, 528, 30, 33);
				break;
			}
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 1, StartOnRandomFrame: true, 0.1f, 0.1f, Game1.Rnd);
			particle.SetLife(0.5f);
			particle.SetDeath(0.5f, 0.5f);
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		default:
			particle.scale = 3f;
			particle.DrawRect = new Rectangle(693, 721, 24, 21);
			particle.SetDrawOriginToCentre();
			particle.SetUpAnimation(particle.DrawRect, 5, StartOnRandomFrame: false, 0.1f, 0.15f, Game1.Rnd);
			particle.SetRotationBehaviour(SpinDiection.Random, Game1.Rnd, 1f, 3f);
			particle.SetLife(4f);
			particle.PlayOnlyOnce = true;
			particle.textureToDrawWith = AssetContainer.UISheetThree;
			break;
		}
		PartternDataPack partternDataPack = new PartternDataPack();
	}
}

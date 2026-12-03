using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;

public class SerpentData
{
	public bool m_UseFins;

	public static List<Rectangle> m_AttackAnimation;

	public static List<Rectangle> m_RiseAnimation;

	public static List<Rectangle> m_RiseFarAnimation;

	public static List<Rectangle> m_DeathAnimation;

	public static List<Rectangle> m_FinRiseAnimation;

	public static List<Rectangle> m_FinAttackAnimation;

	public static List<Vector2> FinOffsets;

	public static List<Vector2> FinAttackOffsets;

	public static List<Rectangle> SerpentRisingHeadFinRects;

	public static List<Rectangle> SerpentAttackingHeadFinRects;

	public static List<Rectangle> SerpentRisingBodyFinRects;

	public static List<Rectangle> SerpentAttackingBodyFinRects;

	public static List<Rectangle> SerpentDyingHeadFinRects;

	public static List<Rectangle> SerpentDyingBodyFinRects;

	public static List<Rectangle> SerpentSlicingBodyFinRects;

	public static List<Rectangle> SerpentSlicingHeadFinRects;

	public static List<Vector2> SerpentRisingHeadFinDrawOrg;

	public static List<Vector2> SerpentAttackingHeadFinDrawOrg;

	public static List<Vector2> SerpentRisingBodyFinDrawOrg;

	public static List<Vector2> SerpentAttackingBodyFinDrawOrg;

	public static List<Vector2> SerpentDyingHeadFinDrawOrg;

	public static List<Vector2> SerpentDyingBodyFinDrawOrg;

	public static List<Vector2> SerpentSlicingBodyFinDrawOrg;

	public static List<Vector2> SerpentSlicingHeadFinDrawOrg;

	public SerpentData(bool UseFins)
	{
		m_UseFins = UseFins;
		if (m_AttackAnimation == null)
		{
			m_AttackAnimation = new List<Rectangle>();
			m_AttackAnimation.Add(new Rectangle(0, 0, 245, 171));
			m_AttackAnimation.Add(new Rectangle(246, 0, 245, 171));
			m_AttackAnimation.Add(new Rectangle(492, 0, 245, 171));
			m_AttackAnimation.Add(new Rectangle(738, 0, 245, 171));
			m_AttackAnimation.Add(new Rectangle(0, 172, 245, 171));
			m_AttackAnimation.Add(new Rectangle(246, 172, 245, 171));
			m_AttackAnimation.Add(new Rectangle(492, 172, 245, 171));
			m_AttackAnimation.Add(new Rectangle(738, 172, 245, 171));
			m_AttackAnimation.Add(new Rectangle(0, 0, 245, 171));
		}
		if (m_RiseAnimation == null)
		{
			m_RiseAnimation = new List<Rectangle>();
			m_RiseAnimation.Add(new Rectangle(0, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(160, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(320, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(480, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(640, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(800, 344, 159, 175));
			m_RiseAnimation.Add(new Rectangle(0, 520, 159, 175));
			m_RiseAnimation.Add(new Rectangle(160, 520, 159, 175));
		}
		if (m_RiseFarAnimation == null)
		{
			if (!UseFins)
			{
				m_RiseFarAnimation = new List<Rectangle>();
				m_RiseFarAnimation.Add(new Rectangle(0, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(44, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(88, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(132, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(176, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(220, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(264, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(308, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(352, 885, 43, 69));
				m_RiseFarAnimation.Add(new Rectangle(396, 885, 43, 69));
			}
			else
			{
				m_RiseFarAnimation = new List<Rectangle>();
				m_RiseFarAnimation.Add(new Rectangle(0, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(52, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(104, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(156, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(208, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(260, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(312, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(364, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(416, 955, 51, 69));
				m_RiseFarAnimation.Add(new Rectangle(468, 955, 51, 69));
			}
		}
		if (m_DeathAnimation == null)
		{
			m_DeathAnimation = new List<Rectangle>();
			m_DeathAnimation.Add(new Rectangle(0, 474, 219, 151));
			m_DeathAnimation.Add(new Rectangle(220, 474, 219, 151));
			m_DeathAnimation.Add(new Rectangle(440, 474, 219, 151));
			m_DeathAnimation.Add(new Rectangle(660, 474, 219, 151));
			m_DeathAnimation.Add(new Rectangle(0, 626, 219, 151));
			m_DeathAnimation.Add(new Rectangle(220, 626, 219, 151));
			m_DeathAnimation.Add(new Rectangle(440, 626, 219, 151));
			m_DeathAnimation.Add(new Rectangle(660, 626, 219, 151));
		}
		if (UseFins)
		{
			if (m_FinRiseAnimation == null)
			{
				m_FinRiseAnimation = new List<Rectangle>();
				m_FinRiseAnimation.Add(new Rectangle(320, 520, 62, 20));
				m_FinRiseAnimation.Add(new Rectangle(383, 520, 65, 52));
				m_FinRiseAnimation.Add(new Rectangle(449, 520, 69, 91));
				m_FinRiseAnimation.Add(new Rectangle(519, 520, 69, 100));
				m_FinRiseAnimation.Add(new Rectangle(589, 520, 73, 74));
				m_FinRiseAnimation.Add(new Rectangle(663, 520, 63, 79));
				m_FinRiseAnimation.Add(new Rectangle(727, 520, 68, 83));
				m_FinRiseAnimation.Add(new Rectangle(796, 520, 64, 84));
				if (FinOffsets == null)
				{
					FinOffsets = new List<Vector2>();
					FinOffsets.Add(new Vector2(-250f, 195f));
					FinOffsets.Add(new Vector2(-260f, 105f));
					FinOffsets.Add(new Vector2(-280f, -120f));
					FinOffsets.Add(new Vector2(-193f, -265f));
					FinOffsets.Add(new Vector2(-35f, -225f));
					FinOffsets.Add(new Vector2(-90f, -247f));
					FinOffsets.Add(new Vector2(-115f, -253f));
					FinOffsets.Add(new Vector2(-100f, -260f));
				}
			}
			if (m_FinAttackAnimation == null)
			{
				m_FinAttackAnimation = new List<Rectangle>();
				m_FinAttackAnimation.Add(new Rectangle(320, 621, 64, 83));
				m_FinAttackAnimation.Add(new Rectangle(385, 621, 64, 83));
				m_FinAttackAnimation.Add(new Rectangle(450, 621, 70, 88));
				m_FinAttackAnimation.Add(new Rectangle(521, 621, 68, 86));
				m_FinAttackAnimation.Add(new Rectangle(590, 621, 66, 80));
				m_FinAttackAnimation.Add(new Rectangle(657, 621, 72, 71));
				m_FinAttackAnimation.Add(new Rectangle(730, 621, 75, 75));
				m_FinAttackAnimation.Add(new Rectangle(806, 621, 64, 83));
				if (FinAttackOffsets == null)
				{
					FinAttackOffsets = new List<Vector2>();
					FinAttackOffsets.Add(new Vector2(-110f, -260f));
					FinAttackOffsets.Add(new Vector2(-95f, -240f));
					FinAttackOffsets.Add(new Vector2(65f, -160f));
					FinAttackOffsets.Add(new Vector2(60f, -140f));
					FinAttackOffsets.Add(new Vector2(-215f, -255f));
					FinAttackOffsets.Add(new Vector2(-470f, -50f));
					FinAttackOffsets.Add(new Vector2(-460f, -60f));
					FinAttackOffsets.Add(new Vector2(-270f, -210f));
				}
			}
		}
		if (SerpentDyingHeadFinRects == null)
		{
			SerpentDyingHeadFinRects = new List<Rectangle>();
			SerpentDyingHeadFinRects.Add(new Rectangle(521, 708, 64, 83));
			SerpentDyingHeadFinRects.Add(new Rectangle(586, 708, 64, 83));
			SerpentDyingHeadFinRects.Add(new Rectangle(651, 708, 78, 80));
			SerpentDyingHeadFinRects.Add(new Rectangle(730, 708, 89, 62));
			SerpentDyingHeadFinRects.Add(new Rectangle(820, 708, 76, 49));
			SerpentDyingHeadFinRects.Add(Rectangle.Empty);
			SerpentDyingHeadFinRects.Add(Rectangle.Empty);
			SerpentDyingHeadFinRects.Add(Rectangle.Empty);
		}
		if (SerpentDyingHeadFinDrawOrg == null)
		{
			SerpentDyingHeadFinDrawOrg = new List<Vector2>();
			SerpentDyingHeadFinDrawOrg.Add(new Vector2(79f, 171f));
			SerpentDyingHeadFinDrawOrg.Add(new Vector2(82f, 167f));
			SerpentDyingHeadFinDrawOrg.Add(new Vector2(14.8f, 130f));
			SerpentDyingHeadFinDrawOrg.Add(new Vector2(0f, 92f));
			SerpentDyingHeadFinDrawOrg.Add(new Vector2(-22f, 47f));
			SerpentDyingHeadFinDrawOrg.Add(Vector2.Zero);
			SerpentDyingHeadFinDrawOrg.Add(Vector2.Zero);
			SerpentDyingHeadFinDrawOrg.Add(Vector2.Zero);
		}
		if (SerpentDyingBodyFinRects == null)
		{
			SerpentDyingBodyFinRects = new List<Rectangle>();
			SerpentDyingBodyFinRects.Add(new Rectangle(521, 792, 16, 17));
			SerpentDyingBodyFinRects.Add(new Rectangle(538, 792, 16, 17));
			SerpentDyingBodyFinRects.Add(new Rectangle(555, 792, 14, 16));
			SerpentDyingBodyFinRects.Add(new Rectangle(570, 792, 12, 10));
			SerpentDyingBodyFinRects.Add(Rectangle.Empty);
			SerpentDyingBodyFinRects.Add(Rectangle.Empty);
			SerpentDyingBodyFinRects.Add(Rectangle.Empty);
			SerpentDyingBodyFinRects.Add(Rectangle.Empty);
		}
		if (SerpentDyingBodyFinDrawOrg == null)
		{
			SerpentDyingBodyFinDrawOrg = new List<Vector2>();
			SerpentDyingBodyFinDrawOrg.Add(new Vector2(60f, 20f));
			SerpentDyingBodyFinDrawOrg.Add(new Vector2(60f, 20f));
			SerpentDyingBodyFinDrawOrg.Add(new Vector2(60f, 15f));
			SerpentDyingBodyFinDrawOrg.Add(new Vector2(60f, 10f));
			SerpentDyingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentDyingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentDyingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentDyingBodyFinDrawOrg.Add(Vector2.Zero);
		}
		if (SerpentRisingHeadFinRects == null)
		{
			SerpentRisingHeadFinRects = new List<Rectangle>();
			SerpentRisingHeadFinRects.Add(new Rectangle(320, 520, 62, 20));
			SerpentRisingHeadFinRects.Add(new Rectangle(383, 520, 65, 52));
			SerpentRisingHeadFinRects.Add(new Rectangle(449, 520, 69, 91));
			SerpentRisingHeadFinRects.Add(new Rectangle(519, 520, 69, 100));
			SerpentRisingHeadFinRects.Add(new Rectangle(589, 520, 73, 74));
			SerpentRisingHeadFinRects.Add(new Rectangle(663, 520, 63, 79));
			SerpentRisingHeadFinRects.Add(new Rectangle(727, 520, 68, 83));
			SerpentRisingHeadFinRects.Add(new Rectangle(796, 520, 64, 84));
		}
		if (SerpentRisingHeadFinDrawOrg == null)
		{
			SerpentRisingHeadFinDrawOrg = new List<Vector2>();
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(115f, 20f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(120f, 52f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(130f, 124f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(95f, 176f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(48f, 165f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(70f, 169f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(74f, 172f));
			SerpentRisingHeadFinDrawOrg.Add(new Vector2(72f, 174f));
		}
		if (SerpentRisingBodyFinRects == null)
		{
			SerpentRisingBodyFinRects = new List<Rectangle>();
			SerpentRisingBodyFinRects.Add(Rectangle.Empty);
			SerpentRisingBodyFinRects.Add(Rectangle.Empty);
			SerpentRisingBodyFinRects.Add(Rectangle.Empty);
			SerpentRisingBodyFinRects.Add(new Rectangle(861, 520, 15, 16));
			SerpentRisingBodyFinRects.Add(new Rectangle(877, 520, 14, 15));
			SerpentRisingBodyFinRects.Add(new Rectangle(892, 520, 16, 17));
			SerpentRisingBodyFinRects.Add(new Rectangle(909, 520, 17, 17));
			SerpentRisingBodyFinRects.Add(new Rectangle(927, 520, 16, 17));
		}
		if (SerpentRisingBodyFinDrawOrg == null)
		{
			SerpentRisingBodyFinDrawOrg = new List<Vector2>();
			SerpentRisingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentRisingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentRisingBodyFinDrawOrg.Add(Vector2.Zero);
			SerpentRisingBodyFinDrawOrg.Add(new Vector2(62f, 20f));
			SerpentRisingBodyFinDrawOrg.Add(new Vector2(57f, 18f));
			SerpentRisingBodyFinDrawOrg.Add(new Vector2(55f, 21f));
			SerpentRisingBodyFinDrawOrg.Add(new Vector2(55f, 20f));
			SerpentRisingBodyFinDrawOrg.Add(new Vector2(55f, 20f));
		}
		if (SerpentAttackingHeadFinRects == null)
		{
			SerpentAttackingHeadFinRects = new List<Rectangle>();
			SerpentAttackingHeadFinRects.Add(new Rectangle(320, 621, 64, 83));
			SerpentAttackingHeadFinRects.Add(new Rectangle(385, 621, 64, 83));
			SerpentAttackingHeadFinRects.Add(new Rectangle(450, 621, 70, 88));
			SerpentAttackingHeadFinRects.Add(new Rectangle(521, 621, 68, 86));
			SerpentAttackingHeadFinRects.Add(new Rectangle(590, 621, 66, 80));
			SerpentAttackingHeadFinRects.Add(new Rectangle(657, 621, 72, 71));
			SerpentAttackingHeadFinRects.Add(new Rectangle(730, 621, 75, 75));
			SerpentAttackingHeadFinRects.Add(new Rectangle(806, 621, 64, 83));
			SerpentAttackingHeadFinRects.Add(new Rectangle(320, 621, 64, 83));
		}
		if (SerpentAttackingHeadFinDrawOrg == null)
		{
			SerpentAttackingHeadFinDrawOrg = new List<Vector2>();
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(70f, 173f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(68f, 164f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(11f, 140f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(7f, 136f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(108f, 173f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(188f, 103f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(180f, 115f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(125f, 157f));
			SerpentAttackingHeadFinDrawOrg.Add(new Vector2(75f, 171f));
		}
		if (SerpentAttackingBodyFinRects == null)
		{
			SerpentAttackingBodyFinRects = new List<Rectangle>();
			SerpentAttackingBodyFinRects.Add(new Rectangle(320, 705, 16, 17));
			SerpentAttackingBodyFinRects.Add(new Rectangle(337, 705, 15, 15));
			SerpentAttackingBodyFinRects.Add(new Rectangle(353, 705, 20, 10));
			SerpentAttackingBodyFinRects.Add(new Rectangle(374, 705, 16, 11));
			SerpentAttackingBodyFinRects.Add(new Rectangle(391, 705, 17, 21));
			SerpentAttackingBodyFinRects.Add(new Rectangle(409, 705, 39, 26));
			SerpentAttackingBodyFinRects.Add(new Rectangle(449, 710, 39, 25));
			SerpentAttackingBodyFinRects.Add(new Rectangle(489, 710, 30, 17));
			SerpentAttackingBodyFinRects.Add(new Rectangle(489, 710, 30, 17));
		}
		if (SerpentAttackingBodyFinDrawOrg == null)
		{
			SerpentAttackingBodyFinDrawOrg = new List<Vector2>();
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(53f, 20f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(55f, 20f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(58f, 17f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(55f, 17f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(58f, 20f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(61f, 26f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(61f, 25f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(52f, 20f));
			SerpentAttackingBodyFinDrawOrg.Add(new Vector2(50f, 20f));
		}
		if (SerpentSlicingHeadFinRects == null)
		{
			SerpentSlicingHeadFinRects = new List<Rectangle>();
			SerpentSlicingHeadFinRects.Add(new Rectangle(320, 621, 64, 83));
		}
		if (SerpentSlicingHeadFinDrawOrg == null)
		{
			SerpentSlicingHeadFinDrawOrg = new List<Vector2>();
			SerpentSlicingHeadFinDrawOrg.Add(new Vector2(75f, 173f));
		}
		if (SerpentSlicingBodyFinRects == null)
		{
			SerpentSlicingBodyFinRects = new List<Rectangle>();
			SerpentSlicingBodyFinRects.Add(Rectangle.Empty);
		}
		if (SerpentSlicingBodyFinDrawOrg == null)
		{
			SerpentSlicingBodyFinDrawOrg = new List<Vector2>();
			SerpentSlicingBodyFinDrawOrg.Add(Vector2.Zero);
		}
	}
}

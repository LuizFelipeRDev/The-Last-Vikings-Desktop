using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Whale;

internal class WhaleData
{
	public static List<Rectangle> m_AttackAnimation;

	public static List<Rectangle> m_AttackAnimationFinish;

	public static List<Rectangle> WhaleAttackMouthRectsStart;

	public static List<Rectangle> WhaleAttackMouthRectsFinish;

	public static List<Rectangle> WhaleArmorRectsStart;

	public static List<Rectangle> WhaleArmorRectsFinish;

	public static List<Rectangle> WhaleHarnessRectsStart;

	public static List<Rectangle> WhaleHarnessRectsFinish;

	public static List<Vector2> WhaleAttackMouthDrawOrgStart;

	public static List<Vector2> WhaleAttackMouthDrawOrgFinish;

	public static List<Vector2> WhaleArmorDrawOrgStart;

	public static List<Vector2> WhaleArmorDrawOrgFinish;

	public static List<Vector2> WhaleHarnessDrawOrgStart;

	public static List<Vector2> WhaleHarnessDrawOrgFinish;

	public WhaleData()
	{
		if (m_AttackAnimation == null)
		{
			m_AttackAnimation = new List<Rectangle>();
			m_AttackAnimation.Add(new Rectangle(0, 0, 240, 174));
			m_AttackAnimation.Add(new Rectangle(241, 0, 240, 174));
			m_AttackAnimation.Add(new Rectangle(482, 0, 240, 174));
			m_AttackAnimation.Add(new Rectangle(723, 0, 240, 174));
			m_AttackAnimation.Add(new Rectangle(0, 175, 240, 174));
			m_AttackAnimation.Add(new Rectangle(241, 175, 240, 174));
			m_AttackAnimation.Add(new Rectangle(482, 175, 240, 174));
			m_AttackAnimation.Add(new Rectangle(723, 175, 240, 174));
		}
		if (m_AttackAnimationFinish == null)
		{
			m_AttackAnimationFinish = new List<Rectangle>();
			m_AttackAnimationFinish.Add(new Rectangle(0, 350, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(277, 350, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(554, 350, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(0, 523, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(277, 523, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(554, 523, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(0, 696, 276, 172));
			m_AttackAnimationFinish.Add(new Rectangle(277, 696, 276, 172));
		}
		if (WhaleAttackMouthRectsStart == null)
		{
			WhaleAttackMouthRectsStart = new List<Rectangle>();
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(Rectangle.Empty);
			WhaleAttackMouthRectsStart.Add(new Rectangle(831, 350, 102, 103));
		}
		if (WhaleAttackMouthDrawOrgStart == null)
		{
			WhaleAttackMouthDrawOrgStart = new List<Vector2>();
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgStart.Add(new Vector2(81f, 105f));
		}
		if (WhaleAttackMouthRectsFinish == null)
		{
			WhaleAttackMouthRectsFinish = new List<Rectangle>();
			WhaleAttackMouthRectsFinish.Add(new Rectangle(831, 454, 101, 103));
			WhaleAttackMouthRectsFinish.Add(new Rectangle(831, 558, 114, 66));
			WhaleAttackMouthRectsFinish.Add(Rectangle.Empty);
			WhaleAttackMouthRectsFinish.Add(Rectangle.Empty);
			WhaleAttackMouthRectsFinish.Add(Rectangle.Empty);
			WhaleAttackMouthRectsFinish.Add(Rectangle.Empty);
			WhaleAttackMouthRectsFinish.Add(Rectangle.Empty);
		}
		if (WhaleAttackMouthDrawOrgFinish == null)
		{
			WhaleAttackMouthDrawOrgFinish = new List<Vector2>();
			WhaleAttackMouthDrawOrgFinish.Add(new Vector2(81f, 105f));
			WhaleAttackMouthDrawOrgFinish.Add(new Vector2(101f, 68f));
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
			WhaleAttackMouthDrawOrgFinish.Add(Vector2.Zero);
		}
		if (WhaleArmorRectsStart == null)
		{
			WhaleArmorRectsStart = new List<Rectangle>();
			WhaleArmorRectsStart.Add(new Rectangle(0, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(229, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(458, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(687, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(687, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(687, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(687, 0, 228, 173));
			WhaleArmorRectsStart.Add(new Rectangle(687, 0, 228, 173));
		}
		if (WhaleArmorDrawOrgStart == null)
		{
			WhaleArmorDrawOrgStart = new List<Vector2>();
			WhaleArmorDrawOrgStart.Add(new Vector2(120f, 178f));
			WhaleArmorDrawOrgStart.Add(new Vector2(118f, 185f));
		}
		if (WhaleArmorRectsFinish == null)
		{
			WhaleArmorRectsFinish = new List<Rectangle>();
			WhaleArmorRectsFinish.Add(new Rectangle(687, 0, 228, 173));
			WhaleArmorRectsFinish.Add(new Rectangle(0, 174, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(208, 174, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(416, 174, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(624, 174, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(0, 324, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(0, 324, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(0, 324, 207, 149));
			WhaleArmorRectsFinish.Add(new Rectangle(0, 324, 207, 149));
		}
		if (WhaleArmorDrawOrgFinish == null)
		{
			WhaleArmorDrawOrgFinish = new List<Vector2>();
			WhaleArmorDrawOrgFinish.Add(new Vector2(123f, 180f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(128f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(128f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(128f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(128f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(125f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(125f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(125f, 155f));
			WhaleArmorDrawOrgFinish.Add(new Vector2(125f, 155f));
		}
		if (WhaleHarnessRectsStart == null)
		{
			WhaleHarnessRectsStart = new List<Rectangle>();
			WhaleHarnessRectsStart.Add(new Rectangle(0, 869, 90, 56));
			WhaleHarnessRectsStart.Add(new Rectangle(91, 869, 90, 56));
			WhaleHarnessRectsStart.Add(new Rectangle(182, 869, 90, 56));
			WhaleHarnessRectsStart.Add(Rectangle.Empty);
			WhaleHarnessRectsStart.Add(Rectangle.Empty);
			WhaleHarnessRectsStart.Add(Rectangle.Empty);
			WhaleHarnessRectsStart.Add(Rectangle.Empty);
			WhaleHarnessRectsStart.Add(Rectangle.Empty);
		}
		if (WhaleHarnessDrawOrgStart == null)
		{
			WhaleHarnessDrawOrgStart = new List<Vector2>();
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
			WhaleHarnessDrawOrgStart.Add(new Vector2(15f, 105f));
		}
		if (WhaleHarnessRectsFinish == null)
		{
			WhaleHarnessRectsFinish = new List<Rectangle>();
			WhaleHarnessRectsFinish.Add(Rectangle.Empty);
			WhaleHarnessRectsFinish.Add(new Rectangle(0, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(93, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(186, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(279, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(372, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(372, 961, 92, 63));
			WhaleHarnessRectsFinish.Add(new Rectangle(372, 961, 92, 63));
		}
		if (WhaleHarnessDrawOrgFinish == null)
		{
			WhaleHarnessDrawOrgFinish = new List<Vector2>();
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
			WhaleHarnessDrawOrgFinish.Add(new Vector2(17f, 107f));
		}
	}
}

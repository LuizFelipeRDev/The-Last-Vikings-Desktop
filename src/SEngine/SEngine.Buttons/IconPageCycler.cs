using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Buttons;

public class IconPageCycler
{
	private int Page;

	public GameObject ArrowAlpha;

	private GameObject[] IconsGhostCopy;

	private GameObject UpOrLeftArrowGhostCopy;

	private GameObject DownOrRightArrow_GhostCopy;

	private Vector2 PosMultiplier;

	private LerpHandler_Float CycleLerper;

	public bool PageIsCycling;

	private Vector2 FullLength;

	private int IconsPerPage;

	private Vector2 IconSize;

	private bool ScrollingBackNotForward;

	private bool AllAlphasAtZeroCanSkipLerpThisFrame;

	private Vector2[] PositionsForIcons;

	private float[] AlphaMultipliersForIcons;

	private int[] ArrayIDForIcon;

	private int RowCount;

	private Vector2 RowOffset;

	public IconPageCycler(GameObject[] _Icons, bool IsVertical, GameObject _UpOrLeftArrow, GameObject _DownOrRightArrow, int _IconsPerPage, Vector2 Position, bool PositionIsFirstArrow_NotCentre, float GapBetweenIcons, float ExtraGapBetweenArrows, int _RowCount = 1)
	{
		RowCount = _RowCount;
		Vector2 vector = Vector2.Zero;
		Vector2 vector2 = Position;
		ArrowAlpha = new GameObject();
		AllAlphasAtZeroCanSkipLerpThisFrame = false;
		IconsPerPage = _IconsPerPage;
		CycleLerper = new LerpHandler_Float();
		CycleLerper.EaseInSpeed = 1f;
		DownOrRightArrow_GhostCopy = _DownOrRightArrow;
		UpOrLeftArrowGhostCopy = _UpOrLeftArrow;
		IconsGhostCopy = _Icons;
		PageIsCycling = false;
		FullLength = Position;
		UpOrLeftArrowGhostCopy.vLocation = Position;
		PosMultiplier = new Vector2(1f, 0f);
		if (IsVertical)
		{
			PosMultiplier = new Vector2(0f, 1f);
		}
		Vector2 vector3 = new Vector2(UpOrLeftArrowGhostCopy.DrawRect.Width, UpOrLeftArrowGhostCopy.DrawRect.Height) * new Vector2(UpOrLeftArrowGhostCopy.scale, UpOrLeftArrowGhostCopy.scale);
		vector3 *= PosMultiplier * Sengine.ScreenRatioUpwardsMultiplier;
		Position += vector3 * 0.5f;
		Position += new Vector2(ExtraGapBetweenArrows, ExtraGapBetweenArrows) * PosMultiplier * Sengine.ScreenRatioUpwardsMultiplier;
		IconSize = Vector2.Zero;
		if (IconsGhostCopy.Length != 0)
		{
			vector = IconsGhostCopy[0].scale * new Vector2(IconsGhostCopy[0].DrawRect.Width, IconsGhostCopy[0].DrawRect.Height);
			IconSize = vector * PosMultiplier;
			IconSize.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
		Position += new Vector2(GapBetweenIcons, GapBetweenIcons) * PosMultiplier * Sengine.ScreenRatioUpwardsMultiplier;
		for (int i = 0; i < IconsPerPage; i++)
		{
			Position += IconSize * 0.5f;
			if (i < IconsGhostCopy.Length)
			{
				IconsGhostCopy[i].vLocation = Position;
				for (int j = i + IconsPerPage; j < IconsGhostCopy.Length; j += IconsPerPage)
				{
					IconsGhostCopy[j].vLocation = Position;
				}
			}
			Position += IconSize * 0.5f;
			Position += new Vector2(GapBetweenIcons, GapBetweenIcons) * PosMultiplier * Sengine.ScreenRatioUpwardsMultiplier;
		}
		Position += vector3 * 0.5f;
		Position += new Vector2(ExtraGapBetweenArrows, ExtraGapBetweenArrows) * PosMultiplier * Sengine.ScreenRatioUpwardsMultiplier;
		DownOrRightArrow_GhostCopy.vLocation = Position;
		FullLength = Position - FullLength;
		IconSize += new Vector2(GapBetweenIcons, GapBetweenIcons) * PosMultiplier;
		PositionsForIcons = new Vector2[IconsPerPage * RowCount];
		AlphaMultipliersForIcons = new float[IconsPerPage * RowCount];
		ArrayIDForIcon = new int[IconsPerPage * RowCount];
		if (!PositionIsFirstArrow_NotCentre)
		{
			Vector2 vector4 = vector2 - Position;
			vector4 *= 0.5f;
			for (int k = 0; k < IconsGhostCopy.Length; k++)
			{
				IconsGhostCopy[k].vLocation += vector4;
			}
			UpOrLeftArrowGhostCopy.vLocation += vector4;
			DownOrRightArrow_GhostCopy.vLocation += vector4;
		}
		if (RowCount <= 1)
		{
			return;
		}
		Vector2 vector5 = new Vector2(PosMultiplier.Y, PosMultiplier.X);
		RowOffset = vector5 * (vector + new Vector2(GapBetweenIcons, GapBetweenIcons));
		RowOffset *= Sengine.ScreenRatioUpwardsMultiplier;
		Vector2 rowOffset = RowOffset;
		int num = 0;
		int num2 = 0;
		for (int l = 0; l < IconsPerPage * RowCount; l++)
		{
			if (l < IconsGhostCopy.Length)
			{
				num++;
				if (num > IconsPerPage)
				{
					num2++;
					RowOffset += RowOffset;
					num = 0;
				}
				IconsGhostCopy[l].vLocation += RowOffset;
			}
		}
		RowOffset *= 0.75f;
		for (int m = 0; m < IconsPerPage * RowCount; m++)
		{
			if (m < IconsGhostCopy.Length)
			{
				IconsGhostCopy[m].vLocation -= RowOffset;
				for (int n = m + IconsPerPage * RowCount; n < IconsGhostCopy.Length; n += IconsPerPage * RowCount)
				{
					IconsGhostCopy[n].vLocation = IconsGhostCopy[m].vLocation;
				}
			}
		}
	}

	public bool UpdateIconPageCycler(Vector2[] MultiTouchTapArray, float DeltaTime, out int IconTapped, Vector2 Offset)
	{
		bool flag = false;
		ArrowAlpha.UpdateColours(DeltaTime);
		CycleLerper.UpdateLerpHandler(DeltaTime * 1.5f);
		bool flag2 = false;
		bool flag3 = false;
		IconTapped = -1;
		if (!PageIsCycling)
		{
			for (int i = 0; i < MultiTouchTapArray.Length; i++)
			{
				if (!(MultiTouchTapArray[i].X >= 0f))
				{
					continue;
				}
				if (!flag)
				{
					flag = CheckCollision(UpOrLeftArrowGhostCopy, MultiTouchTapArray[i], Offset);
					if (flag)
					{
						flag2 = true;
					}
				}
				if (!flag)
				{
					flag = CheckCollision(DownOrRightArrow_GhostCopy, MultiTouchTapArray[i], Offset);
					if (flag)
					{
						flag3 = true;
					}
				}
				for (int j = 0; j < IconsGhostCopy.Length; j++)
				{
					if (!flag)
					{
						flag = CheckCollision(IconsGhostCopy[j], MultiTouchTapArray[i], Offset);
						if (flag)
						{
							IconTapped = j + IconsPerPage * Page;
						}
					}
				}
			}
			if (flag2 || flag3 || (AllAlphasAtZeroCanSkipLerpThisFrame && (flag2 || flag3)))
			{
				CyclePage(flag2);
			}
		}
		else if (CycleLerper.Value == CycleLerper.TargetValue)
		{
			SetNewPage();
		}
		return flag;
	}

	private void SetNewPage()
	{
		ArrowAlpha.SetAlpha(AlphaTargetOnly: true, 0.1f, 0f, 1f);
		AllAlphasAtZeroCanSkipLerpThisFrame = false;
		if (CycleLerper.Value > 0f)
		{
			Page--;
			if (Page < 0)
			{
				float num = IconsGhostCopy.Length / IconsPerPage;
				Page = IconsGhostCopy.Length / IconsPerPage;
				if (num % 1f == 0f && Page > 0)
				{
					Page--;
				}
			}
			CycleLerper.SetLerp(SetStartingSize: true, -1f, 0f, 3f, ForceResetSpeed: true);
		}
		else if (CycleLerper.Value < 0f)
		{
			Page++;
			if (Page >= IconsGhostCopy.Length / IconsPerPage)
			{
				Page = 0;
			}
			CycleLerper.SetLerp(SetStartingSize: true, 1f, 0f, 3f, ForceResetSpeed: true);
		}
		else
		{
			PageIsCycling = false;
		}
	}

	private void CyclePage(bool GoUp)
	{
		AllAlphasAtZeroCanSkipLerpThisFrame = false;
		PageIsCycling = true;
		if (GoUp)
		{
			CycleLerper.SetLerp(SetStartingSize: false, 0f, 1f, 2f);
			ScrollingBackNotForward = false;
		}
		else
		{
			CycleLerper.SetLerp(SetStartingSize: false, 0f, -1f, 2f);
			ScrollingBackNotForward = true;
		}
		ArrowAlpha.SetAlpha(AlphaTargetOnly: true, 0.1f, 1f, 0f);
	}

	private bool CheckCollision(GameObject GO, Vector2 TouchLocation, Vector2 Offset)
	{
		return MathStuff.CheckPointCollision(CollisionFromCentre: true, GO.vLocation + Offset, GO.scale, GO.DrawRect.Width, GO.DrawRect.Height, TouchLocation);
	}

	public void DrawIconPageCycler(SpriteBatch pointspritebatch, Texture2D SpriteSheetForIcons, Texture2D SpriteSheetForArrows, Vector2 Offset, out int[] _ArrayIDForIcon, out float[] _AlphaMultipliersForIcons, out Vector2[] _PositionsForIcons, bool DrawIcons, bool DrawArrows)
	{
		for (int i = 0; i < IconsPerPage * RowCount; i++)
		{
			PositionsForIcons[i] = Vector2.Zero;
			AlphaMultipliersForIcons[i] = -1f;
			ArrayIDForIcon[i] = -1;
		}
		if (DrawArrows)
		{
			UpOrLeftArrowGhostCopy.fAlpha = ArrowAlpha.fAlpha;
			DownOrRightArrow_GhostCopy.fAlpha = ArrowAlpha.fAlpha;
			UpOrLeftArrowGhostCopy.Draw(pointspritebatch, SpriteSheetForArrows, Offset);
			DownOrRightArrow_GhostCopy.Draw(pointspritebatch, SpriteSheetForArrows, Offset);
		}
		int num = Page * IconsPerPage;
		AllAlphasAtZeroCanSkipLerpThisFrame = true;
		for (int j = 0; j < IconsPerPage * RowCount; j++)
		{
			float num2 = 1f;
			Vector2 vector = FullLength * CycleLerper.Value;
			if (vector != Vector2.Zero)
			{
				float num3 = IconSize.Length();
				if (ScrollingBackNotForward)
				{
					Vector2 vector2 = j * IconSize;
					float num4 = (vector - vector2).Length();
					num4 = vector.Length() - vector2.Length();
					if (num4 > 0f && CycleLerper.Value < 0f)
					{
						num2 = ((!(num4 > num3)) ? ((num3 - num4) / num3) : 0f);
					}
				}
				else
				{
					float num5 = vector.Length();
					if (num5 > (float)(IconsPerPage - 1 - j) * num3 && CycleLerper.Value > 0f)
					{
						float num6 = num5 - (float)(IconsPerPage - 1 - j) * num3;
						num2 = ((!(num6 > num3)) ? ((num3 - num6) / num3) : 0f);
					}
				}
			}
			if (j + num < IconsGhostCopy.Length)
			{
				if (num2 > 0f)
				{
					AllAlphasAtZeroCanSkipLerpThisFrame = false;
				}
				PositionsForIcons[j] = IconsGhostCopy[j + num].vLocation + Offset + vector;
				AlphaMultipliersForIcons[j] = num2;
				ArrayIDForIcon[j] = j + num;
				if (DrawIcons)
				{
					IconsGhostCopy[j + num].fAlpha = num2;
					IconsGhostCopy[j + num].Draw(pointspritebatch, SpriteSheetForIcons, Offset + vector);
				}
			}
		}
		_PositionsForIcons = PositionsForIcons;
		_ArrayIDForIcon = ArrayIDForIcon;
		_AlphaMultipliersForIcons = AlphaMultipliersForIcons;
	}
}

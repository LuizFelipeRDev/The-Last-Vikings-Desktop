using Microsoft.Xna.Framework;

namespace SEngine.DragHandlers;

internal class DragHandler
{
	public Vector2 DragOffset;

	private Vector2 TopLeftPoint;

	private Vector2 BottomRightPoint;

	private float OverStretchDistance;

	private bool DragVertical;

	private bool DragHorizontal;

	public DragHandler(Vector2 _TopLeftPoint, Vector2 _BottomRightPoint, float _OverStretchDistance)
	{
		if (TopLeftPoint.X != _BottomRightPoint.X)
		{
			DragHorizontal = true;
		}
		else
		{
			DragHorizontal = false;
		}
		if (TopLeftPoint.Y != _BottomRightPoint.Y)
		{
			DragVertical = true;
		}
		else
		{
			DragVertical = false;
		}
		DragOffset = Vector2.Zero;
		TopLeftPoint = _TopLeftPoint;
		BottomRightPoint = _BottomRightPoint;
		OverStretchDistance = _OverStretchDistance;
	}
}

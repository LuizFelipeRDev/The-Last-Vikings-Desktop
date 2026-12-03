using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Icons;

namespace TinyNiceVikings.Utility;

internal sealed class SpecialStringToken
{
	public string stringObj = string.Empty;

	public GameObject icon = null;

	public IconData.SPRITE iconType;

	public Color color = Color.White;

	public float alpha = 1f;

	public float width = 0f;

	public float height = 0f;
}

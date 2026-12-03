using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Content;

public class TextureContainer
{
	public Texture2D ThisTexture;

	public string textureName;

	public TextureContainer(string _textureName)
	{
		textureName = _textureName;
	}
}

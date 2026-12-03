using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.HSVTintSystem;

public class HSVTintSystem_Batch
{
	public static Texture2D EmptyTexture;

	private GraphicsDevice device;

	private Effect effect;

	private SpriteBatch batch;

	public Vector4[] HSVArray = new Vector4[250];

	public SpriteBatch SpriteBatch => batch;

	public HSVTintSystem_Batch(GraphicsDevice device, ContentManager content)
	{
		this.device = device;
		effect = content.Load<Effect>("Shaders/HSVTintEffect");
		batch = new SpriteBatch(device);
	}

	public void SetHSVAIntoArray(HSVTintObject inObject)
	{
		HSVArray[inObject.HSVIndex] = new Vector4(inObject.HSVValue, inObject.MinMaxHue.Y);
	}

	public void Begin()
	{
		Matrix value = Matrix.CreateOrthographicOffCenter(0f, device.PresentationParameters.BackBufferWidth, device.PresentationParameters.BackBufferHeight, 0f, 0f, 1f);
		Matrix matrix = Matrix.CreateTranslation(-0.5f, -0.5f, 0f);
		effect.Parameters["HSVParamLists"].SetValue(HSVArray);
		effect.Parameters["Projection"].SetValue(value);
		batch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, effect);
	}

	public void End()
	{
		batch.End();
	}
}

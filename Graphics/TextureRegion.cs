using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Graphics;

public class TextureRegion
{
    public Texture2D Texture { get; init; }
    public Rectangle Region { get; init; }

    public int Width => Region.Width;
    public int Height => Region.Height;

    // Default value is (W, H) / 2
    public Vector2 Origin { get; set; }

    public TextureRegion(Texture2D texture, Rectangle region)
    {
        Texture = texture ?? throw new ArgumentNullException(nameof(texture));
        Region = region;
        Origin = new(Width / 2f, Height / 2f);
    }

    public TextureRegion(Texture2D texture, int x, int y, int width, int height)
        : this(texture, new Rectangle(x, y, width, height)) { }

    public void Draw(SpriteBatch batch, Vector2 position, Color color, float rotation = 0f, float scale = 1f, SpriteEffects effects = SpriteEffects.None, float layerDepth = 0f)
    {
        batch.Draw(Texture, position, Region, color, rotation, Origin, scale, effects, layerDepth);
    }

    public void Draw(SpriteBatch batch, Vector2 position, Color color, float rotation, Vector2 scale, SpriteEffects effects = SpriteEffects.None, float layerDepth = 0f)
    {
        batch.Draw(Texture, position, Region, color, rotation, Origin, scale, effects, layerDepth);
    }

    public void Draw(SpriteBatch batch, Vector2 position, Color color, float rotation, BaseLayers layer)
    {
        Draw(batch, position, color, rotation, 1f, SpriteEffects.None, (float)layer);
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Graphics;

public class Sprite(TextureRegion region)
{
    public static float GlobalScaleFactor { get; set; } = 1f;

    public TextureRegion Region { get; protected set; } = region ?? throw new ArgumentNullException(nameof(region));

    public Color Color { get; set; } = Color.White;

    public float Rotation { get; set; } = 0f;

    public float Scale { get; set; } = 1f;

    public SpriteEffects Effects { get; set; } = SpriteEffects.None;

    public float LayerDepth { get; set; } = 0f;

    public float Width => Region.Width * Scale * GlobalScaleFactor;
    public float Height => Region.Height * Scale * GlobalScaleFactor;

    public float RawWidth => Region.Width * Scale;
    public float RawHeight => Region.Height * Scale;

    public void Draw(SpriteBatch batch, Vector2 position)
    {
        Region.Draw(batch, position, Color, Rotation, Scale * GlobalScaleFactor, Effects, LayerDepth);
    }

    public virtual void Update(GameTime gameTime)
    {
        // Override this method in derived classes to implement custom update logic
    }

    public static Sprite FromAtlas(TextureAtlas atlas, int x, int y)
    {
        if (!atlas.GetRegion(x, y, out var region))
            throw new ArgumentOutOfRangeException($"Region coordinates ({x}, {y}) are out of bounds.");
        return new Sprite(region);
    }
}

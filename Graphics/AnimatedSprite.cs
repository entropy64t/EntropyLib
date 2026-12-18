using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Graphics;

public class AnimatedSprite : Sprite
{

    public AnimationController Animation { get; init; }

    public AnimatedSprite(AnimationController animation) : base(animation.CurrentAnimation.Frames[0])
    {
        Animation = animation.Clone() as AnimationController ?? throw new ArgumentNullException(nameof(animation));
        Animation.OnFrameChanged += () => Region = Animation.CurrentAnimation.Frame;
    }

    public override void Update(GameTime gameTime)
    {
        Animation.Update(gameTime);
    }

    public static AnimatedSprite FromAtlas(TextureAtlas atlas, string name)
    {
        if (!atlas.GetAnimationController(name, out var animation))
            throw new ArgumentOutOfRangeException($"Animation controller '{name}' doesnt exist.");
        return new AnimatedSprite(animation);
    }
}
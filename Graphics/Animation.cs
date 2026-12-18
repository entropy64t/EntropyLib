using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Graphics;

public class Animation(TextureRegion[] frames, TimeSpan delay) : ICloneable
{
    public enum AnimationUpdateResult
    {
        None,
        FrameChanged,
        Reset
    }

    public TextureRegion[] Frames { get; init; } = frames ?? throw new ArgumentNullException(nameof(frames));
    public TextureRegion Frame => Frames[frame];
    public int FrameIndex => frame;

    public TimeSpan Delay { get; set; } = delay;

    private TimeSpan elapsedTime = TimeSpan.Zero;
    private int frame = 0;

    public Action OnFrameChanged;

    public AnimationUpdateResult Update(GameTime gameTime)
    {
        elapsedTime += gameTime.ElapsedGameTime;
        if (elapsedTime < Delay) return AnimationUpdateResult.None;
        
        elapsedTime -= Delay;
        frame = (frame + 1) % Frames.Length;
        OnFrameChanged?.Invoke();
        return frame == 0 ? AnimationUpdateResult.Reset : AnimationUpdateResult.FrameChanged;
    }

    public void Reset() => SetFrame(0);

    public void SetFrame(int index)
    {
        if (index < 0 || index >= Frames.Length)
            throw new ArgumentOutOfRangeException(nameof(index), "Frame index is out of range.");
        frame = index;
        elapsedTime = TimeSpan.Zero;
        OnFrameChanged?.Invoke();
    }

    public object Clone() => new Animation((TextureRegion[])Frames.Clone(), Delay);
}

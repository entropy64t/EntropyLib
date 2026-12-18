using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Graphics;

public class AnimationController : ICloneable
{
    private readonly Dictionary<string, (Animation, string)> animations;

    private string current;
    private bool locked = false;

    public Animation CurrentAnimation => animations[current].Item1;
    public TextureRegion Frame => CurrentAnimation.Frame;
    public string CurrentAnimationName => current;

    public Action OnFrameChanged;

    public string RootName { get; private set; } = string.Empty;

    public AnimationController((Animation, string, string)[] animations)
    {
        if (animations == null || animations.Length == 0)
            throw new ArgumentException("Animations array cannot be null or empty.", nameof(animations));

        RootName = animations.Select(a => a.Item2)
                             .Select(a => a.Split('.')[0])
                             .Aggregate((a, b) => a == b ? a : throw new ArgumentException("All animations must have the same root name.", nameof(animations)));

        this.animations = new(animations.Select(a => new KeyValuePair<string, (Animation, string)>(a.Item2, (a.Item1, a.Item3))));
        foreach (var (_, (animation, _)) in this.animations)
        {
            animation.OnFrameChanged += () => OnFrameChanged?.Invoke();
        }
        current = animations[0].Item2;
    }

    public bool Update(GameTime gameTime)
    {
        var result = CurrentAnimation.Update(gameTime);
        if (result == Animation.AnimationUpdateResult.Reset)
        {
            locked = false;
            SetAnimation(animations[current].Item2);
        }
        return result != Animation.AnimationUpdateResult.None;
    }

    public void SetAnimation(string name)
    {
        name = name.Replace("*", RootName);

        if (current == name || locked) return; // No need to change if the index is the same, use reset for resetting

        Debug.WriteLine($"Change from {current} to {animations[current].Item2}");

        current = name;
        CurrentAnimation.Reset();
        OnFrameChanged?.Invoke();
    }

    public void LockAnimation(string name)
    {
        name = name.Replace("*", RootName);

        if (current == name || locked) return; // No need to change if the index is the same, use reset for resetting

        Debug.WriteLine($"Lock from {current} to {animations[current].Item2}");

        current = name;
        locked = true;
        CurrentAnimation.Reset();
        OnFrameChanged?.Invoke();
    }

    public void Sync(AnimationController other, string animation, string target)
    {
        ArgumentNullException.ThrowIfNull(other);

        animation = animation.Replace("*", RootName);
        target = target.Replace("*", other.RootName);

        if (animations[animation].Item1.Frames.Length != other.animations[target].Item1.Frames.Length)
            throw new ArgumentException("Animations must have the same number of frames to sync.", nameof(other));

        other.OnFrameChanged += () =>
        {
            if (other.CurrentAnimationName != target || CurrentAnimationName != animation) return;

            CurrentAnimation.SetFrame(other.CurrentAnimation.FrameIndex);
        };
    }

    public object Clone()
    {
        var anims = animations.Values.Select(a => a.Item1.Clone() as Animation);
        var copied = anims.Zip(animations.Keys, animations.Values.Select(v => v.Item2)).ToArray();
        return new AnimationController(copied);
    }
}

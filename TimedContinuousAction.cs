using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib;

public class TimedContinuousAction(TimeSpan cooldown, TimeSpan duration, Action action) : TimedAction(cooldown, action)
{
    public TimeSpan Duration { get; init; } = duration;

    private TimeSpan durationRemaining = TimeSpan.Zero;

    public bool IsOnDuration => durationRemaining > TimeSpan.Zero;

    public TimedContinuousAction(float cooldown, float duration, Action action) : this(TimeSpan.FromSeconds(cooldown), TimeSpan.FromSeconds(duration), action) { }

    public new void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        if (!IsOnDuration) return;

        durationRemaining -= gameTime.ElapsedGameTime;
        if (!IsOnDuration)
        {
            Reset();
        }
        else
        {
            Action?.Invoke();
        }
    }

    public new void Invoke()
    {
        if (IsOnCooldown) return;
        durationRemaining = Duration;

        Action?.Invoke();
    }

    public new string GetText(string name)
    {
        if (IsOnDuration) return $"{name}: ...";
        return base.GetText(name);
    }
}

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib;

public class TimedAction(TimeSpan cooldown, Action action)
{
    public TimeSpan Cooldown { get; init; } = cooldown;
    public Action Action { get; init; } = action;

    private TimeSpan cooldownRemaining = TimeSpan.Zero;
    public float CooldownRemaining => (float)cooldownRemaining.TotalSeconds;
    
    public bool IsOnCooldown => cooldownRemaining > TimeSpan.Zero;

    public TimedAction(float cooldown, Action action) : this(TimeSpan.FromSeconds(cooldown), action) { }

    public void Invoke()
    {
        if (IsOnCooldown) return;

        Reset();
        Action?.Invoke();
    }

    public void Update(GameTime gameTime)
    {
        cooldownRemaining -= gameTime.ElapsedGameTime;
    }

    public void Reset() => cooldownRemaining = Cooldown;

    public string GetText(string name) 
    {
        if (IsOnCooldown) return $"{name}: {CooldownRemaining:F1}";
        return $"{name}: READY";
    }
}

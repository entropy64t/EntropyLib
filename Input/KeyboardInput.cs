using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Input;

public class KeyboardInput
{
    public enum KeyState
    {
        Pressed,
        Released,
        Down
    }

    private KeyboardState current;
    private KeyboardState previous;

    private readonly Dictionary<(Keys, KeyState), Action> bindings = [];

    public KeyboardInput()
    {
        current = Keyboard.GetState();
        previous = new();
    }

    public void Update()
    {
        previous = current;
        current = Keyboard.GetState();

        UpdateBindings();
    }

    public bool IsKeyPressed(Keys key) => current.IsKeyDown(key) && !previous.IsKeyDown(key);
    public bool IsKeyReleased(Keys key) => !current.IsKeyDown(key) && previous.IsKeyDown(key);
    public bool IsKeyDown(Keys key) => current.IsKeyDown(key);

    public void Bind(Action callback, KeyState state, params Keys[] keys)
    {
        foreach (var key in keys)
        {
            if (!bindings.TryGetValue((key, state), out var action))
                bindings[(key, state)] = callback;
            else
                bindings[(key, state)] += callback;
        }
    }

    private void UpdateBindings()
    {
        // more efficient as |bindings| <= |keys|, usually |bindings| << |keys|
        foreach (var ((key, state), action) in bindings)
        {
            if (state == KeyState.Pressed && IsKeyPressed(key) || state == KeyState.Released && IsKeyReleased(key) || state == KeyState.Down && IsKeyDown(key))
                action?.Invoke();
        }
    }
}

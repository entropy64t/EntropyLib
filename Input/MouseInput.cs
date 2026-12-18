using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Input;

public class MouseInput
{
    public enum MouseButton
    {
        Left,
        Right,
        Middle,
        XButton1,
        XButton2
    }

    private MouseState current;
    private MouseState previous;

    private Dictionary<MouseButton, Action> bindings = [];

    public Point Position => current.Position;
    public Point Delta => current.Position - previous.Position;
    public bool Moving => Delta != Point.Zero;

    public int ScrollWheel => current.ScrollWheelValue;
    public int ScrollWheelDelta => current.ScrollWheelValue - previous.ScrollWheelValue;
    public bool Scrolling => ScrollWheelDelta != 0;

    public MouseInput()
    {
        current = Mouse.GetState();
        previous = new();
    }

    public void Update()
    {
        previous = current;
        current = Mouse.GetState();

        UpdateBindings();
    }

    public bool IsButtonPressed(MouseButton button) => GetButtonState(current, button) && !GetButtonState(previous, button);
    public bool IsButtonReleased(MouseButton button) => !GetButtonState(current, button) && GetButtonState(previous, button);
    public bool IsButtonDown(MouseButton button) => GetButtonState(current, button);

    public void Bind(Action callback, MouseButton button)
    {
        if (!bindings.TryGetValue(button, out var action))
            bindings[button] = callback;
        else
            bindings[button] += callback;
    }

    private static bool GetButtonState(MouseState state, MouseButton button) => button switch
    {
        MouseButton.Left => state.LeftButton == ButtonState.Pressed,
        MouseButton.Right => state.RightButton == ButtonState.Pressed,
        MouseButton.Middle => state.MiddleButton == ButtonState.Pressed,
        MouseButton.XButton1 => state.XButton1 == ButtonState.Pressed,
        MouseButton.XButton2 => state.XButton2 == ButtonState.Pressed,
        _ => throw new ArgumentOutOfRangeException(nameof(button), $"Mouse button {button} is not supported.")
    };

    private void UpdateBindings()
    {
        foreach (var (button, action) in bindings)
        {
            if (IsButtonPressed(button))
                action?.Invoke();
        }
    }
}

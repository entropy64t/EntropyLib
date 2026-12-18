using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib.Input;

public class InputManager
{
    public KeyboardInput Keyboard { get; init; } = new();
    public MouseInput Mouse { get; init; } = new();
    public void Update()
    {
        Keyboard.Update();
        Mouse.Update();
    }
}

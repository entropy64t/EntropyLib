using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntropyLib.Phys2D;

public interface IRigidbody : IGameObject
{
    public bool Enabled { get; }

    public bool Immobile { get; }

    public float Radius { get; }

    public void OnCollision(IRigidbody other);
}

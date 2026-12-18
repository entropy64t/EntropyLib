using EntropyLib.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EntropyLib.Phys2D;

public class CollisionSystem(float gridSpacing)
{
    // object, what layer im on, what layer i collide with
    private readonly Dictionary<IRigidbody, (byte, byte)> bodies = [];
    private readonly Dictionary<IRigidbody, (int, int)> position = [];
    private readonly Dictionary<(int, int), List<IRigidbody>> grid = [];

    // hash set so no repeats 
    private HashSet<IRigidbody> pendingDeletes = [];
    private readonly float gridSpacing = gridSpacing;

    private readonly static (int, int)[] cells = [(0, 0), (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1)];

    public IEnumerable<IRigidbody> Bodies => bodies.Keys; 

    public void Update(GameTime gameTime)
    {
        Debug.WriteLine($"Frame: {gameTime.TotalGameTime}");

        // 1. Rebuild grid
        grid.Clear();
        foreach (var body in bodies.Keys)
        {
            GridAdd(body);
        }

        // 2. Collide!!!!!
        foreach (var body in bodies.Keys)
        {
            var (x, y) = position[body];

            // check cells +-1 on x and y bcs 2R < s

            foreach (var (dx, dy) in cells)
            {
                var cell = (x + dx, y + dy);
                if (!grid.ContainsKey(cell)) continue;
                foreach (var collision in grid[cell])
                {
                    // check if layers match
                    if ((bodies[body].Item2 & bodies[collision].Item1) == 0) continue;

                    if (Collide(body, collision))
                    {
                        // COLLIDE
                        // throw new Exception("collide now pls!!!");
                        // Debug.WriteLine("collsion");
                        body.OnCollision(collision);
                    }
                }
            }
        }

        RemovePending();
    }

    public void AddBody(IRigidbody body, byte layer, byte collidesWith)
    {
        if (bodies.ContainsKey(body)) 
            throw new InvalidOperationException("Body already present");

        if (body.Radius > gridSpacing / 2) 
            throw new InvalidOperationException($"This CollisionSystem has a too thin grid for the object (Grid: {gridSpacing}, Object: {body.Radius})");

        bodies[body] = (layer, collidesWith);
    }

    public void RemoveBody(IRigidbody body)
    {
        if (!bodies.ContainsKey(body)) throw new InvalidOperationException("this dont exist here u stupid ass");
        pendingDeletes.Add(body);
    }

    private void RemovePending()
    {
        foreach (var body in pendingDeletes)
        {
            bodies.Remove(body);
            position.Remove(body);
            grid[ToGridPos(body.Position)].Remove(body); // this relies on cells not being massive for perf, but if cells are massive the whole sys is dead
        }
        pendingDeletes.Clear();
    }

    private void GridAdd(IRigidbody body)
    {
        var pos = ToGridPos(body.Position);
        if (!grid.ContainsKey(pos)) grid[pos] = [];

        grid[pos].Add(body);
        position[body] = pos;
    } 

    private (int, int) ToGridPos(Vector2 position) => ((int)MathF.Floor(position.X / gridSpacing), (int)MathF.Floor(position.Y / gridSpacing));

    private static bool Collide(IRigidbody a, IRigidbody b) => a != b && Distance2(a, b) < (a.Radius + b.Radius) * (a.Radius + b.Radius);

    private static float Distance2(IRigidbody a, IRigidbody b) => (a.Position - b.Position).LengthSquared();
}

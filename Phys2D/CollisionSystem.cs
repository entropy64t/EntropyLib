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
    private readonly Dictionary<IRigidbody, (byte, byte)> bodies = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<IRigidbody, (int, int)> position = [];
    private readonly Dictionary<(int, int), List<(IRigidbody body, byte layer)>> grid = [];

    public int Count => bodies.Count;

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
        foreach (var (body, (layer, _)) in bodies)
        {
            GridAdd(body, layer);
        }

        // 2. Collide!!!!!
        foreach (var body in bodies.Keys)
        {
            var (x, y) = position[body];
            var layer = bodies[body].Item2;
            var radius = body.Radius;
            var pos = body.Position;

            // check cells +-1 on x and y bcs 2R < s

            foreach (var (dx, dy) in cells)
            {
                var cell = (x + dx, y + dy);
                // todo opt it to trygetvalue
                if (!grid.TryGetValue(cell, out var potential)) continue;
                foreach (var collision in potential)
                {
                    // check if layers match, this is FAST
                    if ((layer & collision.layer) == 0) continue;

                    if (Collide(radius, pos, collision.body))
                    {
                        // COLLIDE
                        // throw new Exception("collide now pls!!!");
                        // Debug.WriteLine("collsion");
                        body.OnCollision(collision.body);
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
            
            position.Remove(body);
            grid[ToGridPos(body.Position)].Remove((body, bodies[body].Item1)); // this relies on cells not being massive for perf, but if cells are massive the whole sys is dead
            bodies.Remove(body);
        }
        pendingDeletes.Clear();
    }

    private void GridAdd(IRigidbody body, byte layer)
    {
        var pos = ToGridPos(body.Position);
        if (!grid.ContainsKey(pos)) grid[pos] = [];

        grid[pos].Add((body, layer));
        position[body] = pos;
    } 

    private (int, int) ToGridPos(Vector2 position) => ((int)MathF.Floor(position.X / gridSpacing), (int)MathF.Floor(position.Y / gridSpacing));

    private static bool Collide(float aRad, Vector2 aPos, IRigidbody b) => Distance2(aPos, b) < (aRad + b.Radius) * (aRad + b.Radius);

    private static float Distance2(Vector2 a, IRigidbody b) => (a - b.Position).LengthSquared();
}

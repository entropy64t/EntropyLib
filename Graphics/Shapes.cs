using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Diagnostics;

namespace EntropyLib.Graphics;

public static class Shapes
{
    private static Texture2D circle = null;

    public static void DrawLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, Color color, float thickness = 2f)
    {
        var pixel = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
        pixel.SetData((Color[])[Color.White]);
        var edge = end - start;
        float angle = (float)Math.Atan2(edge.Y, edge.X);
        float length = edge.Length();

        spriteBatch.Draw(
            pixel,
            start,
            null,
            color,
            angle,
            new Vector2(0f, 0.5f), // Center the origin vertically on the line
            new Vector2(length, thickness),
            SpriteEffects.None,
            0f
        );
    }

    private static void InitCircle(SpriteBatch spriteBatch, float radius)
    {
        var diameter = (int)MathF.Ceiling(radius * 2);

        circle = new Texture2D(
            spriteBatch.GraphicsDevice,
            diameter,
            diameter
        );

        var data = Enumerable.Repeat(
            Color.Transparent,
            diameter * diameter
        ).ToArray();

        var offset = diameter / 2;

        for (int x = 0; x < diameter; x++)
        {
            for (int y = 0; y < diameter; y++)
            {
                int dx = x - offset;
                int dy = y - offset;

                if (dx * dx + dy * dy > radius * radius) continue;

                data[y * diameter + x] = Color.White;
            }
        }

        circle.SetData(data);
    }

    public static void DrawCircle(SpriteBatch spriteBatch, Vector2 center, float radius, Color color)
    {
        if (circle is null)
        {
            InitCircle(spriteBatch, 1000);
        }

        spriteBatch.Draw(
            circle,
            center,
            null,
            color,
            0f,
            new Vector2(1000, 1000),
            radius / 1000f,
            SpriteEffects.None,
            0f
        );
    }

    public static bool IsPointNearSegment(Vector2 point, Vector2 start, Vector2 end, float thickness)
    {
        Vector2 segment = end - start;
        float lengthSquared = segment.LengthSquared();

        if (lengthSquared == 0)
            return Vector2.Distance(point, start) <= thickness;

        float t = Math.Clamp(
            Vector2.Dot(point - start, segment) / lengthSquared,
            0f, 1f
        );

        Vector2 closest = start + t * segment;

        return Vector2.DistanceSquared(point, closest) <= thickness * thickness;
    }
}

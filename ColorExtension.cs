using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntropyLib;

public static class ColorExtension
{
    public static Color FromHex(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("Hex string cannot be null or empty.", nameof(hex));
        hex = hex.TrimStart('#');
        if (hex.Length == 6)
        {
            // If the hex string is in the format RRGGBB, assume full opacity (FF) for alpha.
            hex = "FF" + hex;
        }
        else if (hex.Length != 8)
        {
            throw new ArgumentException("Hex string must be in the format RRGGBB or AARRGGBB.", nameof(hex));
        }
        byte a = Convert.ToByte(hex.Substring(0, 2), 16);
        byte r = Convert.ToByte(hex.Substring(2, 2), 16);
        byte g = Convert.ToByte(hex.Substring(4, 2), 16);
        byte b = Convert.ToByte(hex.Substring(6, 2), 16);
        return new Color(r, g, b, a);
    }
}

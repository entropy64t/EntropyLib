using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace EntropyLib.Graphics;

public class TextureAtlas
{
    private static Dictionary<string, TextureAtlas> loaded = [];
    private TextureRegion[,] regions;
    private Dictionary<string, Animation> animations = [];

    private Dictionary<string, AnimationController> animationControllers = [];

    public Texture2D Texture { get; private set; }

    private TextureAtlas() { }

    public bool GetRegion(int x, int y, [NotNullWhen(true)] out TextureRegion region)
    {
        if (x < 0 || x >= regions.GetLength(0) || y < 0 || y >= regions.GetLength(1))
            throw new ArgumentOutOfRangeException($"Region coordinates ({x}, {y}) are out of bounds.");

        region = regions[x, y];
        return regions[x, y] is not null;
    }

    public bool GetAnimation(string name, [NotNullWhen(true)] out Animation animation)
    {
        var result = animations.TryGetValue(name, out var anim);
        animation = anim.Clone() as Animation;
        return result;
    }

    public bool GetAnimationController(string name, [NotNullWhen(true)] out AnimationController animationController)
    {
        var result = animationControllers.TryGetValue(name, out var contoller);
        animationController = contoller.Clone() as AnimationController;
        return result;
    }

    public static TextureAtlas Load(ContentManager content, string fileName) {
        if (loaded.TryGetValue(fileName, out var existing)) return existing;

        string filePath = Path.Combine(content.RootDirectory, fileName);

        using var stream = TitleContainer.OpenStream(filePath);
        using var reader = XmlReader.Create(stream);
            
        var doc = XDocument.Load(reader);
        var root = doc.Root;

        var atlas = new TextureAtlas();

        atlas.LoadRegions(content, root);

        atlas.LoadAnimations(root);

        atlas.LoadControllers(root);

        return loaded[fileName] = atlas;
    }

    private void LoadRegions(ContentManager content, XElement root)
    {
        XElement meta = root.Element("Meta");
        int width = Convert.ToInt32(meta.Attribute("Width")?.Value ?? "0");
        int height = Convert.ToInt32(meta.Attribute("Height")?.Value ?? "0");
        int regionWidth = Convert.ToInt32(meta.Attribute("RegionWidth")?.Value ?? "0");
        int regionHeight = Convert.ToInt32(meta.Attribute("RegionHeight")?.Value ?? "0");

        string texturePath = root.Element("Texture").Attribute("Path")?.Value ?? throw new InvalidOperationException("Texture path not found in the texture atlas XML.");
        Texture = content.Load<Texture2D>(texturePath);

        var regions = (root.Element("Regions")?.Elements("Region")) ?? throw new InvalidOperationException("No regions found in the texture atlas XML.");

        int columns = width / regionWidth;
        int rows = height / regionHeight;
        this.regions = new TextureRegion[columns, rows];

        foreach (var region in regions)
        {
            int x = Convert.ToInt32(region.Attribute("X")?.Value ?? "0");
            int y = Convert.ToInt32(region.Attribute("Y")?.Value ?? "0");

            this.regions[x, y] = new TextureRegion(Texture, x * regionWidth, y * regionHeight, regionWidth, regionHeight);
        }
    }

    private void LoadAnimations(XElement root)
    {
        var animations = root.Element("Animations")?.Elements("Animation");
        if (animations is null) return;


        int i = 0;
        foreach (var animation in animations)
        {
            double delay = Convert.ToDouble(animation.Attribute("Delay")?.Value ?? "0");

            var frames = animation.Elements("Frame").ToArray();

            var frameRegions = new TextureRegion[frames.Length];
            for (int j = 0; j < frameRegions.Length; j++)
            {
                var frame = frames[j];
                int x = Convert.ToInt32(frame.Attribute("X")?.Value ?? "0");
                int y = Convert.ToInt32(frame.Attribute("Y")?.Value ?? "0");
                frameRegions[j] = regions[x, y];
            }

            var name = animation.Attribute("Name")?.Value;

            this.animations[name] = new Animation(frameRegions, TimeSpan.FromSeconds(delay));
            i++;
        }
    }

    private void LoadControllers(XElement root)
    {
        var controllers = root.Element("Animations")?.Elements("Controller");
        if (controllers is null) return;

        foreach (var controller in controllers)
        {
            var name = controller.Attribute("Name")?.Value;
            var anims = controller.Elements("Animation").Select(a => (
                animations[a.Attribute("Name")?.Value], 
                a.Attribute("Name")?.Value, 
                a.Attribute("Next")?.Value != "*" ? a.Attribute("Next")?.Value : a.Attribute("Name")?.Value)).ToArray();
            animationControllers[name] = new AnimationController(anims);
        }
    }
}
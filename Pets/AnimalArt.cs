readonly record struct PixelLayer(int X, int Y, string[] Rows)
{
    public PixelLayer Shift(int x, int y) => new(X + x, Y + y, Rows);
}

sealed record PixelFrame(bool EyesClosed, PixelLayer[] Layers);

sealed record PixelClip(double Step, params PixelFrame[] Frames);

static class AnimalArt
{
    private const string PaletteSymbols = "#abcd@ehHZv";
    private static readonly Color HeartColor = Color.FromArgb(230, 118, 144);
    private static readonly Color HeartShine = Color.FromArgb(255, 190, 202);
    private static readonly Color DreamColor = Color.FromArgb(137, 161, 206);
    private static readonly Color DustColor = Color.FromArgb(197, 187, 176);

    public static readonly PixelLayer Empty = Part(0, 0, "");
    public static PixelLayer Heart(int x, int y) => Part(x, y, "h.h\nhHh\n.h.");
    public static PixelLayer Dream(int x, int y) => Part(x, y, "ZZZ\n.Z.\nZZZ");
    public static PixelLayer Dust(int x, int y) => Part(x, y, ".v...v.\nv..v..v");
    public static PixelLayer Part(int x, int y, string pixels) => new(x, y, pixels.Split('\n'));
    public static PixelFrame Add(PixelFrame pose, params PixelLayer[] layers) =>
        new(pose.EyesClosed, [.. pose.Layers, .. layers]);
    public static PixelFrame Pose(params PixelLayer[] layers) => new(false, layers);
    public static PixelFrame Rest(params PixelLayer[] layers) => new(true, layers);

    public static PetDefinition Create(string id, string name, string special, double walkSpeed, double specialSpeed,
        int outline, int main, int shade, int light, int accent, int eyes, int eyelid,
        Dictionary<PetActivity, PixelClip> clips)
    {
        Color[] colors =
        [
            Rgb(outline), Rgb(main), Rgb(shade), Rgb(light), Rgb(accent), Rgb(eyes), Rgb(eyelid),
            HeartColor, HeartShine, DreamColor, DustColor,
        ];

        var frames = clips.ToDictionary(
            item => item.Key,
            item => item.Value.Frames.Select(Compile).ToArray());
        var specialClip = clips[PetActivity.Special];

        return new PetDefinition(id, name, special, walkSpeed, specialClip.Step * specialClip.Frames.Length, specialSpeed,
            (activity, elapsed) =>
            {
                PixelClip clip = clips[activity];
                int index = (int)(elapsed / clip.Step);
                return activity is PetActivity.Landing or PetActivity.Special
                    ? Math.Min(index, clip.Frames.Length - 1)
                    : index % clip.Frames.Length;
            },
            (graphics, activity, frame, direction, scale) =>
            {
                PixelRun[] runs = frames[activity][frame];
                var brushes = new SolidBrush?[colors.Length];
                try
                {
                    foreach (PixelRun run in runs)
                    {
                        brushes[run.Color] ??= new SolidBrush(colors[run.Color]);
                        int x = direction < 0 ? PetArt.Width - run.X - run.Length : run.X;
                        graphics.FillRectangle(brushes[run.Color]!, x * scale, run.Y * scale,
                            run.Length * scale, scale);
                    }
                }
                finally
                {
                    foreach (SolidBrush? brush in brushes)
                    {
                        brush?.Dispose();
                    }
                }
            });
    }

    private static PixelRun[] Compile(PixelFrame frame)
    {
        var pixels = new char[PetArt.Width, PetArt.Height];
        foreach (PixelLayer layer in frame.Layers)
        {
            for (int row = 0; row < layer.Rows.Length; row++)
            {
                int y = layer.Y + row;
                if (y < 0 || y >= PetArt.Height)
                {
                    continue;
                }

                for (int column = 0; column < layer.Rows[row].Length; column++)
                {
                    int x = layer.X + column;
                    char color = layer.Rows[row][column];
                    if (color != '.' && x >= 0 && x < PetArt.Width)
                    {
                        pixels[x, y] = color == '@' && frame.EyesClosed ? 'e' : color;
                    }
                }
            }
        }

        var runs = new List<PixelRun>();
        for (int y = 0; y < PetArt.Height; y++)
        {
            int x = 0;
            while (x < PetArt.Width)
            {
                char color = pixels[x, y];
                if (color == '\0')
                {
                    x++;
                    continue;
                }

                int start = x++;
                while (x < PetArt.Width && pixels[x, y] == color)
                {
                    x++;
                }

                int colorIndex = PaletteSymbols.IndexOf(color);
                if (colorIndex < 0)
                {
                    throw new InvalidOperationException($"Unknown sprite color '{color}'.");
                }

                runs.Add(new PixelRun(start, y, x - start, colorIndex));
            }
        }

        return runs.ToArray();
    }

    private static Color Rgb(int rgb) => Color.FromArgb(rgb >> 16, (rgb >> 8) & 255, rgb & 255);

    private readonly record struct PixelRun(int X, int Y, int Length, int Color);
}

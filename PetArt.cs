enum PetActivity
{
    Walking,
    Sitting,
    TailFlick,
    Grooming,
    Stretching,
    Sleeping,
    Petted,
}

static class PetArt
{
    public const int Width = 26;
    public const int Height = 25;
    private const int CatX = 3;

    private static readonly string[] Head =
    [
        "....##.........##...",
        "...#++#.......#++#..",
        "...#+o#......#+o+#..",
        "...#+++######++++#..",
        "...#+++++++++++++#..",
        "...#++@++++++@+++#..",
        "...#+++++++++++++#..",
        "...#++o++@+++o+++#..",
        "##..#+++ooo+++++#...",
    ];

    private static readonly string[] WalkingBody =
    [
        "#+#..##+++++++##....",
        ".#+###+++++++#......",
        "..##+++++++++#......",
        "...#+++++++++#......",
    ];

    private static readonly string[][] WalkingPaws =
    [
        ["...#++##++##+#......", "...####.###.##......"],
        ["..#++##++++##+#.....", "..####.....####....."],
        ["...#+++##++#........", "...####..###........"],
        ["....#++##++#........", "....####.###........"],
    ];

    private static readonly string[] SittingBody =
    [
        "##...##+++++++##....",
        "#+#..#+++++++#......",
        ".#+###+++++++#......",
        "..#+++++++++++#.....",
        "...#++++o+++++#.....",
        "....###########.....",
    ];

    // The last head row and the first three body rows contain the tail.
    private static readonly string[][] TailPoses =
    [
        [
            "....#+++ooo+++++#...",
            "##...##+++++++##....",
            "#+#..#+++++++#......",
            ".#+###+++++++#......",
        ],
        [
            "....#+++ooo+++++#...",
            ".....##+++++++##....",
            "##...#+++++++#......",
            "#+####+++++++#......",
        ],
    ];

    private static readonly string[] GroomingPaw =
    [
        ".##..",
        "#oo#.",
        "#o+#.",
        ".#+#.",
        "..##.",
    ];

    private static readonly string[] StretchCrouch =
    [
        "##......................",
        "#+#........##...##......",
        ".#+#......#++#.#++#.....",
        "..#+#######+o+#+o+#.....",
        "...#+++++++++++++++#....",
        "...#++++++++@++++@+#....",
        "...#+++++++++++++++#....",
        "...#+++++o++++o@o+#.....",
        "..#++#++++++++++++##....",
        "..#++####++++++++++#....",
        "..####...###########....",
    ];

    private static readonly string[] StretchExtended =
    [
        "##......................",
        "#+#.....................",
        ".#+#..#####.............",
        "..#+##+++++#............",
        "...#++++++++#..##...##..",
        "...#+++++++++##++#.#++#.",
        "...#++++++++++#+++#+o+#.",
        "...#+++++++++#++++++++#.",
        "...#++#++++++#++@@+@@+#.",
        "...#++##++++++#++o@++#..",
        "..#++#..######+#+++++###",
        "..#++#........##+++++++#",
        "..####..........########",
    ];

    private static readonly string[] SleepingBody =
    [
        "...........##...##..",
        "..........#++#.#++#.",
        "....####..#+++#+o+#.",
        "...#++++##++++++++#.",
        "..#++++++++@@++@@+#.",
        ".#+o+++++++o++@+++#.",
        ".#+++++++oo+ooo++#..",
        "..####++++++++++#...",
        "......##########....",
    ];

    private static readonly string[] Inhale =
    [
        "...######.#+++#+o+#.",
        "..#++++++#++++++++#.",
    ];

    private static readonly string[] Blink =
    [
        "...#+++++++++++++#..",
        "...#+@@+++++@@+++#..",
    ];

    private static readonly string[] HappyEyes =
    [
        "...#++@++++++@+++#..",
        "...#+@+@++++@+@++#..",
    ];

    private static readonly string[] Heart = [".h.h.", "hHhhh", "hhhhh", ".hhh.", "..h.."];
    private static readonly string[] SmallHeart = ["h.h", "hhh", ".h."];
    private static readonly string[] SleepZ = ["zzzz", "..z.", ".z..", "zzzz"];
    private static readonly string[] SmallZ = ["zzz", ".z.", "zzz"];

    public static int FrameAt(PetActivity activity, double seconds) => activity switch
    {
        PetActivity.Walking => (int)(seconds * 9) % WalkingPaws.Length,
        PetActivity.Sitting => seconds is >= 0.8 and < 0.95 ? 1 : 0,
        PetActivity.TailFlick => ((int)(seconds * 7) % 7) switch
        {
            1 or 4 => 1,
            2 or 3 => 2,
            _ => 0,
        },
        PetActivity.Grooming => ((int)(seconds * 6) % 5) switch
        {
            1 or 4 => 1,
            2 or 3 => 2,
            _ => 0,
        },
        PetActivity.Stretching => seconds switch
        {
            >= 0.42 and < 1.18 => 2,
            >= 0.15 and < 1.5 => 1,
            _ => 0,
        },
        PetActivity.Sleeping => (int)(seconds * 4) % 6,
        PetActivity.Petted => (int)(seconds * 8),
        _ => 0,
    };

    public static void Draw(Graphics graphics, PetActivity activity, int frame, int direction, int scale)
    {
        using var outline = new SolidBrush(Color.FromArgb(107, 55, 65));
        using var fur = new SolidBrush(Color.FromArgb(247, 158, 83));
        using var highlight = new SolidBrush(Color.FromArgb(255, 215, 155));
        using var face = new SolidBrush(Color.FromArgb(41, 27, 45));
        using var pink = new SolidBrush(Color.FromArgb(223, 72, 109));
        using var pinkHighlight = new SolidBrush(Color.FromArgb(255, 159, 183));
        using var blue = new SolidBrush(Color.FromArgb(102, 133, 199));

        void PaintRow(string row, int x, int y, bool flip = false)
        {
            for (int column = 0; column < row.Length; column++)
            {
                Brush? brush = row[column] switch
                {
                    '#' => outline,
                    '+' => fur,
                    'o' => highlight,
                    '@' => face,
                    'h' => pink,
                    'H' => pinkHighlight,
                    'z' => blue,
                    _ => null,
                };

                if (brush is not null)
                {
                    int pixel = flip ? row.Length - 1 - column : column;
                    graphics.FillRectangle(brush, (x + pixel) * scale, y * scale, scale, scale);
                }
            }
        }

        void PaintRows(string[] sprite, int x, int y, bool flip = false)
        {
            foreach (string row in sprite)
            {
                PaintRow(row, x, y++, flip);
            }
        }

        bool facingLeft = direction < 0;
        if (activity == PetActivity.Sleeping)
        {
            int top = Height - SleepingBody.Length;
            for (int row = 0; row < SleepingBody.Length; row++)
            {
                string pixels = frame < 3 && row is 2 or 3 ? Inhale[row - 2] : SleepingBody[row];
                PaintRow(pixels, CatX, top + row, facingLeft);
            }

            PaintRows(SleepZ, facingLeft ? 5 : 17, 12 - frame);
            if (frame >= 2)
            {
                PaintRows(SmallZ, facingLeft ? 1 : 22, 11 - frame);
            }

            return;
        }

        if (activity == PetActivity.Stretching && frame > 0)
        {
            string[] stretch = frame == 1 ? StretchCrouch : StretchExtended;
            PaintRows(stretch, (Width - stretch[0].Length) / 2, Height - stretch.Length, facingLeft);
            return;
        }

        bool walking = activity == PetActivity.Walking;
        string[] body = walking ? WalkingBody : SittingBody;
        int pawsHeight = walking ? WalkingPaws[frame].Length : 0;
        int headY = Height - Head.Length - body.Length - pawsHeight;
        string[]? eyes = activity switch
        {
            PetActivity.Petted => HappyEyes,
            PetActivity.Sitting when frame == 1 => Blink,
            PetActivity.Grooming when frame == 2 => Blink,
            _ => null,
        };
        string[]? tail = activity == PetActivity.TailFlick && frame > 0 ? TailPoses[frame - 1] : null;

        for (int row = 0; row < Head.Length; row++)
        {
            string pixels = row switch
            {
                5 or 6 when eyes is not null => eyes[row - 5],
                8 when tail is not null => tail[0],
                _ => Head[row],
            };
            PaintRow(pixels, CatX, headY + row, facingLeft);
        }

        int bodyY = headY + Head.Length;
        for (int row = 0; row < body.Length; row++)
        {
            string pixels = tail is not null && row < tail.Length - 1 ? tail[row + 1] : body[row];
            PaintRow(pixels, CatX, bodyY++, facingLeft);
        }

        if (walking)
        {
            foreach (string row in WalkingPaws[frame])
            {
                PaintRow(row, CatX, bodyY++, facingLeft);
            }
        }
        else if (activity == PetActivity.Grooming && frame > 0)
        {
            if (frame == 2)
            {
                PaintRow("h", facingLeft ? 13 : 12, headY + 7);
            }

            PaintRows(GroomingPaw, facingLeft ? 8 : 13, headY + (frame == 1 ? 10 : 7), facingLeft);
        }
        else if (activity == PetActivity.Petted)
        {
            PaintRows(Heart, 10, 7 - frame);
            if (frame >= 2)
            {
                PaintRows(SmallHeart, facingLeft ? 5 : 18, 10 - frame);
            }
        }
    }
}

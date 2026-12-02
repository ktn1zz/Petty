using static AnimalArt;

static class FrogArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(5, 16, """
            ....#########....
            ..##aaaaaaaaa##..
            .#aaaccccccaaba#.
            #baaaccccccaabab#
            #baaaaccccaaabab#
            .#bbaaaaaaaabb#..
            ..############...
            """);
        PixelLayer head = Part(6, 10, """
            ..####.....####..
            .#aaaa#...#aaaa#.
            #cca@aa###aa@acc#
            #aaaaaaaaaaaaaaa#
            #acccccccccccccb#
            .#ccccddcccccd#..
            ..############...
            """);
        PixelLayer planted = Part(4, 22, """
            ..###.......###..
            .#aaa#.....#aaa#.
            .####.......####.
            """);
        PixelLayer stride = Part(4, 21, """
            ###...........###
            #aa###.....###aa#
            .####.......####.
            """);
        PixelLayer reach = Part(6, 22, """
            ..###.........###
            .#aaa#.......#aa#
            .####.........##.
            """);
        PixelLayer leg = Part(15, 18, """
            ..##..
            .#aa#.
            #aaab#
            .#bb#.
            ..##..
            """);
        PixelLayer sleep = Part(5, 17, """
            ..####....####...
            .#ccc#####cccc#..
            #c@ccaaaaaac@cc#
            #acccccccccccca#
            #baaaacccccaaab#
            .##bbbbbbbbbb##.
            ...##########...
            """);
        PixelLayer fly = Part(21, 11, """
            .c.c.
            ..#..
            .c.c.
            """);
        PixelLayer tongue = Part(16, 15, """
            dddddd
            ....dd
            """);
        PixelLayer longTongue = Part(16, 13, """
            ......d.
            .....dd.
            dddddd..
            """);

        PixelFrame Stand(int up = 0, int lean = 0, int nod = 0, PixelLayer? feet = null,
            PixelLayer? extra = null, bool blink = false) =>
            new(blink,
            [
                body.Shift(0, -up),
                (feet ?? planted).Shift(0, -up),
                head.Shift(lean, nod - up),
                (extra ?? Empty).Shift(0, -up),
            ]);

        return AnimalArt.Create("frog", "Frog", "Catch a fly", 17, 0,
            0x36493C, 0x8FBA78, 0x638A61, 0xD4E4A4, 0xC68387, 0x304238, 0x738E63,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.12,
                    Stand(nod: 1, feet: stride),
                    Stand(up: 2, feet: stride),
                    Stand(up: 4, feet: reach, lean: 1),
                    Stand(up: 2, feet: reach),
                    Stand()),
                [PetActivity.Sitting] = new(0.31,
                    Stand(),
                    Stand(blink: true),
                    Stand(),
                    Stand(nod: 1)),
                [PetActivity.TailFlick] = new(0.22,
                    Stand(extra: leg),
                    Stand(extra: leg.Shift(0, -2), nod: 1),
                    Stand(extra: leg.Shift(1, -1)),
                    Stand()),
                [PetActivity.Grooming] = new(0.23,
                    Stand(extra: leg),
                    Stand(blink: true, extra: leg.Shift(0, -4)),
                    Stand(nod: 1, extra: leg.Shift(0, -3)),
                    Stand()),
                [PetActivity.Stretching] = new(0.25,
                    Stand(nod: 1, feet: stride),
                    Stand(up: 2, lean: 1, feet: reach),
                    Stand(up: 2, nod: -1, feet: stride),
                    Stand()),
                [PetActivity.Sleeping] = new(0.32,
                    Rest(sleep, Dream(19, 13)),
                    Rest(sleep, Dream(17, 12)),
                    Rest(sleep),
                    Rest(sleep, Dream(20, 10))),
                [PetActivity.Petted] = new(0.19,
                    Stand(blink: true, extra: Heart(16, 6)),
                    Stand(up: 1, blink: true, extra: Heart(18, 4)),
                    Stand(blink: true, extra: Heart(18, 2)),
                    Stand()),
                [PetActivity.Carried] = new(0.19,
                    Stand(up: 1, feet: reach),
                    Stand(up: 2, feet: stride, lean: -1)),
                [PetActivity.Falling] = new(0.11,
                    Stand(up: 1, feet: stride, lean: 1),
                    Stand(up: 1, feet: reach, lean: -1)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(0, 22)),
                    Stand(nod: 1, feet: stride, extra: Dust(19, 22)),
                    Stand()),
                [PetActivity.Special] = new(0.2,
                    Stand(extra: fly.Shift(-2, -1)),
                    Stand(nod: 1, extra: fly),
                    Add(Stand(lean: 1, extra: fly), tongue),
                    Add(Stand(lean: 1, extra: fly.Shift(0, 1)), longTongue),
                    Stand(lean: 1, extra: tongue.Shift(-2, 1)),
                    Stand(blink: true, nod: 1),
                    Stand()),
            });
    }
}

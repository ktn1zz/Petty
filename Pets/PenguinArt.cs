using static AnimalArt;

static class PenguinArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(7, 12, """
            ....######....
            ..##aacca##...
            .#aaacccca##..
            .#aaccccccab#..
            #baacccccab#..
            #baacccccab#..
            .#baccccabb#..
            ..#bbbbbb##...
            ...######.....
            """);
        PixelLayer head = Part(7, 6, """
            ....######....
            ..##aaaaaa##..
            .#aaaaaaaaaa#.
            #aaccccaaccca#
            #accc@cc@ccca#
            #acccccddccca#
            .#aacccdccca#.
            ..##aaaaaa##..
            ....######....
            """);
        PixelLayer planted = Part(8, 21, """
            ..#d#..#d#..
            .#ddd##ddd#.
            .####..####.
            """);
        PixelLayer stride = Part(7, 21, """
            ...#d#...#d#..
            ..#ddd#..###..
            ..####........
            """);
        PixelLayer reach = Part(7, 21, """
            ...#d#...#d#..
            ...###..#ddd#.
            ........####..
            """);
        PixelLayer flipper = Part(3, 14, """
            ...##.
            ..#aa#
            .#aab#
            .#ab#.
            ..##..
            """);
        PixelLayer wing = Part(3, 11, """
            ..##..
            .#aa##
            #aab#.
            .###..
            """);
        PixelLayer tuck = Part(5, 16, """
            ....#######.....
            ..##aaaaaaa##...
            .#aaacccccaab#..
            #aa@ccdcc@caab#.
            #acccccccccabb#.
            .#bbbbbccccbb#..
            ..###bbbb###....
            .....####.......
            """);
        PixelLayer slide = Part(3, 17, """
            ......########.....
            ...###aaaaaaaa###..
            ..#aabbbccccccaaa#.
            .#aabccccccccca@a##
            #bbbbcccccccccccad#
            .#################.
            """);
        PixelLayer snow = Part(1, 22, """
            ..c......c
            c...c.c...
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

        return AnimalArt.Create("penguin", "Penguin", "Belly slide", 15, 16,
            0x242B37, 0x4C596B, 0x313D50, 0xF1EEE4, 0xE2A35C, 0x20222B, 0xA6AEB8,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.16,
                    Stand(feet: stride, lean: -1),
                    Stand(up: 1),
                    Stand(feet: reach, lean: 1),
                    Stand(up: 1)),
                [PetActivity.Sitting] = new(0.28,
                    Stand(),
                    Stand(),
                    Stand(blink: true),
                    Stand()),
                [PetActivity.TailFlick] = new(0.25,
                    Stand(),
                    Stand(extra: wing, lean: -1),
                    Stand(extra: flipper),
                    Stand()),
                [PetActivity.Grooming] = new(0.23,
                    Stand(extra: flipper),
                    Stand(extra: wing, nod: 1, blink: true),
                    Stand(extra: wing, nod: 1),
                    Stand()),
                [PetActivity.Stretching] = new(0.29,
                    Stand(lean: 1),
                    Stand(up: 1, nod: -1, extra: wing),
                    Stand(nod: -1, extra: wing),
                    Stand()),
                [PetActivity.Sleeping] = new(0.31,
                    Rest(tuck, Dream(19, 13)),
                    Rest(tuck, Dream(19, 12)),
                    Rest(tuck, Dream(20, 11)),
                    Rest(tuck)),
                [PetActivity.Petted] = new(0.21,
                    Stand(blink: true, extra: Heart(19, 6)),
                    Stand(nod: -1, blink: true, extra: Heart(19, 4)),
                    Stand(blink: true, extra: Heart(20, 2)),
                    Stand()),
                [PetActivity.Carried] = new(0.19,
                    Stand(up: 1, feet: stride, extra: flipper),
                    Stand(up: 1, feet: reach, extra: wing)),
                [PetActivity.Falling] = new(0.11,
                    Stand(up: 1, feet: reach, extra: wing, lean: 1),
                    Stand(feet: stride, extra: flipper, lean: -1)),
                [PetActivity.Landing] = new(0.095,
                    Rest(tuck, Dust(2, 22)),
                    Stand(nod: 1, extra: Dust(18, 22)),
                    Stand()),
                [PetActivity.Special] = new(0.21,
                    Stand(extra: wing),
                    Pose(slide, snow),
                    Pose(slide.Shift(2, 0), snow.Shift(1, 0)),
                    Pose(slide.Shift(4, 0), snow.Shift(3, 0)),
                    Pose(slide.Shift(3, 0), snow.Shift(5, 0)),
                    Stand(nod: 1),
                    Stand()),
            });
    }
}

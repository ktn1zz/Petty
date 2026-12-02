using static AnimalArt;

static class DucklingArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(5, 16, """
            ..#....########...
            .#a####aaaaaaaa##.
            #aaaaaaaccccaaaaa#
            #aaaaaacccccaaaaa#
            .#baaaaaaccaabbb#.
            ..##baaaaaabbb##..
            ....##########....
            """);
        PixelLayer head = Part(11, 8, """
            ....###......
            ...#aca#.....
            ..#ccaaa##...
            .#ccccaaaa#..
            #cc@cccccaa#.
            #accccc@caca#
            .#ccccccdddd#
            ..##aadddd##.
            ....######...
            """);
        PixelLayer planted = Part(9, 22, """
            ..#d#..#d#...
            .#ddd##ddd#..
            .####..####..
            """);
        PixelLayer stride = Part(7, 22, """
            ..#d#.....#d#..
            .#ddd#.....##..
            .####..........
            """);
        PixelLayer reach = Part(10, 22, """
            ..#d#..#d#...
            ...##.#ddd#..
            ......####...
            """);
        PixelLayer wing = Part(7, 16, """
            ...###...
            ..#ccc#..
            .#ccca#..
            #aaaa#...
            .####....
            """);
        PixelLayer wingUp = Part(7, 13, """
            .###...
            #ccc#..
            #acaa#.
            .#aaa#.
            ..###..
            """);
        PixelLayer sleep = Part(5, 16, """
            .....#######.....
            ..###ccccccc##...
            .#ccccccccccca#..
            #cccccaaa@aaaad#
            #acaaaaaaaaaaab#
            .#baaaaaaaab##..
            ..##########....
            """);
        PixelLayer ripple = Part(3, 22, """
            ...ccc.....ccc....
            .ZZ...ZZZZZ...ZZ..
            ...ZZ.......ZZ....
            """);
        PixelLayer drops = Part(3, 12, """
            Z.............Z..
            .Z...........Z...
            ...Z.......Z.....
            ..Z.........Z....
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

        return AnimalArt.Create("duckling", "Duckling", "Splash", 16, 0,
            0x5B4739, 0xE9BB62, 0xC88F47, 0xF6D990, 0xDF874B, 0x413335, 0xBA9659,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.16,
                    Stand(feet: stride),
                    Stand(up: 1, nod: -1),
                    Stand(feet: reach, lean: 1),
                    Stand(up: 1, nod: -1)),
                [PetActivity.Sitting] = new(0.28,
                    Stand(),
                    Stand(nod: 1),
                    Stand(blink: true),
                    Stand()),
                [PetActivity.TailFlick] = new(0.19,
                    Stand(extra: wing),
                    Stand(extra: wingUp),
                    Stand(extra: wingUp.Shift(-1, -1)),
                    Stand(extra: wing)),
                [PetActivity.Grooming] = new(0.21,
                    Stand(extra: wing),
                    Stand(nod: 2, extra: wingUp, blink: true),
                    Stand(nod: 1, extra: wing),
                    Stand()),
                [PetActivity.Stretching] = new(0.26,
                    Stand(extra: wing),
                    Stand(nod: -1, up: 1, extra: wingUp),
                    Stand(nod: -2, extra: wingUp),
                    Stand()),
                [PetActivity.Sleeping] = new(0.31,
                    Rest(sleep, Dream(16, 11)),
                    Rest(sleep),
                    Rest(sleep, Dream(19, 12)),
                    Rest(sleep, Dream(20, 10))),
                [PetActivity.Petted] = new(0.2,
                    Stand(blink: true, extra: wing),
                    Stand(up: 1, blink: true, extra: Heart(19, 4)),
                    Stand(blink: true, extra: Heart(17, 3)),
                    Stand()),
                [PetActivity.Carried] = new(0.16,
                    Stand(up: 1, feet: stride, extra: wingUp),
                    Stand(feet: reach, extra: wing)),
                [PetActivity.Falling] = new(0.1,
                    Stand(up: 1, feet: reach, extra: wingUp),
                    Stand(lean: 1, feet: stride, extra: wing)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(2, 22)),
                    Stand(nod: 1, extra: wing),
                    Stand()),
                [PetActivity.Special] = new(0.22,
                    Stand(extra: wing),
                    Add(Stand(up: 2, extra: wingUp), ripple),
                    Pose(sleep, ripple, drops),
                    Add(Stand(nod: 2, extra: wing), ripple, drops.Shift(2, -2)),
                    Add(Stand(extra: wing), ripple.Shift(-1, 0)),
                    Stand()),
            });
    }
}

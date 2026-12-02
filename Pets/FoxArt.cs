using static AnimalArt;

static class FoxArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(2, 16, """
            ##.....##########..
            #ca####aaaaaaaaaa#.
            #ccaaaaabaaaaaaaaa#
            .#aaaaaaabaaaaab#.
            ..###aaaaaaaab##..
            .....#########....
            """);
        PixelLayer head = Part(10, 7, """
            ..##........##..
            .#ca#......#ac#.
            .#cca#....#acc#.
            ..#aa######aa#..
            ..#aaaaaaaaaa#..
            .#aaaa@aaa@aaa#.
            #acccaaaacccaaa#
            .#ccccaaacccca#.
            ..#cccccccc@##..
            ...#########....
            """);
        PixelLayer planted = Part(8, 21, """
            ..###.....###...
            .#add#...#add#..
            .####....####...
            """);
        PixelLayer stride = Part(6, 21, """
            ..###........###
            .#add#.....#add#
            .####......####.
            """);
        PixelLayer reach = Part(8, 21, """
            ...###..###....
            ..#add##add#...
            ..####..####...
            """);
        PixelLayer tail = Part(0, 14, """
            ###........
            #cc##......
            .#caa##....
            ..#caaa###.
            ...##aaaaa#
            .....#####.
            """);
        PixelLayer raisedTail = Part(1, 11, """
            ###.......
            #cc#......
            .#cca#....
            ..#caa#...
            ...#aaa##.
            ....#####.
            """);
        PixelLayer paw = Part(17, 18, """
            ..##.
            .#ad#
            #add#
            .###.
            """);
        PixelLayer sleep = Part(3, 15, """
            ....#####....###....
            ..##aaaaa##.#aca#...
            .#aaaaaaaab#aaaaa#..
            #ccaaaabbbaa@ccaaa#
            #acccaaaaaccccc@##
            .#bbaaaaaabbbb##...
            ..############.....
            """);
        PixelLayer snow = Part(7, 17, """
            ......Z.......
            ....v...Z.....
            ..Z..vv..v..Z.
            .....vvvvv....
            ...vvvvvvvv...
            ..vvvvvvvvvvv.
            ...cccccccc...
            """);
        PixelLayer dive = Part(7, 15, """
            ##............
            #aa##...###...
            .#caa###aa#...
            ..##aaaaaab#..
            ....#aaaaaab#.
            .....#aaaccc##
            .....##ccc@###
            .......#####..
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

        return AnimalArt.Create("fox", "Fox", "Snow pounce", 20, 0,
            0x4D383D, 0xDF8C4F, 0xA95240, 0xF4DDBC, 0x704653, 0x372A35, 0xB86E52,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.12,
                    Stand(feet: stride, extra: tail),
                    Stand(up: 1, extra: raisedTail),
                    Stand(feet: reach, extra: tail),
                    Stand(up: 1, lean: 1, extra: raisedTail)),
                [PetActivity.Sitting] = new(0.26,
                    Stand(extra: tail),
                    Stand(extra: raisedTail),
                    Stand(extra: tail, blink: true),
                    Stand(extra: tail)),
                [PetActivity.TailFlick] = new(0.19,
                    Stand(extra: tail),
                    Stand(extra: raisedTail),
                    Stand(extra: raisedTail.Shift(-1, -1)),
                    Stand(extra: tail)),
                [PetActivity.Grooming] = new(0.22,
                    Add(Stand(extra: tail), paw),
                    Add(Stand(extra: tail, nod: 2, blink: true), paw.Shift(0, -4)),
                    Add(Stand(extra: raisedTail, nod: 1), paw.Shift(1, -3)),
                    Stand(extra: tail)),
                [PetActivity.Stretching] = new(0.27,
                    Stand(nod: 2, extra: raisedTail),
                    Stand(lean: 2, feet: stride, extra: raisedTail),
                    Stand(lean: 2, nod: 1, feet: reach),
                    Stand(extra: tail)),
                [PetActivity.Sleeping] = new(0.32,
                    Rest(sleep, Dream(20, 11)),
                    Rest(sleep, Dream(21, 9)),
                    Rest(sleep, Dream(22, 8)),
                    Rest(sleep)),
                [PetActivity.Petted] = new(0.2,
                    Stand(blink: true, extra: raisedTail),
                    Add(Stand(blink: true, nod: -1, extra: tail), Heart(16, 5)),
                    Add(Stand(blink: true, extra: raisedTail), Heart(18, 3)),
                    Stand(extra: tail)),
                [PetActivity.Carried] = new(0.16,
                    Stand(up: 1, feet: reach, extra: raisedTail),
                    Stand(up: 2, feet: stride, extra: tail)),
                [PetActivity.Falling] = new(0.105,
                    Stand(lean: -1, feet: stride, extra: raisedTail),
                    Stand(lean: 1, up: 1, feet: reach, extra: tail)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(19, 22)),
                    Stand(nod: 1, extra: raisedTail),
                    Stand(extra: tail)),
                [PetActivity.Special] = new(0.18,
                    Stand(extra: raisedTail),
                    Stand(nod: 2, feet: stride, extra: tail),
                    Stand(up: 4, feet: reach, extra: raisedTail),
                    Stand(up: 6, lean: 1, feet: stride, extra: raisedTail),
                    Pose(dive.Shift(2, -1), snow.Shift(3, 0)),
                    Pose(dive.Shift(2, 1), snow.Shift(4, 0)),
                    Add(Stand(nod: 1, extra: tail), Dust(18, 22)),
                    Stand(extra: tail)),
            });
    }
}

using static AnimalArt;

static class OtterArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(2, 16, """
            ##........########.
            #aa##...##aaaaaaaa#
            .#aaa###aaaaaaaaba#
            ..#baaaabbaaaaabb#
            ...###bbbbaabbb##
            ......#########..
            """);
        PixelLayer head = Part(11, 10, """
            ..###....###.
            .#aca####aca#
            .#aaaaaaaaaa#
            #acccccccacca#
            #acc@cc@cccca#
            #accccbccbcca#
            .#cccc@cccca#.
            ..##aaaaaa##..
            ....######....
            """);
        PixelLayer planted = Part(7, 21, """
            ..###....###..
            .#abb#..#abb#.
            .####...####..
            """);
        PixelLayer stride = Part(6, 21, """
            ..###......###.
            .#abb#....#abb#
            .####.....####.
            """);
        PixelLayer reach = Part(8, 21, """
            ...###.###....
            ..#abb#abb#...
            ..####.####...
            """);
        PixelLayer paw = Part(17, 17, """
            .##..
            #ac#.
            #ca#.
            .##..
            """);
        PixelLayer tail = Part(1, 15, """
            ###....
            #ab##..
            .##aa#.
            ...###.
            """);
        PixelLayer sleep = Part(4, 16, """
            ##.......#######....
            #aa##..##ccccccc#...
            .#aa###ccccccccca#..
            ..#aabcccc@cc@ccaa#.
            ...#bbccaccccccaab#
            ....##aaaaaaabbbb#.
            ......###########..
            """);
        PixelLayer floating = Part(4, 15, """
            ...........####....
            .....####.#aacc#...
            ....#cccc#ccc@ca#..
            ...#cccccaccccca#..
            .##baacaab#aaaa#...
            #abaaaaaaab####....
            .##bbbaa##.........
            ...#####...........
            """);
        PixelLayer stone = Part(11, 8, """
            .dd.
            #ddd
            .##.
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

        return AnimalArt.Create("otter", "Otter", "Pebble juggle", 14, 0,
            0x443635, 0x9B755F, 0x705548, 0xE1C2A2, 0x848C99, 0x362A2B, 0x9B7967,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.17,
                    Stand(feet: stride, lean: -1),
                    Stand(extra: tail),
                    Stand(feet: reach, lean: 1),
                    Stand(up: 1)),
                [PetActivity.Sitting] = new(0.28,
                    Stand(extra: tail),
                    Stand(),
                    Stand(blink: true),
                    Stand(extra: tail)),
                [PetActivity.TailFlick] = new(0.22,
                    Stand(),
                    Stand(extra: tail.Shift(0, -1), lean: 1),
                    Stand(extra: tail.Shift(1, 1)),
                    Stand(extra: tail)),
                [PetActivity.Grooming] = new(0.23,
                    Stand(extra: paw),
                    Stand(blink: true, nod: 1, extra: paw.Shift(0, -3)),
                    Stand(extra: paw.Shift(1, -2)),
                    Stand()),
                [PetActivity.Stretching] = new(0.27,
                    Stand(nod: 1),
                    Stand(lean: 2, feet: reach, extra: tail),
                    Stand(nod: -1, lean: 2, extra: tail),
                    Stand()),
                [PetActivity.Sleeping] = new(0.33,
                    Rest(sleep, Dream(21, 12)),
                    Rest(sleep, Dream(21, 10)),
                    Rest(sleep, Dream(22, 8)),
                    Rest(sleep)),
                [PetActivity.Petted] = new(0.2,
                    Stand(blink: true, extra: tail),
                    Stand(blink: true, nod: -1, extra: Heart(16, 6)),
                    Stand(blink: true, extra: Heart(15, 3)),
                    Stand()),
                [PetActivity.Carried] = new(0.18,
                    Stand(up: 1, feet: stride, extra: tail),
                    Stand(up: 1, feet: reach, lean: -1)),
                [PetActivity.Falling] = new(0.12,
                    Stand(lean: 1, feet: stride),
                    Stand(lean: -1, feet: reach, extra: tail)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(1, 22)),
                    Stand(nod: 1, extra: tail),
                    Stand()),
                [PetActivity.Special] = new(0.21,
                    Stand(extra: paw),
                    Pose(floating, stone.Shift(2, 4)),
                    Pose(floating, stone.Shift(0, 1)),
                    Pose(floating.Shift(1, 0), stone.Shift(3, -1)),
                    Pose(floating, stone.Shift(5, 1)),
                    Pose(floating, stone.Shift(2, 4)),
                    Stand()),
            });
    }
}

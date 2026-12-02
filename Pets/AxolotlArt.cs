using static AnimalArt;

static class AxolotlArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(3, 15, """
            ##........########...
            #aa##....#aaaaaaaa##.
            .#aaa####aaaaaaaaaaa#
            ..#aaabaaaaaaaaaaaab#
            ...##bbbbaaaaaabbba#.
            .....##############..
            """);
        PixelLayer head = Part(9, 10, """
            ....########....
            ..##cccccccc##..
            .#cccccccccccc#.
            #ccc@cccc@ccccc#
            #ccdccbbccdcccc#
            .#cccccccccccc#.
            ..###cccccc###..
            .....######.....
            """);
        PixelLayer planted = Part(9, 20, """
            .###....###....
            #aaa#..#aaa#...
            ####...####....
            """);
        PixelLayer stride = Part(8, 20, """
            ..###......###.
            .#aaa#....#aaa#
            .####.....####.
            """);
        PixelLayer reach = Part(9, 20, """
            ...###.###....
            ..#aaa#aaa#...
            ..####.####...
            """);
        PixelLayer gills = Part(7, 10, """
            d.....d...........d
            dd...dd.........ddd
            .dadada..........dd
            ..dada..........dd.
            ...dd..........dd..
            """);
        PixelLayer tallGills = Part(7, 8, """
            d...d.........d...d
            dd.dd.........dd.dd
            .dada.........dada.
            ..da...........ad..
            ...d...........d...
            """);
        PixelLayer nearFin = Part(17, 17, """
            .##..
            #dd#.
            #daa#
            .###.
            """);
        PixelLayer sleep = Part(4, 16, """
            ###.......########..
            #aa##...##cccccccc#.
            .#aaa###ccccccccccc#
            ..#aaabcccc@cccc@cc#
            ...#bbbccdccccccd##
            ....####aaaaaaa##...
            ........########....
            """);
        PixelLayer bubble = Part(17, 4, """
            ....ZZ...
            ...Z..Z..
            ...Z..Z..
            ....ZZ...
            .Z.......
            Z.Z......
            .Z.......
            """);
        PixelLayer bubbleLow = Part(16, 8, """
            .......Z..
            .Z....Z.Z.
            Z.Z....Z..
            .Z........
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

        return AnimalArt.Create("axolotl", "Axolotl", "Bubble trail", 12, 0,
            0x634059, 0xE9A1B2, 0xCC7D9A, 0xF5C5CE, 0xB95E89, 0x423044, 0xC37998,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.18,
                    Stand(feet: stride, extra: gills),
                    Stand(up: 1, extra: gills),
                    Stand(feet: reach, extra: gills),
                    Stand(lean: -1, extra: gills)),
                [PetActivity.Sitting] = new(0.3,
                    Stand(extra: gills),
                    Stand(extra: tallGills),
                    Stand(blink: true, extra: gills),
                    Stand(extra: gills)),
                [PetActivity.TailFlick] = new(0.21,
                    Stand(extra: tallGills),
                    Stand(lean: -1, extra: gills),
                    Stand(lean: 1, extra: tallGills),
                    Stand(extra: gills)),
                [PetActivity.Grooming] = new(0.26,
                    Stand(nod: 1, extra: nearFin),
                    Stand(blink: true, extra: nearFin.Shift(1, -2)),
                    Stand(nod: 1, extra: nearFin),
                    Stand(extra: gills)),
                [PetActivity.Stretching] = new(0.28,
                    Stand(lean: 2, feet: stride, extra: gills),
                    Stand(lean: 2, up: 1, extra: tallGills),
                    Stand(lean: 1, extra: tallGills),
                    Stand(extra: gills)),
                [PetActivity.Sleeping] = new(0.34,
                    Rest(sleep, gills.Shift(1, 6), Dream(16, 11)),
                    Rest(sleep, gills.Shift(1, 6)),
                    Rest(sleep, gills.Shift(1, 6), Dream(17, 9))),
                [PetActivity.Petted] = new(0.19,
                    Stand(blink: true, extra: tallGills),
                    Add(Stand(blink: true, up: 1, extra: gills), Heart(17, 5)),
                    Add(Stand(blink: true, extra: tallGills), Heart(18, 3)),
                    Stand(extra: gills)),
                [PetActivity.Carried] = new(0.17,
                    Stand(up: 1, feet: stride, extra: tallGills),
                    Stand(up: 1, feet: reach, extra: gills)),
                [PetActivity.Falling] = new(0.12,
                    Stand(lean: -1, up: 1, feet: reach, extra: gills),
                    Stand(lean: 1, feet: stride, extra: tallGills)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(0, 22)),
                    Stand(nod: 1, extra: tallGills),
                    Stand(extra: gills)),
                [PetActivity.Special] = new(0.22,
                    Stand(extra: tallGills),
                    Add(Stand(nod: 1, extra: gills), bubbleLow),
                    Add(Stand(up: 1, extra: tallGills), bubble),
                    Add(Stand(extra: gills), bubble.Shift(-2, -2)),
                    Add(Stand(lean: -1, extra: tallGills), bubble.Shift(-4, -3)),
                    Stand(extra: gills)),
            });
    }
}

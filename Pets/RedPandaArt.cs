using static AnimalArt;

static class RedPandaArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(3, 16, """
            ##.....##########..
            #aa####aaaaaaaaaa#.
            #bbcaaabaaaaaaaaaa#
            .#aabbccaaaaaaaab#
            ..###bbbaaaaaaab#.
            .....##bbbbbb##...
            .......######.....
            """);
        PixelLayer head = Part(10, 8, """
            ..###......###..
            .#aca#....#aca#.
            .#caca####acac#.
            ..#aaaaaaaaaa#..
            .#accaaaaacca#..
            #acc@aaa@cccca#.
            #acccaddacccca#.
            .#acccddccca##.
            ..##aaaaaaa##...
            ....#######.....
            """);
        PixelLayer planted = Part(7, 22, """
            .##.....##....
            #dd#...#dd#...
            ###....###....
            """);
        PixelLayer stride = Part(6, 22, """
            ###........##..
            #dd#......#dd#.
            ###.......###..
            """);
        PixelLayer reach = Part(8, 22, """
            ...##..##.....
            ..#dd##dd#....
            ..###..###....
            """);
        PixelLayer tail = Part(0, 14, """
            ...####....
            ..#aacc#...
            .#aaabbc#..
            #bbccbaa#..
            #ccbbaa#...
            .###aa#....
            ....##.....
            """);
        PixelLayer highTail = Part(1, 10, """
            ..####....
            .#aacc#...
            #aabbbc#..
            #bbccbaa#.
            .#cbbaa#..
            ..#aa##...
            ...##.....
            """);
        PixelLayer paw = Part(16, 17, """
            ..##.
            .#dd#
            #ddd#
            .###.
            """);
        PixelLayer sleep = Part(3, 14, """
            ......######........
            ....##aaaaaa##......
            ...#aaaacaacaa###...
            ..#aaabaa@@caaaba#..
            .##aabbabccccaaaba#
            #aaaccaaabbbbbbbab#
            #abbaaaccaaabbbab#.
            .#caabbaaaccabba#..
            ..##############...
            """);
        PixelLayer wrap = Part(2, 17, """
            ..####............
            .#aaab##..........
            #aaacaba##....##..
            #bbbaaaabb####aa#.
            .#ccbbaaaaabccba#.
            ..##aabbccaaab##..
            ....##########....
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

        return AnimalArt.Create("red-panda", "Red Panda", "Tail snuggle", 16, 0,
            0x4A3339, 0xCE744E, 0xA35040, 0xF4DFC3, 0x674049, 0x332A33, 0xAA7563,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.15,
                    Stand(feet: stride, extra: tail),
                    Stand(up: 1, extra: highTail),
                    Stand(feet: reach, extra: tail),
                    Stand(up: 1, extra: tail)),
                [PetActivity.Sitting] = new(0.29,
                    Stand(extra: tail),
                    Stand(extra: highTail),
                    Stand(extra: tail, blink: true),
                    Stand(extra: tail)),
                [PetActivity.TailFlick] = new(0.21,
                    Stand(extra: tail),
                    Stand(extra: highTail),
                    Stand(extra: highTail.Shift(1, 0), lean: 1),
                    Stand(extra: tail)),
                [PetActivity.Grooming] = new(0.22,
                    Add(Stand(extra: tail), paw),
                    Add(Stand(extra: tail, nod: 1, blink: true), paw.Shift(0, -3)),
                    Add(Stand(extra: highTail, nod: 1), paw.Shift(1, -2)),
                    Stand(extra: tail)),
                [PetActivity.Stretching] = new(0.27,
                    Stand(nod: 2, extra: tail),
                    Stand(lean: 2, feet: reach, extra: highTail),
                    Stand(lean: 1, nod: -1, extra: highTail),
                    Stand(extra: tail)),
                [PetActivity.Sleeping] = new(0.32,
                    Rest(sleep, Dream(20, 10)),
                    Rest(sleep, Dream(21, 8)),
                    Rest(sleep, Dream(22, 7)),
                    Rest(sleep)),
                [PetActivity.Petted] = new(0.21,
                    Stand(extra: highTail, blink: true),
                    Add(Stand(extra: tail, blink: true), Heart(17, 5)),
                    Add(Stand(extra: highTail, up: 1, blink: true), Heart(19, 2)),
                    Stand(extra: tail)),
                [PetActivity.Carried] = new(0.17,
                    Stand(up: 1, feet: stride, extra: highTail),
                    Stand(lean: -1, feet: reach, extra: tail)),
                [PetActivity.Falling] = new(0.11,
                    Stand(lean: 1, feet: reach, extra: highTail),
                    Stand(lean: -1, up: 1, feet: stride, extra: tail)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(19, 22)),
                    Stand(nod: 2, extra: highTail),
                    Stand(extra: tail)),
                [PetActivity.Special] = new(0.27,
                    Stand(extra: highTail),
                    Stand(nod: 2, extra: tail, blink: true),
                    Rest(sleep, wrap.Shift(-1, 0)),
                    Rest(sleep, wrap, Heart(19, 11)),
                    Rest(sleep, wrap, Heart(19, 9)),
                    Rest(sleep, wrap),
                    Stand(extra: tail)),
            });
    }
}

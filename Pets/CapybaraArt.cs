using static AnimalArt;

static class CapybaraArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(3, 13, """
            .....#########....
            ...##aaaaaaaaa##..
            ..#aaaaaaaaaaaaa#.
            .#aaaaaaaaaaaaab#.
            #baaacaaaaaaaaab#.
            #baaacaaaaaaaabb#.
            .#baaaaaaaaabbb#..
            ..##bbbbbbbbb##...
            ....#########.....
            """);
        PixelLayer head = Part(11, 8, """
            ....##..##...
            ...#aa##aa#..
            ..#aaaaaaaa##
            .#aacaaaaaaa#
            #aacaa@aaabb#
            #aaaaaaabbbc#
            .#aaaaabbb@##
            ..###aaaa##..
            .....####....
            """);
        PixelLayer planted = Part(5, 21, """
            ..###.....###...
            .#abb#...#abb#..
            .####....####...
            """);
        PixelLayer stride = Part(4, 21, """
            .###........###.
            #abb#......#abb#
            ####.......####.
            """);
        PixelLayer reach = Part(6, 21, """
            ...###..###....
            ..#abb##abb#...
            ..####..####...
            """);
        PixelLayer paw = Part(17, 15, """
            ..##..
            .#aa#.
            #abb#.
            .###..
            """);
        PixelLayer ear = Part(12, 7, """
            .##..
            #aa#.
            #ab#.
            .##..
            """);
        PixelLayer sleep = Part(3, 16, """
            ....##########......
            ..##aaaaaaaaaa###...
            .#aaaaacaaaaaabaa#..
            #aaaaaacaaaaababaa##
            #baaaaaaaaaabbbaba@#
            #bbaaaaaabbbbbbabb##
            .##bbbbbbbbbbbbb#...
            ...#############....
            """);
        PixelLayer orange = Part(17, 4, """
            ..c..
            .###.
            #ddd#
            #dcd#
            .###.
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

        return AnimalArt.Create("capybara", "Capybara", "Balance an orange", 13, 0,
            0x483731, 0xB7875C, 0x946747, 0xE4B782, 0xEC964E, 0x37282A, 0x94684F,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.19,
                    Stand(feet: stride),
                    Stand(lean: 1),
                    Stand(feet: reach, nod: 1),
                    Stand()),
                [PetActivity.Sitting] = new(0.34,
                    Stand(),
                    Stand(nod: 1),
                    Stand(blink: true),
                    Stand()),
                [PetActivity.TailFlick] = new(0.24,
                    Stand(extra: ear),
                    Stand(lean: -1, extra: ear.Shift(-1, 0)),
                    Stand(),
                    Stand(extra: ear)),
                [PetActivity.Grooming] = new(0.29,
                    Stand(extra: paw, nod: 1),
                    Stand(extra: paw.Shift(1, -2), blink: true),
                    Stand(extra: paw.Shift(0, -1), nod: 1),
                    Stand()),
                [PetActivity.Stretching] = new(0.28,
                    Stand(nod: 1),
                    Stand(lean: 2, feet: reach),
                    Stand(lean: 2, nod: -1, feet: reach),
                    Stand()),
                [PetActivity.Sleeping] = new(0.4,
                    Rest(sleep, Dream(20, 12)),
                    Rest(sleep),
                    Rest(sleep, Dream(20, 13)),
                    Rest(sleep, Dream(21, 11))),
                [PetActivity.Petted] = new(0.21,
                    Stand(blink: true),
                    Stand(blink: true, nod: -1, extra: Heart(14, 4)),
                    Stand(blink: true, extra: Heart(16, 3)),
                    Stand()),
                [PetActivity.Carried] = new(0.23,
                    Stand(feet: stride, up: 1, nod: -1),
                    Stand(feet: reach, up: 1)),
                [PetActivity.Falling] = new(0.13,
                    Stand(feet: stride, lean: -1),
                    Stand(feet: reach, up: 1, lean: 1)),
                [PetActivity.Landing] = new(0.095,
                    Rest(sleep, Dust(1, 22)),
                    Stand(nod: 2, extra: Dust(18, 22)),
                    Stand()),
                [PetActivity.Special] = new(0.26,
                    Stand(nod: 1),
                    Stand(extra: orange.Shift(-2, 0)),
                    Stand(lean: 1, nod: -1, extra: orange.Shift(-1, -1)),
                    Stand(lean: -1, extra: orange.Shift(-3, 0)),
                    Stand(blink: true, extra: orange.Shift(-2, 0)),
                    Stand(extra: orange.Shift(-2, 0)),
                    Stand()),
            });
    }
}

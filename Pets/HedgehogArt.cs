using static AnimalArt;

static class HedgehogArt
{
    public static PetDefinition Create()
    {
        PixelLayer body = Part(3, 13, """
            ....#..#..#....
            ...#a##a##a#...
            .#.#aadaaaad#..
            #b#aaaaadaaaaa#
            #baadaaaadaaba#
            #baaaadaaaabba#
            .#bbaaaabbbbb#.
            ..##bbbbbbbb#..
            ....########...
            """);
        PixelLayer head = Part(13, 15, """
            ..###.......
            .#aca#......
            .#ccc####...
            #cc@cccc##..
            #cccccccc@#.
            .#ccccc###..
            ..#####.....
            """);
        PixelLayer planted = Part(8, 21, """
            ..##....##..
            .#cb#..#cb#.
            .###...###..
            """);
        PixelLayer stride = Part(7, 21, """
            ..##.....##..
            .#cb#...#cb#.
            .###....###..
            """);
        PixelLayer reach = Part(8, 21, """
            ...##..##....
            ..#cb##cb#...
            ..###..###...
            """);
        PixelLayer paw = Part(17, 19, """
            .##..
            #cb#.
            .###.
            """);
        PixelLayer quill = Part(6, 12, """
            #..#..#..
            a##a##a#.
            aaaaadaa#
            """);
        PixelLayer sleep = Part(4, 15, """
            ....#..#..#.......
            ...#a##a##a#......
            ..#baadaaaada##...
            .#baaaadaaaaaab#..
            #baaaadaaaaabbcc#.
            #baaaadaabaabcc@#.
            .##bbbbbbbbbb##...
            ...##########.....
            """);
        PixelLayer ball = Part(7, 12, """
            ....#..#.....
            ...#b##b#....
            ..#baaaab#...
            .#baadaabb#..
            #baadaaaab#..
            #baaaadaabb#.
            #babaaababb#.
            .#babbaabb#..
            ..#bbbbbb#...
            ...######....
            """);
        PixelLayer nearBall = Part(7, 13, """
            ...##.##....
            ..#aa#aab#..
            .#baaadaab#.
            #baadaaaaab#
            #baaabbabbb#
            #babbaaabbb#
            .#bbbbbbbb#.
            ..########..
            ...######...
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

        return AnimalArt.Create("hedgehog", "Hedgehog", "Curl and roll", 12, 12,
            0x493843, 0x946C63, 0x725154, 0xE7C7A6, 0xAC8C7D, 0x382A34, 0xAC8674,
            new Dictionary<PetActivity, PixelClip>
            {
                [PetActivity.Walking] = new(0.2,
                    Stand(feet: stride),
                    Stand(up: 1),
                    Stand(feet: reach),
                    Stand()),
                [PetActivity.Sitting] = new(0.31,
                    Stand(),
                    Stand(extra: quill),
                    Stand(nod: 1, blink: true),
                    Stand()),
                [PetActivity.TailFlick] = new(0.22,
                    Stand(),
                    Stand(extra: quill.Shift(0, -1)),
                    Stand(lean: 1, extra: quill),
                    Stand()),
                [PetActivity.Grooming] = new(0.27,
                    Stand(extra: paw),
                    Stand(nod: 1, blink: true, extra: paw.Shift(0, -2)),
                    Stand(extra: paw.Shift(-1, -1)),
                    Stand()),
                [PetActivity.Stretching] = new(0.26,
                    Stand(nod: 1),
                    Stand(lean: 2, feet: reach),
                    Stand(lean: 2, nod: -1, extra: quill),
                    Stand()),
                [PetActivity.Sleeping] = new(0.38,
                    Rest(sleep, Dream(20, 12)),
                    Rest(sleep),
                    Rest(sleep, Dream(19, 10)),
                    Rest(sleep, Dream(20, 8))),
                [PetActivity.Petted] = new(0.21,
                    Stand(blink: true),
                    Add(Stand(blink: true, extra: quill), Heart(17, 8)),
                    Stand(blink: true, extra: Heart(19, 6)),
                    Stand()),
                [PetActivity.Carried] = new(0.2,
                    Pose(ball.Shift(0, 1)),
                    Stand(up: 1, feet: reach)),
                [PetActivity.Falling] = new(0.12,
                    Pose(nearBall.Shift(-1, 1)),
                    Pose(ball.Shift(1, 1))),
                [PetActivity.Landing] = new(0.095,
                    Pose(nearBall.Shift(0, 3), Dust(1, 22)),
                    Stand(nod: 1, extra: quill),
                    Stand()),
                [PetActivity.Special] = new(0.22,
                    Stand(nod: 1),
                    Pose(ball.Shift(-2, 2)),
                    Pose(nearBall.Shift(0, 3)),
                    Pose(ball.Shift(2, 2)),
                    Pose(nearBall.Shift(3, 3), Dust(3, 22)),
                    Stand(nod: 1),
                    Stand()),
            });
    }
}

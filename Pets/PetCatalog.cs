sealed record PetDefinition(
    string Id,
    string Name,
    string SpecialAction,
    double WalkSpeed,
    double SpecialDuration,
    double SpecialSpeed,
    Func<PetActivity, double, int> FrameAt,
    Action<Graphics, PetActivity, int, int, int> Draw);

static class PetCatalog
{
    private static readonly PetDefinition Cat = new(
        "cat", "Petty", "Tail flick", 18, 1.8, 0,
        (activity, seconds) => PetArt.FrameAt(CatActivity(activity), seconds),
        (graphics, activity, frame, direction, scale) =>
            PetArt.Draw(graphics, CatActivity(activity), frame, direction, scale));

    public static IReadOnlyList<PetDefinition> All { get; } =
    [
        Cat,
        PenguinArt.Create(),
        CapybaraArt.Create(),
        AxolotlArt.Create(),
        RedPandaArt.Create(),
        FrogArt.Create(),
        DucklingArt.Create(),
        OtterArt.Create(),
        HedgehogArt.Create(),
        FoxArt.Create(),
    ];

    public static PetDefinition Find(string? id) => All.FirstOrDefault(pet => pet.Id == id) ?? Cat;

    private static PetActivity CatActivity(PetActivity activity) =>
        activity == PetActivity.Special ? PetActivity.TailFlick : activity;
}

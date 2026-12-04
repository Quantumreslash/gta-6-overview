using System;
using System.Collections.Generic;
using System.Linq;

namespace gta6overview;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "b7cm-1e35fe";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// page-b7cm-1e35fe

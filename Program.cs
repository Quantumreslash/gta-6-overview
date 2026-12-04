using System;
using System.Collections.Generic;
using System.Linq;

namespace gta6overview;

public static class BuildInfo
{
    public const string Version = "b7cm-1e35fe";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// page-b7cm-1e35fe

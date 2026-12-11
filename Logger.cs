using System;
using System.Collections.Generic;
using System.Linq;

namespace rustsuite;

public static class BuildInfo
{
    public const string Version = "pgsk-a97a66";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// xph2-75d0

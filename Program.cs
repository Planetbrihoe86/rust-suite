using System;
using System.Collections.Generic;
using System.Linq;

namespace rustsuite;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "pgsk-a97a66";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// 7ecd-fe56

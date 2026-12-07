// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  AppInfo.cs: what version is this? (Practical 12)
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Reflection;

namespace FixIt.Core;

public static class AppInfo
{
    public const string Product = "FixIt";

    /// <summary>The version people should see. The build may add "+" and the Git commit to the informational
    /// version (1.0.0+5c1a9e2...); the part from the "+" on is left out. No version at all: "0.0.0".</summary>
    public static string CleanVersion(string? informational)
    {
        // TODO (P12 Part A): "0.0.0" for null or blank; otherwise the text before the first '+', trimmed.
        return informational ?? "";
    }

    public static string Version(Assembly assembly) =>
        CleanVersion(assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    /// <summary>"FixIt 1.0.0, WSU-COS 108 Help Desk, .NET 10.0.1"</summary>
    public static string Banner(Assembly assembly) =>
        $"{Product} {Version(assembly)}, WSU-COS 108 Help Desk, .NET {Environment.Version}";
}

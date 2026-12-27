using System.Text.RegularExpressions;

namespace Klyroo.Templates.Tests;

/// <summary>
/// A template is exported as it is (<c>build/export-template.mjs</c> rewrites nothing), so the Klyroo packages its <c>Directory.Packages.props</c> pins are
/// the ones a new app restores from NuGet. They must be the version of <c>build/Version.props</c>, the version the release publishes: any other one does
/// not exist on the feed, or is an older release whose API the template's code no longer matches.
/// </summary>
public partial class TemplateVersionTests
{
    private static readonly string Root = RepositoryRoot();

    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Klyroo.UI.slnx")))
            {
                return dir.FullName;
            }
        }
        throw new DirectoryNotFoundException("Klyroo.UI.slnx not found above the test output directory.");
    }

    private static string ExpectedVersion()
    {
        var props = File.ReadAllText(Path.Combine(Root, "build", "Version.props"));
        var prefix = Regex.Match(props, "<VersionPrefix>([^<]+)</VersionPrefix>").Groups[1].Value.Trim();
        var suffix = Regex.Match(props, "<VersionSuffix>([^<]*)</VersionSuffix>").Groups[1].Value.Trim();
        return suffix.Length == 0 ? prefix : $"{prefix}-{suffix}";
    }

    [GeneratedRegex("<PackageVersion\\s+Include=\"(Klyroo\\.[^\"]+)\"\\s+Version=\"([^\"]+)\"")]
    private static partial Regex KlyrooPackageVersion();

    public static TheoryData<string> Templates()
    {
        var data = new TheoryData<string>();
        foreach (var template in Directory.EnumerateDirectories(Path.Combine(Root, "templates")).Order(StringComparer.Ordinal))
        {
            if (!Path.GetFileName(template).StartsWith('_') && File.Exists(Path.Combine(template, "Directory.Packages.props")))
            {
                data.Add(Path.GetFileName(template));
            }
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Templates))]
    public void Klyroo_packages_are_pinned_to_the_version_of_the_release(string template)
    {
        var packages = File.ReadAllText(Path.Combine(Root, "templates", template, "Directory.Packages.props"));
        var pins = KlyrooPackageVersion().Matches(packages).Select(m => (Package: m.Groups[1].Value, Version: m.Groups[2].Value)).ToList();

        Assert.Contains(pins, p => p.Package == "Klyroo.UI");
        var expected = ExpectedVersion();
        Assert.All(pins, p => Assert.True(p.Version == expected, $"{template}: {p.Package} is pinned to {p.Version}, the release is {expected}."));
    }
}

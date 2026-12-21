using System.Xml.Linq;
using Klyroo.UI.Build.Fonts;

namespace Klyroo.UI.Tests;

/// <summary>
/// What a target writes under obj goes into <c>FileWrites</c>: <c>dotnet clean</c> only deletes the files listed there.
/// </summary>
public class BuildTargetsFileWritesTests
{
    private static string BuildTransitive(string file)
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "Klyroo.UI.slnx"))) root = Path.GetDirectoryName(root) ?? throw new DirectoryNotFoundException("Klyroo.UI.slnx");
        return Path.Combine(root, "src", "Klyroo.UI", "buildTransitive", file);
    }

    private static IReadOnlyList<string> FileWritesOf(string file, string target)
    {
        var document = XDocument.Load(BuildTransitive(file));
        var element = document.Descendants("Target").Single(t => (string?)t.Attribute("Name") == target);
        return element.Descendants("FileWrites").Select(f => (string)f.Attribute("Include")!).ToList();
    }

    [Fact]
    public void The_font_target_lists_the_manifest_and_the_stamp_it_writes_next_to_the_fonts()
    {
        var writes = string.Join(";", FileWritesOf("Klyroo.UI.Fonts.targets", "KlyrooResolveFonts"));

        Assert.Contains("$(KlyrooFontsOutputDir)" + FontBuilder.ManifestFileName, writes, StringComparison.Ordinal);
        Assert.Contains("$(KlyrooFontsOutputDir).stamp", writes, StringComparison.Ordinal);
    }

    [Fact]
    public void The_tailwind_targets_list_the_entry_stylesheet_they_write()
    {
        var writes = FileWritesOf("Klyroo.UI.Tailwind.targets", "_KlyrooTailwindCollectInputs");

        Assert.Contains("$(_KlyrooTailwindWrapper)", writes);
    }
}

using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Klyroo.UI.Internal;

/// <summary>
/// Says in the log, in Development and once per mistake, what a component cannot do with what it was given and how to fix it: a click handler on a page that is not
/// interactive, an attribute that looks like a misspelled parameter. Both render without an error otherwise, and nothing on the page tells why it does not work.
/// </summary>
internal sealed class MisuseWarnings(ILoggerFactory? loggers, Func<string?> environment)
{
    // A page that repeats a mistake with a different text each time must not fill the log.
    private const int MaxWarnings = 50;

    private readonly bool _enabled = loggers is not null && string.Equals(environment(), "Development", StringComparison.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, byte> _said = new(StringComparer.Ordinal);

    public static MisuseWarnings Create(IServiceProvider services) => new(
        services.GetService<ILoggerFactory>(),
        () => Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT"));

    /// <summary>A handler on a component of a page without a render mode: the component stays disabled for good, not only until the page is interactive.</summary>
    public void StaticHandler(Type component, string handler, string? label)
    {
        if (!_enabled) return;
        var name = NameOf(component);
        Say($"static|{name}|{handler}|{label}",
            $"{name}{(label is null ? "" : $" \"{label}\"")} has {handler} but stays disabled: its page is rendered statically, so no click can reach .NET. "
            + "Add @rendermode InteractiveServer (or InteractiveWebAssembly, InteractiveAuto) to the page, or use Href for a link and Type=\"KlyButtonType.Submit\" for a form.");
    }

    /// <summary>The attributes no parameter took. HTML names are lower case, so a name that starts with a capital was meant as a parameter.</summary>
    public void Attributes(Type component, IReadOnlyDictionary<string, object> attributes)
    {
        if (!_enabled || IsInside(component)) return;
        foreach (var (attribute, _) in attributes)
        {
            if (attribute.Length < 2 || !char.IsAsciiLetterUpper(attribute[0]) || IsHtml(attribute)) continue;
            var name = NameOf(component);
            if (_said.ContainsKey($"attribute|{name}|{attribute}")) continue;
            var close = Closest(attribute, ParametersOf(component));
            Say($"attribute|{name}|{attribute}",
                $"{name} has no parameter {attribute}: it was written to the HTML as an attribute, where it has no effect."
                + (close.Count == 0 ? "" : $" Did you mean {string.Join(" or ", close)}?"));
        }
    }

    private void Say(string key, string message)
    {
        if (_said.Count >= MaxWarnings || !_said.TryAdd(key, 0)) return;
        loggers!.CreateLogger("Klyroo.UI").LogWarning("{Message}", message);
    }

    // The names that mean the same in HTML whatever their case, and that people do write with a capital.
    private static bool IsHtml(string name) => name.ToLowerInvariant() is "id" or "style" or "title" or "class" or "role" or "lang" or "dir" or "hidden" or "tabindex"
        or "name" or "value" or "form" or "type" or "autofocus" or "accesskey" or "draggable" or "translate" or "inert" or "slot" or "part" or "nonce";

    // The inside of another component, such as the shell of a form of Klyroo.Form: public because Blazor needs it, hidden from the editor, and it takes its parameters as attributes on purpose.
    private static bool IsInside(Type component) =>
        !component.IsVisible || component.GetCustomAttribute<EditorBrowsableAttribute>(inherit: false) is { State: EditorBrowsableState.Never };

    private static string NameOf(Type component) => component.Name.Split('`')[0];

    [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "Blazor keeps the parameters of the components of an app, and a name that was trimmed only leaves a suggestion out.")]
    private static IEnumerable<string> ParametersOf(Type component) =>
        component.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(p => p.IsDefined(typeof(ParameterAttribute), inherit: true)).Select(p => p.Name);

    /// <summary>The parameters <paramref name="name"/> may have meant: the ones a letter or two away, else the ones it is a part of (<c>Icon</c>: <c>LeadingIcon</c>, <c>TrailingIcon</c>).</summary>
    internal static IReadOnlyList<string> Closest(string name, IEnumerable<string> parameters)
    {
        var all = parameters.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var limit = Math.Clamp(name.Length / 3, 1, 2);
        var near = all.Select(p => (Name: p, Distance: Distance(name, p))).Where(p => p.Distance <= limit).ToList();
        if (near.Count > 0)
        {
            var best = near.Min(p => p.Distance);
            return [.. near.Where(p => p.Distance == best).Select(p => p.Name).Take(2)];
        }
        return name.Length < 4 ? [] : [.. all.Where(p => p.EndsWith(name, StringComparison.OrdinalIgnoreCase) || p.StartsWith(name, StringComparison.OrdinalIgnoreCase)).Take(2)];
    }

    // Levenshtein distance, ignoring case.
    private static int Distance(string a, string b)
    {
        var previous = Enumerable.Range(0, b.Length + 1).ToArray();
        var current = new int[b.Length + 1];
        for (var i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var change = char.ToLowerInvariant(a[i - 1]) == char.ToLowerInvariant(b[j - 1]) ? 0 : 1;
                current[j] = Math.Min(Math.Min(current[j - 1], previous[j]) + 1, previous[j - 1] + change);
            }
            (previous, current) = (current, previous);
        }
        return previous[b.Length];
    }
}

/// <summary>The services <c>AddKlyrooUi</c> registers, with an error that names the call when it is missing.</summary>
internal static class KlyrooServices
{
    public static T Require<T>(IServiceProvider services, Type component) where T : class => services.GetService<T>() ?? throw new InvalidOperationException(Missing(component));

    /// <summary>Names the call of the library the component comes from: the one of Klyroo.Form registers Klyroo.UI too, and the one of Klyroo.UI alone would leave out the services of Klyroo.Form.</summary>
    internal static string Missing(Type component)
    {
        var assembly = component.Assembly.GetName().Name ?? "";
        var other = assembly.StartsWith("Klyroo.", StringComparison.Ordinal) && !assembly.StartsWith("Klyroo.UI", StringComparison.Ordinal);
        var library = other ? assembly : "Klyroo.UI";
        var call = other ? $"Add{assembly.Replace(".", "", StringComparison.Ordinal)}()" : "AddKlyrooUi()";
        return $"{library} is not registered. Add builder.Services.{call} to Program.cs (using {library})"
            + (other ? "." : ", or the call of the Klyroo library you use, such as AddKlyrooForm(), which includes it.")
            + " An app with a WebAssembly or Auto render mode needs it in the Program.cs of the server project and in the one of the .Client project.";
    }
}

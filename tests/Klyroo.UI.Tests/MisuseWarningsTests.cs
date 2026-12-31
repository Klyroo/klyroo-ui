using Klyroo.UI.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Klyroo.UI.Tests;

/// <summary>What the log tells a developer whose component renders but cannot work.</summary>
public class MisuseWarningsTests
{
    private sealed class LogLines : ILoggerFactory, ILogger
    {
        public List<string> Lines { get; } = [];
        public void AddProvider(ILoggerProvider provider) { }
        public ILogger CreateLogger(string categoryName) => this;
        public void Dispose() { }
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Lines.Add($"{logLevel}: {formatter(state, exception)}");
    }

    private static (BunitContext Context, LogLines Log) Start(bool interactive, string environment = "Development")
    {
        var log = new LogLines();
        var context = new BunitContext();
        context.Services.AddSingleton(new MisuseWarnings(log, () => environment));
        context.Services.AddKlyrooUi();
        context.SetRendererInfo(new RendererInfo(interactive ? "Server" : "Static", interactive));
        return (context, log);
    }

    private static readonly EventCallback<MouseEventArgs> Handler = EventCallback.Factory.Create<MouseEventArgs>(new object(), () => { });

    [Fact]
    public async Task A_click_handler_on_a_static_page_is_said_once()
    {
        var (context, log) = Start(interactive: false);
        await using var _ = context;
        for (var i = 0; i < 3; i++) context.Render<KlyButton>(p => p.Add(b => b.Label, "Save").Add(b => b.OnClick, Handler));
        var line = Assert.Single(log.Lines);
        Assert.StartsWith("Warning: KlyButton \"Save\" has OnClick but stays disabled", line);
        Assert.Contains("@rendermode InteractiveServer", line);
    }

    [Fact]
    public async Task A_page_that_is_or_becomes_interactive_says_nothing()
    {
        var (live, liveLog) = Start(interactive: true);
        await using var _ = live;
        live.Render<KlyButton>(p => p.Add(b => b.OnClick, Handler));
        Assert.Empty(liveLog.Lines);

        var (prerender, prerenderLog) = Start(interactive: false);
        await using var __ = prerender;
        prerender.Render<KlyButton>(p => { p.SetAssignedRenderMode(RenderMode.InteractiveServer); p.Add(b => b.OnClick, Handler); });
        Assert.Empty(prerenderLog.Lines);
    }

    [Fact]
    public async Task A_link_a_submit_button_and_a_button_without_a_handler_say_nothing()
    {
        var (context, log) = Start(interactive: false);
        await using var _ = context;
        context.Render<KlyButton>(p => p.Add(b => b.Label, "Plain"));
        context.Render<KlyButton>(p => p.Add(b => b.Href, "/x").Add(b => b.OnClick, Handler));
        context.Render<KlyButton>(p => p.Add(b => b.Type, KlyButtonType.Submit).Add(b => b.OnClick, Handler));
        Assert.Empty(log.Lines);
    }

    [Theory]
    [InlineData("Icon", " Did you mean LeadingIcon or TrailingIcon?")]
    [InlineData("Colour", " Did you mean Color?")]
    [InlineData("OnClik", " Did you mean OnClick?")]
    [InlineData("Whatever", "")]
    public async Task An_attribute_that_looks_like_a_parameter_is_said_once_with_the_closest_ones(string attribute, string suggestion)
    {
        var (context, log) = Start(interactive: true);
        await using var _ = context;
        for (var i = 0; i < 2; i++) context.Render<KlyButton>(p => p.AddUnmatched(attribute, "x"));
        Assert.Equal($"Warning: KlyButton has no parameter {attribute}: it was written to the HTML as an attribute, where it has no effect.{suggestion}", Assert.Single(log.Lines));
    }

    [Theory]
    [InlineData("data-test")]
    [InlineData("aria-label")]
    [InlineData("onfocus")]
    [InlineData("Title")]
    [InlineData("TabIndex")]
    public async Task An_html_attribute_says_nothing(string attribute)
    {
        var (context, log) = Start(interactive: true);
        await using var _ = context;
        context.Render<KlyButton>(p => p.AddUnmatched(attribute, "x"));
        Assert.Empty(log.Lines);
    }

    /// <summary>Stands for the inside of a component of another library, such as the shell of a form of Klyroo.Form, which takes its parameters as attributes.</summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public sealed class HiddenShell : Theming.KlyComponentBase;

    [Fact]
    public async Task The_hidden_inside_of_a_component_takes_what_it_wants_as_attributes()
    {
        var (context, log) = Start(interactive: true);
        await using var _ = context;
        context.Render<HiddenShell>(p => p.AddUnmatched("Engine", new object()));
        Assert.Empty(log.Lines);
    }

    [Theory]
    [InlineData(typeof(KlyButton), "Klyroo.UI is not registered. Add builder.Services.AddKlyrooUi() to Program.cs (using Klyroo.UI), or the call of the Klyroo library you use")]
    [InlineData(typeof(MisuseWarningsTests), "Klyroo.UI is not registered.")]
    public void A_missing_registration_names_the_library(Type component, string start) =>
        Assert.StartsWith(start, KlyrooServices.Missing(component));

    [Fact]
    public async Task Nothing_is_said_outside_Development()
    {
        var (context, log) = Start(interactive: false, environment: "Production");
        await using var _ = context;
        context.Render<KlyButton>(p => p.AddUnmatched("Icon", "x").Add(b => b.OnClick, Handler));
        Assert.Empty(log.Lines);
    }

    [Fact]
    public async Task The_log_is_not_filled_by_a_page_that_repeats_a_mistake()
    {
        var (context, log) = Start(interactive: false);
        await using var _ = context;
        for (var i = 0; i < 200; i++) context.Render<KlyButton>(p => p.Add(b => b.Label, $"Row {i}").Add(b => b.OnClick, Handler));
        Assert.Equal(50, log.Lines.Count);
    }

    [Fact]
    public async Task A_missing_registration_names_the_call()
    {
        await using var context = new BunitContext();
        context.SetRendererInfo(new RendererInfo("Static", false));
        Assert.Contains("AddKlyrooUi()", Assert.Throws<InvalidOperationException>(() => context.Render<KlyButton>()).Message);
        Assert.Contains("AddKlyrooUi()", Assert.Throws<InvalidOperationException>(() => context.Render<KlyThemeStyle>()).Message);
        Assert.Contains("AddKlyrooUi()", Assert.Throws<InvalidOperationException>(() => context.Render<KlyApp>()).Message);
    }
}

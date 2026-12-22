using Klyroo.UI.Build;
using Klyroo.UI.Tests.Fonts;

namespace Klyroo.UI.Tests.Build;

/// <summary>The negative cache of the build tasks (KlyrooNetworkRetryMinutes): a host the network did not reach is not asked again for a while.</summary>
public sealed class UnreachableHostsTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "klyroo-unreachable-" + Guid.NewGuid().ToString("N"));
    private DateTime _now = new(2026, 12, 22, 9, 0, 0, DateTimeKind.Utc);
    private readonly List<string> _log = [];

    public UnreachableHostsTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    private string Notes => Path.Combine(_root, "unreachable");

    private UnreachableHosts Hosts(INetwork network, int minutes = 60) => new(network, Notes, TimeSpan.FromMinutes(minutes), _log.Add, () => _now);

    private const string Icon = "https://api.iconify.design/ph.json?icons=house";
    private const string OtherIcon = "https://api.iconify.design/mdi.json?icons=home";

    [Fact]
    public void A_host_that_did_not_answer_is_not_asked_again_within_the_window()
    {
        var network = new FakeNetwork { Offline = true };
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        Assert.Single(network.Requests);
        Assert.Contains(_log, m => m.Contains("api.iconify.design could not be reached", StringComparison.Ordinal) && m.Contains("60 minutes", StringComparison.Ordinal));

        // The next build (a new instance, as each task run makes one), a few minutes later: no request, a failure at once that says why.
        _now = _now.AddMinutes(59);
        var e = Assert.Throws<DownloadException>(() => Hosts(network).GetText(OtherIcon, null));
        Assert.Single(network.Requests);
        Assert.Equal(0, e.StatusCode);
        Assert.Contains("api.iconify.design could not be reached at 2026-12-22 09:00:00 UTC (no network)", e.Message);
        Assert.Contains("after 2026-12-22 10:00:00 UTC", e.Message);
        Assert.Contains("KlyrooNetworkRetryMinutes=0", e.Message);
        Assert.Throws<DownloadException>(() => Hosts(network).GetBytes("https://api.iconify.design/file.bin"));
        Assert.Single(network.Requests);
    }

    [Fact]
    public void After_the_window_the_host_is_asked_again_and_an_answer_clears_the_note()
    {
        var network = new FakeNetwork { Offline = true };
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));

        _now = _now.AddMinutes(60);
        network.Offline = false;
        network.Texts[Icon] = "{}";
        Assert.Equal("{}", Hosts(network).GetText(Icon, null));
        Assert.Equal(2, network.Requests.Count);
        Assert.Empty(Directory.GetFiles(Notes));

        // Down again right after: one request, then nothing for an hour.
        network.Offline = true;
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        Assert.Throws<DownloadException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(3, network.Requests.Count);
    }

    [Fact]
    public void Other_hosts_are_still_asked()
    {
        var network = new FakeNetwork { Offline = true };
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        network.Offline = false;
        network.Texts["https://fonts.googleapis.com/css2?family=Geist"] = "css";
        Assert.Equal("css", Hosts(network).GetText("https://fonts.googleapis.com/css2?family=Geist", null));
    }

    [Fact]
    public void A_host_that_answered_with_an_error_status_was_reached()
    {
        var network = new FakeNetwork();
        var e = Assert.Throws<DownloadException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(404, e.StatusCode);
        Assert.Throws<DownloadException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(2, network.Requests.Count);
        Assert.False(Directory.Exists(Notes) && Directory.GetFiles(Notes).Length > 0);
    }

    [Theory]
    [InlineData(typeof(TaskCanceledException))]
    [InlineData(typeof(IOException))]
    public void A_timeout_or_a_broken_connection_is_no_answer(Type exception)
    {
        var network = new ThrowingNetwork((Exception)Activator.CreateInstance(exception, "gone")!);
        Assert.Throws(exception, () => Hosts(network).GetText(Icon, null));
        Assert.Throws<DownloadException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(1, network.Calls);
    }

    [Fact]
    public void A_window_of_zero_asks_every_time()
    {
        var network = new FakeNetwork { Offline = true };
        var direct = UnreachableHosts.For(network, _root, 0, _log.Add);
        Assert.Same(network, direct);
        Assert.Throws<HttpRequestException>(() => Hosts(network, minutes: 0).GetText(Icon, null));
        Assert.Throws<HttpRequestException>(() => Hosts(network, minutes: 0).GetText(Icon, null));
        Assert.Equal(2, network.Requests.Count);
        Assert.False(Directory.Exists(Notes));
    }

    [Fact]
    public void A_note_from_the_future_or_that_cannot_be_read_does_not_block()
    {
        var network = new FakeNetwork { Offline = true };
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        _now = _now.AddHours(-2);
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(2, network.Requests.Count);

        File.WriteAllText(Directory.GetFiles(Notes).Single(), "not a date");
        Assert.Throws<HttpRequestException>(() => Hosts(network).GetText(Icon, null));
        Assert.Equal(3, network.Requests.Count);
    }

    [Fact]
    public void An_icon_build_without_network_waits_once_then_uses_its_cache_at_once()
    {
        var cache = Path.Combine(_root, "icons-cache");
        var online = new FakeNetwork { UnknownUrlAnswers200With404 = true };
        online.Texts[Icon] = "{\"prefix\":\"ph\",\"width\":24,\"height\":24,\"icons\":{\"house\":{\"body\":\"<g/>\"}}}";
        IconBuildOptions Options() => new() { CacheDir = cache, Explicit = { "ph:house", "mdi:home" }, CacheMaxAge = TimeSpan.Zero };
        var network = UnreachableHosts.For(online, cache, 60, _log.Add);
        IconBundleBuilder.Run(new IconBuildOptions { CacheDir = cache, Explicit = { "ph:house" } }, network);

        // Offline, with a cache too old to be trusted: the first build asks (and waits for the timeout), the next ones do not.
        var offline = new FakeNetwork { Offline = true };
        var first = IconBundleBuilder.Run(Options(), UnreachableHosts.For(offline, cache, 60, _log.Add));
        Assert.Single(offline.Requests);
        var second = IconBundleBuilder.Run(Options(), UnreachableHosts.For(offline, cache, 60, _log.Add));
        Assert.Single(offline.Requests);

        Assert.Equal(first.IconCount, second.IconCount);
        Assert.Equal(1, second.IconCount);
        var problem = Assert.Single(second.Problems);
        Assert.Contains("mdi:home", problem.Message);
        Assert.Contains("KlyrooNetworkRetryMinutes=0", problem.Message);
    }

    [Fact]
    public void A_font_build_without_network_uses_the_cached_answer_without_asking()
    {
        var cache = Path.Combine(_root, "fonts-cache");
        const string css = "https://fonts.googleapis.com/css2?family=Geist";
        var online = new FakeNetwork();
        online.Texts[css] = "answer";
        Assert.Equal("answer", new CachedDownloader(UnreachableHosts.For(online, cache, 60, _log.Add), cache, TimeSpan.Zero, _log.Add).GetText(css));

        var offline = new FakeNetwork { Offline = true };
        for (var build = 0; build < 3; build++)
        {
            Assert.Equal("answer", new CachedDownloader(UnreachableHosts.For(offline, cache, 60, _log.Add), cache, TimeSpan.Zero, _log.Add).GetText(css));
        }
        Assert.Single(offline.Requests);
    }

    private sealed class ThrowingNetwork(Exception error) : INetwork
    {
        public int Calls { get; private set; }
        public string GetText(string url, string? userAgent) { Calls++; throw error; }
        public byte[] GetBytes(string url) { Calls++; throw error; }
    }
}

using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Klyroo.UI.E2E;

/// <summary>
/// The test app of <c>tests/Klyroo.UI.E2E.Host</c> (pages made for the tests that no template covers), started once per test class that uses it:
/// <c>dotnet run --no-build</c> in Development, after the build that the project reference made, like the templates.
/// </summary>
public sealed class HostApp : IAsyncLifetime
{
    private Process? _process;
    private readonly List<string> _log = [];

    /// <summary>The root of the app, ending with a slash.</summary>
    public string BaseUrl { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        int port;
        using (var listener = new TcpListener(IPAddress.Loopback, 0))
        {
            listener.Start();
            port = ((IPEndPoint)listener.LocalEndpoint).Port;
        }
        BaseUrl = $"http://127.0.0.1:{port}/";
        var project = Path.Combine(TemplateApp.RepositoryRoot(), "tests", "Klyroo.UI.E2E.Host");
        var start = new ProcessStartInfo("dotnet", ["run", "--no-build", "-c", TemplateApp.Configuration(), "--no-launch-profile", "--urls", BaseUrl.TrimEnd('/')])
        {
            WorkingDirectory = project,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        start.Environment["DOTNET_NOLOGO"] = "1";
        start.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        _process = Process.Start(start) ?? throw new InvalidOperationException("Could not start the test app.");
        _process.OutputDataReceived += (_, e) => { if (e.Data is not null) lock (_log) _log.Add(e.Data); };
        _process.ErrorDataReceived += (_, e) => { if (e.Data is not null) lock (_log) _log.Add(e.Data); };
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        using var http = new HttpClient();
        var deadline = DateTime.UtcNow.AddSeconds(90);
        while (DateTime.UtcNow < deadline)
        {
            if (_process.HasExited)
            {
                lock (_log) throw new InvalidOperationException($"The test app exited with code {_process.ExitCode}:\n{string.Join("\n", _log)}");
            }
            try
            {
                if ((await http.GetAsync(BaseUrl + "enhanced/1")).StatusCode == HttpStatusCode.OK) return;
            }
            catch (HttpRequestException)
            {
                // Not listening yet.
            }
            await Task.Delay(250);
        }
        throw new TimeoutException($"The test app did not answer at {BaseUrl} within 90 seconds.");
    }

    public async ValueTask DisposeAsync()
    {
        if (_process is { HasExited: false })
        {
            _process.Kill(entireProcessTree: true);
            await _process.WaitForExitAsync();
        }
        _process?.Dispose();
    }
}

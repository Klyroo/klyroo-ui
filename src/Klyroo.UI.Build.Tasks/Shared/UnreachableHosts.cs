using System.Globalization;
using System.Net;
using System.Text;

namespace Klyroo.UI.Build
{
    /// <summary>
    /// The negative cache of the tasks that download (<c>$(KlyrooNetworkRetryMinutes)</c>, 60 by default). A host the network did not
    /// reach (no answer, a timeout, a name that does not resolve) is written down in the cache folder of the task, with the time; for the
    /// next <c>window</c> every request to that host fails at once with a <see cref="DownloadException"/> that says so, instead of waiting
    /// for the timeout again (60 seconds per request) on every build of a machine without network. The tasks then do what they do when the
    /// network fails: use what the cache holds, or report what is missing.
    /// <para>A host that answered, even with an error status, was reached: nothing is written. A request that goes through after the window
    /// removes the note. A window of zero or less turns the cache off.</para>
    /// </summary>
    internal sealed class UnreachableHosts : INetwork
    {
        private readonly INetwork _network;
        private readonly string _dir;
        private readonly TimeSpan _window;
        private readonly Action<string> _log;
        private readonly Func<DateTime> _utcNow;

        public UnreachableHosts(INetwork network, string dir, TimeSpan window, Action<string> log, Func<DateTime>? utcNow = null)
        {
            _network = network;
            _dir = dir;
            _window = window;
            _log = log;
            _utcNow = utcNow ?? (() => DateTime.UtcNow);
        }

        /// <summary>The network of a task: the notes go to <c>unreachable/</c> in its cache folder.</summary>
        public static INetwork For(INetwork network, string cacheDir, int retryMinutes, Action<string> log) =>
            retryMinutes <= 0 ? network : new UnreachableHosts(network, Path.Combine(cacheDir, "unreachable"), TimeSpan.FromMinutes(retryMinutes), log);

        public string GetText(string url, string? userAgent) => Send(url, () => _network.GetText(url, userAgent));

        public byte[] GetBytes(string url) => Send(url, () => _network.GetBytes(url));

        private T Send<T>(string url, Func<T> request)
        {
            if (_window <= TimeSpan.Zero || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Host.Length == 0) return request();
            var host = uri.Authority.ToLowerInvariant();
            var note = Path.Combine(_dir, FileName(host));
            var since = Read(note, out var reason);
            var now = _utcNow();
            if (since != null && since.Value <= now && now - since.Value < _window)
            {
                var retry = since.Value + _window;
                throw new DownloadException(
                    $"{host} could not be reached at {Format(since.Value)} ({reason}), so {url} was not asked again; the build tries the host again after {Format(retry)}. " +
                    $"Set KlyrooNetworkRetryMinutes=0 to try on every build, or delete {note}.");
            }
            T answer;
            try
            {
                answer = request();
            }
            catch (Exception e) when (IsUnreachable(e))
            {
                Write(note, now, e.Message);
                _log($"{host} could not be reached ({e.Message}): the next builds do not ask it for {Minutes(_window)} (KlyrooNetworkRetryMinutes).");
                throw;
            }
            if (since != null) Delete(note);
            return answer;
        }

        /// <summary>No answer from the host: the failures of the connection itself, not an answer with an error status.</summary>
        internal static bool IsUnreachable(Exception e) => e switch
        {
            DownloadException d => d.StatusCode == 0,
            HttpRequestException => true,
            TaskCanceledException => true,
            WebException w => w.Response == null,
            IOException => true,
            _ => false,
        };

        private static string FileName(string host)
        {
            var sb = new StringBuilder(host.Length + 4);
            foreach (var c in host) sb.Append(char.IsLetterOrDigit(c) || c == '.' || c == '-' ? c : '_');
            return sb.Append(".txt").ToString();
        }

        private static DateTime? Read(string path, out string reason)
        {
            reason = "";
            var bytes = CachedDownloader.TryReadBytes(path);
            if (bytes == null) return null;
            var text = Encoding.UTF8.GetString(bytes);
            var end = text.IndexOf('\n');
            var first = end < 0 ? text : text.Substring(0, end);
            reason = end < 0 ? "" : text.Substring(end + 1).Trim();
            return DateTime.TryParse(first.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var since) && since.Kind == DateTimeKind.Utc ? since : (DateTime?)null;
        }

        private void Write(string path, DateTime now, string reason)
        {
            try
            {
                CachedDownloader.Store(path, Encoding.UTF8.GetBytes(now.ToString("o", CultureInfo.InvariantCulture) + "\n" + reason.Replace('\n', ' ')), overwrite: true);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                // A cache folder that cannot be written: the next build asks again, as without the negative cache.
                _log($"Could not write {path} ({e.Message}).");
            }
        }

        private static void Delete(string path)
        {
            try { File.Delete(path); } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { }
        }

        private static string Format(DateTime utc) => utc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC";

        private static string Minutes(TimeSpan window) =>
            window.TotalMinutes == 1 ? "1 minute" : ((long)Math.Ceiling(window.TotalMinutes)).ToString(CultureInfo.InvariantCulture) + " minutes";
    }
}

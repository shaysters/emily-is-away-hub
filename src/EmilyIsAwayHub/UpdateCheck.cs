using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;

namespace EmilyIsAwayHub
{
    // Once per game start, asks GitHub for the newest release and says so on the game's main
    // or chapter menu if it is newer than the installed hub. It reads the release manifest the
    // installer itself uses (releases/latest/download/loadstone-release.json: a plain download,
    // no account or token). Nothing is sent except the request itself, and a failed check is
    // only logged. Turned off with the "Announce available updates" setting.
    //
    // The download uses WinHTTP, Windows' own web client, on a background thread: it works the
    // same on every Unity version these games use. (Unity 4.6, the itch.io copy of Emily is
    // Away, only speaks old TLS versions, which GitHub refuses.)
    internal class UpdateCheck : MonoBehaviour
    {
        private const string ManifestUrl = "https://github.com/shaysters/emily-is-away-hub/releases/latest/download/loadstone-release.json";
        private static readonly Regex VersionField = new Regex("\"version\"\\s*:\\s*\"v?([0-9.]+)\"");

        private volatile string _text;
        private volatile string _error;
        private float _giveUpAt;
        private string _newer;
        private float _menuSince = -1f;
        private bool _done;

        private void Start()
        {
            if (Hub.Module == null || !Hub.Module.AnnouncesUpdates || !Hub.UpdateCheckSetting.On) { _done = true; return; }
            _giveUpAt = Time.realtimeSinceStartup + 30f;
            new Thread(Download) { IsBackground = true }.Start();
        }

        private void Update()
        {
            if (_done) return;
            try
            {
                if (_newer != null)
                {
                    // On the menu, once it has been read and things are quiet.
                    if (!Hub.Module.OnMainMenu()) { _menuSince = -1f; return; }
                    if (_menuSince < 0f) _menuSince = Time.realtimeSinceStartup;
                    if (Time.realtimeSinceStartup - _menuSince < 2f || Time.realtimeSinceStartup - Hub.LastTime < 2f) return;
                    _done = true;
                    if (Hub.UpdateCheckSetting.On)
                        Hub.Queue(Hub.Name + " " + HubVersion.Spoken(_newer) + " is available. Run the installer again to update.");
                    return;
                }
                if (_error != null) { Hub.Log.LogInfo("Update check skipped: " + _error); _done = true; return; }
                if (_text == null)
                {
                    if (Time.realtimeSinceStartup > _giveUpAt) { Hub.Log.LogInfo("Update check skipped: no answer"); _done = true; }
                    return;
                }
                Match m = VersionField.Match(_text);
                Version latest = m.Success ? Parse(m.Groups[1].Value) : null;
                Version installed = Parse(Hub.Version);
                Hub.Log.LogInfo("Update check: installed " + installed + ", latest " + latest);
                if (latest != null && installed != null && latest > installed) _newer = m.Groups[1].Value;
                else _done = true;
            }
            catch (Exception e)
            {
                Hub.Log.LogInfo("Update check failed: " + e.Message);
                _done = true;
            }
        }

        private const string Dll = "winhttp.dll";
        [DllImport(Dll, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpOpen(string agent, int accessType, string proxy, string bypass, int flags);
        [DllImport(Dll, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpConnect(IntPtr session, string server, ushort port, int reserved);
        [DllImport(Dll, CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr WinHttpOpenRequest(IntPtr connect, string verb, string path, string version, string referrer, IntPtr acceptTypes, int flags);
        [DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpSendRequest(IntPtr request, IntPtr headers, int headersLength, IntPtr optional, int optionalLength, int totalLength, IntPtr context);
        [DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpReceiveResponse(IntPtr request, IntPtr reserved);
        [DllImport(Dll, SetLastError = true)]
        private static extern bool WinHttpReadData(IntPtr request, byte[] buffer, int toRead, out int read);
        [DllImport(Dll)]
        private static extern bool WinHttpCloseHandle(IntPtr handle);

        private void Download()
        {
            IntPtr session = IntPtr.Zero, connect = IntPtr.Zero, request = IntPtr.Zero;
            try
            {
                var uri = new Uri(ManifestUrl);
                session = WinHttpOpen("EmilyIsAwayHub", 0, null, null, 0);
                if (session != IntPtr.Zero) connect = WinHttpConnect(session, uri.Host, 443, 0);
                if (connect != IntPtr.Zero) request = WinHttpOpenRequest(connect, "GET", uri.PathAndQuery, null, null, IntPtr.Zero, 0x00800000 /* secure */);
                if (request == IntPtr.Zero || !WinHttpSendRequest(request, IntPtr.Zero, 0, IntPtr.Zero, 0, 0, IntPtr.Zero) || !WinHttpReceiveResponse(request, IntPtr.Zero))
                {
                    _error = "WinHTTP error " + Marshal.GetLastWin32Error();
                    return;
                }
                var body = new System.IO.MemoryStream();
                var buffer = new byte[8192];
                int read;
                while (WinHttpReadData(request, buffer, buffer.Length, out read) && read > 0 && body.Length < 1000000) body.Write(buffer, 0, read);
                _text = System.Text.Encoding.UTF8.GetString(body.ToArray());
            }
            catch (Exception e) { _error = e.Message; }
            finally
            {
                if (request != IntPtr.Zero) WinHttpCloseHandle(request);
                if (connect != IntPtr.Zero) WinHttpCloseHandle(connect);
                if (session != IntPtr.Zero) WinHttpCloseHandle(session);
            }
        }

        private static Version Parse(string s)
        {
            try { return new Version(s); }
            catch { return null; }
        }
    }
}

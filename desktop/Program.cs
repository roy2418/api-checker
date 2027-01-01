using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ApiCheckerPortable
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public sealed class MainForm : Form
    {
        private readonly WebView2 webView;
        private readonly JavaScriptSerializer json;
        private readonly HttpClient httpClient;
        private readonly Dictionary<string, CancellationTokenSource> pendingHttp;
        private readonly string baseDir;
        private readonly string appDir;
        private readonly string dataDir;
        private readonly string secretFile;
        private readonly byte[] secretEntropy;

        public MainForm()
        {
            baseDir = AppDomain.CurrentDomain.BaseDirectory;
            appDir = Path.Combine(baseDir, "app");
            dataDir = ResolveDataDir(baseDir);
            secretFile = Path.Combine(dataDir, "secrets.dat");
            secretEntropy = Encoding.UTF8.GetBytes("API Checker.secrets.v1");
            pendingHttp = new Dictionary<string, CancellationTokenSource>();
            json = new JavaScriptSerializer();
            json.MaxJsonLength = 64 * 1024 * 1024;
            json.RecursionLimit = 100;

            Text = "API Checker";
            Width = 1360;
            Height = 920;
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(243, 245, 251);
            try
            {
                string iconPath = Path.Combine(baseDir, "brand", "logo.ico");
                if (!File.Exists(iconPath)) iconPath = Path.Combine(baseDir, "logo.ico");
                if (File.Exists(iconPath)) Icon = new Icon(iconPath);
                else Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                // The executable icon is still embedded via /win32icon.
            }

            HttpClientHandler handler = new HttpClientHandler();
            handler.AllowAutoRedirect = true;
            handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            httpClient = new HttpClient(handler);
            httpClient.Timeout = Timeout.InfiniteTimeSpan;

            webView = new WebView2();
            webView.Dock = DockStyle.Fill;
            webView.DefaultBackgroundColor = Color.FromArgb(243, 245, 251);
            Controls.Add(webView);
            Load += OnLoad;
            FormClosed += OnFormClosed;
        }

        private static string ResolveDataDir(string baseDir)
        {
            string portable = Path.Combine(baseDir, "data");
            try
            {
                Directory.CreateDirectory(portable);
                string probe = Path.Combine(portable, ".write-test-" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return portable;
            }
            catch
            {
                string fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "API Checker");
                Directory.CreateDirectory(fallback);
                return fallback;
            }
        }

        private async void OnLoad(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(Path.Combine(appDir, "index.html")))
                {
                    throw new FileNotFoundException("Web app files are missing.", Path.Combine(appDir, "index.html"));
                }
                string availableVersion = null;
                try
                {
                    availableVersion = CoreWebView2Environment.GetAvailableBrowserVersionString();
                }
                catch
                {
                    availableVersion = null;
                }
                if (string.IsNullOrEmpty(availableVersion))
                {
                    ShowMissingRuntimeMessage();
                    Close();
                    return;
                }
                string userData = Path.Combine(dataDir, "WebView2");
                Directory.CreateDirectory(userData);
                string browserArguments = "--disable-background-networking --disable-component-update --disable-sync --disable-default-apps --no-first-run";
#if APICHECKER_DEBUG_PORT
                browserArguments = "--remote-debugging-port=9334 " + browserArguments;
#endif
                CoreWebView2EnvironmentOptions options = new CoreWebView2EnvironmentOptions(browserArguments);
                CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(null, userData, options);
                await webView.EnsureCoreWebView2Async(environment);
                CoreWebView2 core = webView.CoreWebView2;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.IsStatusBarEnabled = false;
                core.Settings.AreDefaultContextMenusEnabled = true;
                core.Settings.IsZoomControlEnabled = true;
                core.Settings.AreBrowserAcceleratorKeysEnabled = true;
                core.Settings.IsWebMessageEnabled = true;
                try { core.Settings.IsGeneralAutofillEnabled = false; } catch { }
                try { core.Settings.IsPasswordAutosaveEnabled = false; } catch { }
                try { core.Settings.IsSwipeNavigationEnabled = false; } catch { }
                core.WebMessageReceived += OnWebMessageReceived;
                core.NewWindowRequested += OnNewWindowRequested;
                core.SetVirtualHostNameToFolderMapping("apichecker.local", appDir, CoreWebView2HostResourceAccessKind.Allow);
                core.Navigate("https://apichecker.local/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "API Checker couldn’t start.\n\n" +
                    "Make sure the app folder is complete and Microsoft Edge WebView2 Runtime (x64) is installed.\n\n" +
                    "Requirements: 64-bit Windows 10 (version 1809 or later) or Windows 11; .NET Framework 4.6.2 or newer; WebView2 Evergreen Runtime.\n\n" +
                    "Details: " + ex.Message,
                    "API Checker",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private void ShowMissingRuntimeMessage()
        {
            string message =
                "API Checker needs the Microsoft Edge WebView2 Runtime (x64), which isn’t installed on this PC.\n\n" +
                "Supported systems: 64-bit Windows 10 (version 1809 / build 17763 or later) and Windows 11. " +
                ".NET Framework 4.6.2 or newer is required (included with these Windows versions).\n\n" +
                "Click Yes to open Microsoft’s official download page, install the Evergreen WebView2 Runtime, then start API Checker again.\n\n" +
                "برای اجرا، Microsoft Edge WebView2 Runtime (نسخه ۶۴ بیتی) لازم است. روی Yes بزن تا صفحه رسمی دانلود باز شود؛ بعد از نصب دوباره API Checker را اجرا کن.";
            DialogResult result = MessageBox.Show(message, "API Checker", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (result == DialogResult.Yes)
            {
                try
                {
                    Process.Start("https://developer.microsoft.com/microsoft-edge/webview2/");
                }
                catch
                {
                    // The URL can be opened manually from README.md.
                }
            }
        }

        private void OnNewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            try
            {
                Process.Start(e.Uri);
            }
            catch
            {
                // Ignore failures to open an external browser.
            }
        }

        private static string GetString(Dictionary<string, object> map, string key, string fallback)
        {
            object value;
            if (map == null || !map.TryGetValue(key, out value) || value == null) return fallback;
            return Convert.ToString(value);
        }

        private void OnWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            Dictionary<string, object> message;
            try
            {
                message = json.Deserialize<Dictionary<string, object>>(e.WebMessageAsJson);
            }
            catch
            {
                return;
            }
            if (message == null) return;
            string type = GetString(message, "type", "");
            string id = GetString(message, "id", "");
            if (type == "http.cancel")
            {
                CancelPendingHttp(GetString(message, "targetId", ""));
                return;
            }
            if (type == "http")
            {
                HandleHttpAsync(id, message);
                return;
            }
            if (type.StartsWith("secrets.", StringComparison.Ordinal))
            {
                HandleSecretRequest(id, type, message);
            }
        }

        private async void HandleHttpAsync(string id, Dictionary<string, object> message)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            lock (pendingHttp)
            {
                pendingHttp[id] = cts;
            }
            try
            {
                string url = GetString(message, "url", "");
                string method = GetString(message, "method", "GET");
                Uri uri;
                if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    throw new InvalidOperationException("Only http:// and https:// URLs are supported.");
                }
                using (HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(method), uri))
                {
                    object headersObject;
                    Dictionary<string, object> headers = null;
                    if (message.TryGetValue("headers", out headersObject)) headers = headersObject as Dictionary<string, object>;
                    string contentType = null;
                    if (headers != null)
                    {
                        foreach (KeyValuePair<string, object> pair in headers)
                        {
                            string name = pair.Key;
                            string value = Convert.ToString(pair.Value);
                            if (string.IsNullOrEmpty(name) || value == null) continue;
                            if (name.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                            {
                                contentType = value;
                                continue;
                            }
                            request.Headers.TryAddWithoutValidation(name, value);
                        }
                    }

                    string body = GetString(message, "body", null);
                    if (body != null)
                    {
                        request.Content = new StringContent(body, Encoding.UTF8);
                        string type = string.IsNullOrEmpty(contentType) ? "application/json" : contentType;
                        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(type);
                    }

                    using (HttpResponseMessage response = await httpClient.SendAsync(request, cts.Token))
                    {
                        string text = await response.Content.ReadAsStringAsync();
                        Dictionary<string, string> responseHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (KeyValuePair<string, IEnumerable<string>> header in response.Headers)
                        {
                            responseHeaders[header.Key.ToLowerInvariant()] = string.Join(", ", header.Value);
                        }
                        foreach (KeyValuePair<string, IEnumerable<string>> header in response.Content.Headers)
                        {
                            responseHeaders[header.Key.ToLowerInvariant()] = string.Join(", ", header.Value);
                        }
                        Dictionary<string, object> reply = new Dictionary<string, object>();
                        reply["id"] = id;
                        reply["ok"] = true;
                        reply["status"] = (int)response.StatusCode;
                        reply["headers"] = responseHeaders;
                        reply["text"] = text;
                        PostReply(reply);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // The page aborted or timed out this request.
            }
            catch (Exception ex)
            {
                Dictionary<string, object> reply = new Dictionary<string, object>();
                reply["id"] = id;
                reply["ok"] = false;
                reply["error"] = ex.Message;
                PostReply(reply);
            }
            finally
            {
                lock (pendingHttp)
                {
                    CancellationTokenSource existing;
                    if (pendingHttp.TryGetValue(id, out existing) && object.ReferenceEquals(existing, cts)) pendingHttp.Remove(id);
                }
                cts.Dispose();
            }
        }

        private void CancelPendingHttp(string id)
        {
            CancellationTokenSource cts;
            lock (pendingHttp)
            {
                if (!pendingHttp.TryGetValue(id, out cts)) return;
            }
            try
            {
                cts.Cancel();
            }
            catch
            {
                // Ignore a request that already finished.
            }
        }

        private void HandleSecretRequest(string id, string type, Dictionary<string, object> message)
        {
            Dictionary<string, object> reply = new Dictionary<string, object>();
            reply["id"] = id;
            try
            {
                Dictionary<string, string> store = LoadSecrets();
                string profileId = GetString(message, "profileId", "");
                if (type == "secrets.load")
                {
                    reply["ok"] = true;
                    reply["secrets"] = store;
                }
                else if (type == "secrets.set")
                {
                    string value = GetString(message, "value", "");
                    if (string.IsNullOrEmpty(profileId)) throw new InvalidOperationException("Missing profileId.");
                    if (string.IsNullOrEmpty(value)) store.Remove(profileId);
                    else store[profileId] = value;
                    SaveSecrets(store);
                    reply["ok"] = true;
                }
                else if (type == "secrets.delete")
                {
                    store.Remove(profileId);
                    SaveSecrets(store);
                    reply["ok"] = true;
                }
                else if (type == "secrets.clear")
                {
                    store.Clear();
                    if (File.Exists(secretFile)) File.Delete(secretFile);
                    reply["ok"] = true;
                }
                else
                {
                    throw new InvalidOperationException("Unknown secret request.");
                }
            }
            catch (Exception ex)
            {
                reply["ok"] = false;
                reply["error"] = ex.Message;
            }
            PostReply(reply);
        }

        private Dictionary<string, string> LoadSecrets()
        {
            try
            {
                if (!File.Exists(secretFile)) return new Dictionary<string, string>();
                byte[] encrypted = File.ReadAllBytes(secretFile);
                byte[] plain = ProtectedData.Unprotect(encrypted, secretEntropy, DataProtectionScope.CurrentUser);
                Dictionary<string, string> store = json.Deserialize<Dictionary<string, string>>(Encoding.UTF8.GetString(plain));
                return store ?? new Dictionary<string, string>();
            }
            catch
            {
                // A corrupt file or a file copied from another Windows user can’t be decrypted.
                return new Dictionary<string, string>();
            }
        }

        private void SaveSecrets(Dictionary<string, string> store)
        {
            byte[] plain = Encoding.UTF8.GetBytes(json.Serialize(store));
            byte[] encrypted = ProtectedData.Protect(plain, secretEntropy, DataProtectionScope.CurrentUser);
            string temp = secretFile + ".tmp";
            File.WriteAllBytes(temp, encrypted);
            File.Copy(temp, secretFile, true);
            File.Delete(temp);
        }

        private void PostReply(Dictionary<string, object> reply)
        {
            if (IsDisposed || webView == null || webView.CoreWebView2 == null) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<Dictionary<string, object>>(PostReply), new object[] { reply });
                }
                catch
                {
                    // The window closed while the request was in flight.
                }
                return;
            }
            try
            {
                webView.CoreWebView2.PostWebMessageAsJson(json.Serialize(reply));
            }
            catch
            {
                // Ignore replies after the page or window has closed.
            }
        }

        private void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            lock (pendingHttp)
            {
                foreach (CancellationTokenSource cts in pendingHttp.Values)
                {
                    try { cts.Cancel(); } catch { }
                }
                pendingHttp.Clear();
            }
            try { if (webView != null) webView.Dispose(); } catch { }
            try { httpClient.Dispose(); } catch { }
        }
    }
}

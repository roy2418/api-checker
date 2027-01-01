API Checker — Portable for Windows (x64)
========================================

Run "API Checker.exe". No installer or Administrator access is needed.

Requirements
------------
- 64-bit Windows 10 (version 1809 / build 17763 or later) or Windows 11 (x64).
- Microsoft Edge WebView2 Runtime (Evergreen, x64). It is included with Windows 11
  and most Windows 10 PCs. If it is missing, API Checker shows a clear message and
  can open Microsoft's official download page:
  https://developer.microsoft.com/microsoft-edge/webview2/
- .NET Framework 4.6.2 or newer (included with the supported Windows versions).
  No separate Visual C++ runtime is required.

What it does
------------
API Checker is a lightweight OpenAI-compatible API workbench:
multiple provider profiles, fetch models from /models, controlled batch testing
of all models (concurrency + timeout), quick filters/sorting, and a test chat.
The Preset provider menu currently has a native Google AI Studio (Gemini) mode
(API key only) and the OpenAI-compatible (custom) fallback. The provider list
comes from providers.json (Update Providers) with a built-in offline fallback.
Test All uses a controlled queue, Auto Retry, and a manual Retry Queued button.

Portable-specific behavior
--------------------------
- API requests use the native HttpClient inside the app, so browser CORS does not
  block them. Proxy URL remains available but is optional.
- The API key is encrypted with Windows DPAPI for the current Windows user and
  stored in data\secrets.dat. It is NOT written into localStorage.
  Safe mode deletes that file and keeps keys in memory only.
- Data (profiles, settings, WebView2 profile) lives in the "data" folder beside
  the exe. If that folder is read-only (for example under Program Files), data
  goes to %LOCALAPPDATA%\API Checker instead.
- DPAPI-encrypted keys cannot be decrypted by a different Windows user or PC.
  Re-enter keys after moving the folder to another computer/user.
- Default language is English; default theme is System. Use the Language and
  Theme dropdowns in the top bar.
- The window and executable icon comes from brand\logo.ico (derived from brand\logo.png).
  The web UI and favicon use app\logo.png.
- Chats are never saved to disk.

Memory behavior
---------------
- Unneeded WebView2 background services (background networking, component update,
  sync, default apps) are disabled.
- Autofill, password autosave and swipe navigation are disabled.
- HTTP request/response objects are disposed immediately; cancelled requests are
  removed from the pending dictionary and their cancellation sources are freed.
- WebView2, HttpClient and pending requests are disposed when the window closes.

Contents
--------
API Checker.exe
Microsoft.Web.WebView2.Core.dll
Microsoft.Web.WebView2.WinForms.dll
WebView2Loader.dll
README.txt
app\
  index.html
  logo.png
  assets\demo-en.gif
  assets\demo-fa.gif
  assets\providers\google-ai-studio.svg
brand\
  logo.ico
  logo.png
licenses\
  WebView2-LICENSE.txt
  WebView2-NOTICE.txt
  WebView2-VERSION.txt

The "data" folder is created beside the exe on first run (DPAPI secrets.dat and
the WebView2 profile). It is intentionally not included in the zip.

Rebuild from the project root:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1

The build uses the vendored WebView2 SDK and .NET Framework 4.6.2 reference
assemblies in desktop\vendor, so it needs no internet connection.
See the project README.md for full details.

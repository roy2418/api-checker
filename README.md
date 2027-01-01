# API Checker

**English** · [فارسی](README.fa.md)

[Repository](https://github.com/roy2418/api-checker) · [Releases](https://github.com/roy2418/api-checker/releases) · [Issues](https://github.com/roy2418/api-checker/issues)

API Checker is a lightweight, local-first workbench for OpenAI-compatible APIs. Manage multiple provider profiles, fetch models, run controlled batch checks with concurrency and timeouts, filter and sort the results, and try any model in a small test chat — before adding it to your agent.

> 🚀 **Published now:** the repository is live at [roy2418/api-checker](https://github.com/roy2418/api-checker) and release **[v1.1.0](https://github.com/roy2418/api-checker/releases/tag/v1.1.0)** is available on GitHub.

## 🎬 Demo

![Animated tour of API Checker: main UI, unified dropdowns, Base URL helper, About dialog and themes](assets/demo-en.gif)

*A real capture of the app using a local demo API. The API key shown in the capture is a dummy value.*

*The demo preview inside the app's **About** dialog also follows the selected language: `assets/demo-en.gif` in English and `assets/demo-fa.gif` in Persian, with a safe fallback if one file is missing.*

## 📸 Screenshots

| Main UI — Light | Unified profile dropdown |
| --- | --- |
| ![API Checker main UI in light theme](assets/screenshot-main.png) | ![Profile dropdown styled like Language and Theme](assets/screenshot-dropdowns.png) |
| **Base URL helper** | **About dialog** |
| ![Base URL helper suggesting clean API URLs](assets/screenshot-base-url-helper.png) | ![About API Checker dialog with roy2418 links](assets/screenshot-about.png) |
| **Theme menu — System** | **Dark theme** |
| ![Theme dropdown with System selected](assets/screenshot-theme-menu.png) | ![API Checker main UI in dark theme](assets/screenshot-dark.png) |

**Persian / RTL layout**

![API Checker main UI in Persian with RTL layout](assets/screenshot-main-fa.png)

*All screenshots and the GIF are real captures of this repository's UI with demo data from a local mock API. They live in [`assets/`](assets/).*

## ✨ Key features

- **Provider profiles:** save and switch between multiple provider profiles (`Provider Name`, `Base URL`, `API Key`, optional `Proxy URL`) in `localStorage`; show/hide the API key.
- **Model discovery and manual editing:** fetch models from `/models`, add a model by hand, edit an ID, bulk-edit the whole list, or remove models.
- **Controlled Test All:** checks every model through a queue with configurable concurrency (1–10), per-model timeout (5–120 seconds), and the provider's `defaultDelayMs` between request starts. Statuses distinguish **Healthy**, **Rate-limited / Queued**, **Auth error (401/403)**, **Network / CORS / Timeout**, and other errors.
- **Retry controls:** **Auto Retry** is on by default and retries 429/503 and network/timeout failures using `Retry-After` or exponential backoff (up to 3 attempts). Turn it off for manual control, then use **Retry Queued** to retry the queued/retryable models.
- **Find the signal:** filter All / Active / Errors, sort active models first and fastest first, and copy the active model IDs with one click.
- **Test chat:** click a model to open a compact chat window, send messages, keep context across turns, stop a slow response, clear the chat, and see real errors (including 429 and CORS guidance).
- **Base URL helper:** not sure which Base URL to use? Paste a website or login link under Base URL → **Detect from site**. The helper strips paths such as `/login` or `/dashboard`, normalizes the protocol, suggests clean URLs (typically `https://api.<domain>/v1`), and lets you apply, test, or enter a Base URL manually.
- **Preset providers:** the dropdown currently contains **Google AI Studio (Gemini)** and **OpenAI-compatible (custom)**. Gemini is a native mode — enter only an API key; the app manages the endpoints, model list, and its Gemini logo. The list is loaded from [`providers.json`](providers.json) with **Update Providers** and an offline built-in fallback.
- **Site/IP probing:** in the Base URL helper, **Check candidates** tests suggested URLs with `GET /models` using the current API key and reports models found, HTTP status, or a clear CORS/network message without crashing.
- **Clean, consistent dropdowns:** profile, Language, and Theme menus share the same styling — border, shadow, typography, spacing, selection mark, and opening animation. They work with mouse and keyboard (Arrow keys, Home/End, Enter/Space, Escape, click outside).
- **Languages:** English (default) and Persian, with instant direction switching (LTR/RTL) and localized UI, dialogs, alerts, and chat messages.
- **Themes:** System (default, follows the OS live), Dark, and Light.
- **About dialog:** author `roy2418` with links to the repository, releases, and issues, a language-aware demo GIF preview, and the list of preset providers with their logos.
- **Local and private by design:** chats and test results are kept in memory for the current tab only; profile data stays in your browser/app storage.

## 📦 Download

Everything is published on the [Releases page](https://github.com/roy2418/api-checker/releases). Release **v1.1.0** has two downloads:

| Build | Best for | Direct download (v1.1.0) |
| --- | --- | --- |
| **Windows portable** | Windows 10/11 x64; native HTTP bridge + DPAPI key storage | [⬇️ API.Checker-portable-win-x64.zip](https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-portable-win-x64.zip) |
| **Web bundle (HTML)** | Linux, macOS, Windows or any modern browser; no install, no native bridge | [⬇️ API.Checker-web-bundle.zip](https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-web-bundle.zip) |

> The web bundle is attached to the same `v1.1.0` release. If it is not listed yet, attach `dist/API.Checker-web-bundle.zip` to that release (see [GITHUB_UPLOAD.md](GITHUB_UPLOAD.md)) or build it with `scripts/build-web-bundle.ps1`.

### Run the Windows portable build

1. Download the portable zip from the release.
2. Extract it; everything is inside the single `API.Checker-win-x64\` folder. Put that folder anywhere you can write to (for example `D:\Tools\API.Checker-win-x64`).
3. Open the folder and run **`API Checker.exe`**. No installer and no Administrator rights are needed.

### Requirements

| Requirement | Details |
| --- | --- |
| Windows | 64-bit Windows 10 version 1809 (build 17763) or newer, or Windows 11 x64 |
| WebView2 Runtime | Microsoft Edge WebView2 Runtime (Evergreen, x64). Windows 11 includes it, and most Windows 10 PCs already have it. If it is missing, the app shows a precise message and can open Microsoft's official download page: <https://developer.microsoft.com/microsoft-edge/webview2/> |
| .NET Framework | 4.6.2 or newer. It is included with supported Windows 10/11 versions; the app is compiled against 4.6.2 reference assemblies. |
| Network | Required only for calling your API provider. The UI itself works offline. |

**Portable behaviour:** API requests go through the app's native `HttpClient` bridge, so browser CORS does not block them. API keys are encrypted with Windows DPAPI for the current Windows user (`data/secrets.dat`) and are not written to `localStorage`. Safe mode deletes that file and keeps keys in memory only. Data lives next to the exe in `data/`; if the folder is read-only, `%LOCALAPPDATA%\API Checker` is used. DPAPI keys must be re-entered if you move the folder to another Windows user or PC.

## 🌐 Web version

The web version is the repository's [`index.html`](index.html) together with [`logo.png`](logo.png). Open `index.html` in Chrome, Edge, Firefox or Safari — no server or build step is required. You can also use it from any static web host.

For Linux, macOS or an offline copy on Windows, use the **web bundle** from the Downloads table above (`API.Checker-web-bundle.zip`). Extract it; everything is inside the `API.Checker-web\` folder. Keep that folder together and open `API.Checker-web\index.html`. The bundle contains no `secrets.dat`, `data/`, or temporary files.

**GitHub Pages:** the web version is live at <https://roy2418.github.io/api-checker/>. Every push to `main` redeploys it automatically; no extra files are required beyond the root `index.html`, `logo.png` and `assets/` folder.

> The web version stores profiles/settings in the browser's `localStorage` and calls APIs directly from your browser, so CORS rules apply. Use **Proxy URL** in settings if a provider blocks browser requests. Local files opened with `file://` and the Pages site have separate browser storage.

## 🧭 Base URL helper

1. In the Provider card, click **Detect from site** under the Base URL field.
2. Paste a site address or login link, for example `https://app.example.com/login`.
3. The helper normalizes the input and suggests clean bases such as `https://api.example.com/v1`, `https://app.example.com/v1`, `https://example.com/v1`, and `https://example.com/api/v1` (exactly up to `/v1`).
4. Optionally click **Check candidates**: each suggested URL is tested with `GET /models` using the current API key. The dialog shows models found, HTTP status, or a CORS/network message and stays responsive on failure.
5. Use **Use** to fill the field, **Use & test** to fill it and fetch `/models`, or type a Base URL manually.

For local servers, addresses like `127.0.0.1:8787/login` become `http://127.0.0.1:8787/v1` and `http://127.0.0.1:8787/api/v1`.

## 🧩 Preset providers

The **Preset provider** dropdown sits under the Base URL helper. It contains:

- **Google AI Studio (Gemini)** — a native Gemini mode with the fixed base `https://generativelanguage.googleapis.com/v1beta`, a bundled Gemini logo, `freeTier: true`, `defaultDelayMs: 500`, and `keyPrefix: "AIza"` in `providers.json`. The Base URL field is hidden; enter only your API key. **Fetch Models** uses Gemini `models.list` (`generateContent` models only, with pagination), and tests/chat use `models/{model}:generateContent` with the `x-goog-api-key` header.
- **OpenAI-compatible (custom)** — returns to the previous custom mode and restores its Base URL exactly.

### Live list: `providers.json`

The repo-root [`providers.json`](providers.json) is the live source for preset providers. Each entry has `id`, `name`, `type` (`gemini` or `openai-compatible`), `baseUrl`, `freeTier`, `defaultDelayMs`, `keyPrefix`, and `logo`. The same list is embedded as an offline fallback.

Click **Update Providers** in the Provider card to fetch:

`https://raw.githubusercontent.com/roy2418/api-checker/main/providers.json`

- On success the list is applied immediately and cached in `localStorage`; the status reads **Updated from GitHub**.
- On HTTP, JSON, CORS, network, or timeout failure the app shows an error, clears the cache, and falls back to the built-in list without crashing.
- A fresh page load uses the cached list when available, otherwise the built-in list.
- Logos prefer bundled local files under `assets/providers/`; an optional HTTPS logo URL is allowed, and any missing/failed image falls back to provider initials (never a broken-image icon).

To propose a free provider, open the repository's Issues page and use the **Suggest a free provider** form (defined in [`.github/ISSUE_TEMPLATE/provider-suggestion.yml`](.github/ISSUE_TEMPLATE/provider-suggestion.yml)). Gemini keeps the previous custom Base URL stored, so switching back does not lose it.

## ⚙️ Queue, rate limits, and retry

Test All is driven by a single controlled queue: concurrency comes from **Test settings**, and the minimum spacing between request starts comes from the active provider's `defaultDelayMs` (500 ms for Gemini, 0 ms for the custom OpenAI-compatible mode). The progress line shows the current concurrency, timeout, and delay.

- **Healthy** rows show response time in ms.
- **Rate-limited / Queued** covers 429/503 results; a row waiting for its automatic retry is shown as **Queued** with the reason and countdown.
- **Auth error** is a distinct 401/403 state and is never retried.
- **Network / CORS / Timeout** is a distinct state; timeouts show the configured seconds.
- **Auto Retry** (default on) retries 429/503 and network/timeout failures. It honors `Retry-After` when present; otherwise it uses 1s, then 2s exponential backoff (maximum 3 attempts).
- With Auto Retry off, retryable failures stay available for **Retry Queued** in the Test settings card. The button count shows how many models are waiting and sends a fresh manual attempt only for those models.

## 📱 Android (scaffold, APK not built yet)

An Android WebView wrapper project lives in [`mobile/android`](mobile/android) with setup notes in [`mobile/README.md`](mobile/README.md). It targets `minSdk 21` (Android 5.0) and `targetSdk 35`; Gradle copies the root `index.html` and `logo.png` into the APK assets automatically.

Important differences from the Windows portable build:

- **No Windows DPAPI on Android.** API keys stay in WebView `localStorage` in plain text unless Safe mode is on. There is no Android Keystore integration yet.
- **CORS still applies.** Requests come from the WebView's `file://` origin, so a provider must allow CORS or you need a local **Proxy URL** (unlike the Windows build's native HTTP bridge).
- **Modern WebView required.** The app installs on API 21, but an old stock Android 5 WebView may not run the modern JavaScript. Update Android System WebView or use a newer device.
- **No APK is attached to v1.1.0.** Build it with Android Studio (Ladybug or newer) or `gradlew.bat assembleDebug` from `mobile/android`; release signing is up to you.

## 🔐 Security and privacy

- Profiles, model lists, and settings are stored in the current browser's `localStorage` (or WebView app data). Chats and test results are never saved to disk.
- In the web and Android versions, keys are stored in plain text in `localStorage` unless **Safe mode** is enabled. On a shared computer, turn Safe mode on.
- The Windows portable build encrypts keys with DPAPI for the current user and keeps them out of `localStorage`.
- User/model text is always rendered as escaped text, not HTML.
- Use **Proxy URL** only with a local or fully trusted proxy — your API key travels through it.
- Never commit `secrets.dat`, a `data/` folder, logs, or `.apk`/keystore files. They are covered by [`.gitignore`](.gitignore).

## 🛠️ Build from source

**Windows portable** (Windows x64, .NET Framework `csc.exe`, PowerShell; no Rust/Tauri or Node required):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1
```

The script builds `portable/API.Checker-win-x64/`: the web app, GIFs, and provider logos go in `app/`, brand icons in `brand/`, WebView2 license files in `licenses/`, and `API Checker.exe` plus the WebView2 runtime DLLs stay together at the root so WebView2 keeps loading. It compiles `desktop/Program.cs` against the vendored .NET Framework 4.6.2 reference assemblies and creates `portable/API.Checker-portable-win-x64.zip` with the single root folder `API.Checker-win-x64/`.

**Android scaffold:** open `mobile/android` in Android Studio, or run `.\gradlew.bat assembleDebug` there (JDK 17, Android SDK Platform 35). See [`mobile/README.md`](mobile/README.md).

**Web:** edit `index.html` and `logo.png` directly. The page is a single self-contained HTML file plus the local logo asset.

**Web bundle:** build a clean zip for Releases (Linux/macOS/Windows browsers) with:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-web-bundle.ps1
```

This creates `dist/API.Checker-web/` and `dist/API.Checker-web-bundle.zip`. The zip contains the single root folder `API.Checker-web/` with `index.html`, `logo.png`, `logo.ico`, `assets/demo-en.gif`, `assets/demo-fa.gif`, `assets/providers/…` and `README.txt`.

### Project layout

```text
index.html                    Web app (plus logo.png)
logo.png / logo.ico           Transparent brand logo and Windows icon
README.md / README.fa.md      English and Persian documentation
GITHUB_UPLOAD.md              Upload, release and Pages guide
providers.json                Live preset-provider list (raw GitHub source)
assets/                       demo GIFs, real UI screenshots, assets/providers/ logos
scripts/                      build-web-bundle.ps1 and the web bundle README
dist/                         Generated API.Checker-web folder + zip (git-ignored; attach to Releases)
desktop/                      WebView2 host, DPAPI bridge and Windows build script
mobile/                       Android WebView scaffold and build notes
portable/                     Generated API.Checker-win-x64 folder + zip (git-ignored; use Releases)
.github/                      Windows build workflow + provider suggestion issue form
```

## 💬 Contributing and issues

Contributions and feedback are welcome. Open an [issue](https://github.com/roy2418/api-checker/issues) for a bug report or idea, or send a pull request against `main`.

- Keep the app dependency-free and single-file on the web side.
- If you change UI text, update both English and Persian strings and test both directions.
- If you change the web UI, check the Windows portable build too (`desktop/build.ps1` copies the root web files).
- Never attach API keys, tokens, or personal data to an issue or screenshot.
- Screenshots and both demo GIFs live in `assets/`; refresh them after major UI changes.

If API Checker is useful to you, a ⭐ on the [repository](https://github.com/roy2418/api-checker) is appreciated.

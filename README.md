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
- **Controlled Test All:** checks every model with configurable concurrency (1–10) and per-model timeout (5–120 seconds). Live statuses show checking (animated), active with response time in ms, rate-limited (429, orange), and error/inactive with a short code or explanation.
- **Find the signal:** filter All / Active / Errors, sort active models first and fastest first, and copy the active model IDs with one click.
- **Test chat:** click a model to open a compact chat window, send messages, keep context across turns, stop a slow response, clear the chat, and see real errors (including 429 and CORS guidance).
- **Base URL helper:** not sure which Base URL to use? Paste a website or login link under Base URL → **Detect from site**. The helper strips paths such as `/login` or `/dashboard`, normalizes the protocol, suggests clean URLs (typically `https://api.<domain>/v1`), and lets you apply, test, or enter a Base URL manually.
- **Clean, consistent dropdowns:** profile, Language, and Theme menus share the same styling — border, shadow, typography, spacing, selection mark, and opening animation. They work with mouse and keyboard (Arrow keys, Home/End, Enter/Space, Escape, click outside).
- **Languages:** English (default) and Persian, with instant direction switching (LTR/RTL) and localized UI, dialogs, alerts, and chat messages.
- **Themes:** System (default, follows the OS live), Dark, and Light.
- **About dialog:** author `roy2418` with links to the repository, releases, and issues, plus a language-aware demo GIF preview.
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
2. Extract the folder to any location you can write to (for example `D:\Tools\API Checker`).
3. Run **`API Checker.exe`**. No installer and no Administrator rights are needed.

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

For Linux, macOS or an offline copy on Windows, use the **web bundle** from the Downloads table above (`API.Checker-web-bundle.zip`). Extract it, keep `index.html`, `logo.png`, `logo.ico` and the `assets/` folder together, then open `index.html`. The bundle contains no `secrets.dat`, `data/`, or temporary files.

**GitHub Pages status:** Pages is **not enabled yet** (checked while preparing these docs). Everything needed is already in the repository root, so no extra files are required. To publish the web version:

1. Open the repository on GitHub → **Settings → Pages**.
2. Under **Build and deployment**, choose **Deploy from a branch**.
3. Select branch **`main`**, folder **`/ (root)`**, and click **Save**.
4. The web app will be available at <https://roy2418.github.io/api-checker/> once deployment finishes.

> The web version stores profiles/settings in the browser's `localStorage` and calls APIs directly from your browser, so CORS rules apply. Use **Proxy URL** in settings if a provider blocks browser requests. Local files opened with `file://` and the Pages site have separate browser storage.

## 🧭 Base URL helper

1. In the Provider card, click **Detect from site** under the Base URL field.
2. Paste a site address or login link, for example `https://app.example.com/login`.
3. The helper normalizes the input and suggests clean bases such as `https://api.example.com/v1`, `https://app.example.com/v1`, `https://example.com/v1`, and `https://example.com/api/v1` (exactly up to `/v1`).
4. Use **Use** to fill the field, **Use & test** to fill it and fetch `/models`, or type a Base URL manually.

For local servers, addresses like `127.0.0.1:8787/login` become `http://127.0.0.1:8787/v1` and `http://127.0.0.1:8787/api/v1`.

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

The script copies the web app and its demo GIF assets into `portable/API Checker/app/`, compiles `desktop/Program.cs` against the vendored .NET Framework 4.6.2 reference assemblies, places the WebView2 files and icon next to `API Checker.exe`, and creates `portable/API Checker-portable-win-x64.zip`.

**Android scaffold:** open `mobile/android` in Android Studio, or run `.\gradlew.bat assembleDebug` there (JDK 17, Android SDK Platform 35). See [`mobile/README.md`](mobile/README.md).

**Web:** edit `index.html` and `logo.png` directly. The page is a single self-contained HTML file plus the local logo asset.

**Web bundle:** build a clean zip for Releases (Linux/macOS/Windows browsers) with:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-web-bundle.ps1
```

This creates `dist/API.Checker-web-bundle.zip` containing `index.html`, `logo.png`, `logo.ico`, `assets/demo-en.gif`, `assets/demo-fa.gif` and `README.txt`.

### Project layout

```text
index.html                    Web app (plus logo.png)
logo.png / logo.ico           Transparent brand logo and Windows icon
README.md / README.fa.md      English and Persian documentation
GITHUB_UPLOAD.md              Upload, release and Pages guide
assets/                       demo-en.gif, demo-fa.gif and real UI screenshots
scripts/                      build-web-bundle.ps1 and the web bundle README
dist/                         Generated web bundle (git-ignored; attach to Releases)
desktop/                      WebView2 host, DPAPI bridge and Windows build script
mobile/                       Android WebView scaffold and build notes
portable/                     Generated portable build (git-ignored; use Releases)
.github/workflows/            Automatic Windows portable build
```

## 💬 Contributing and issues

Contributions and feedback are welcome. Open an [issue](https://github.com/roy2418/api-checker/issues) for a bug report or idea, or send a pull request against `main`.

- Keep the app dependency-free and single-file on the web side.
- If you change UI text, update both English and Persian strings and test both directions.
- If you change the web UI, check the Windows portable build too (`desktop/build.ps1` copies the root web files).
- Never attach API keys, tokens, or personal data to an issue or screenshot.
- Screenshots and both demo GIFs live in `assets/`; refresh them after major UI changes.

If API Checker is useful to you, a ⭐ on the [repository](https://github.com/roy2418/api-checker) is appreciated.

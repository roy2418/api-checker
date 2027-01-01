# Media

Real captures of the API Checker web UI using a local mock API and demo data. No real API keys are shown.

| File | What it shows |
| --- | --- |
| `demo-en.gif` | English quick tour: main UI, profile dropdown, Base URL helper, About, Theme menu (System), Dark theme |
| `demo-fa.gif` | Persian quick tour with RTL layout: main UI, profile dropdown, Base URL helper, About, Theme menu (System), Dark theme |
| `screenshot-main.png` | Main UI, light theme (English) |
| `screenshot-dropdowns.png` | Unified profile dropdown |
| `screenshot-base-url-helper.png` | Base URL helper with normalized suggestions |
| `screenshot-about.png` | About dialog with `roy2418` links and the language-aware GIF preview |
| `screenshot-theme-menu.png` | Theme menu with System selected |
| `screenshot-dark.png` | Main UI, dark theme |
| `screenshot-main-fa.png` | Persian UI, RTL layout |

The screenshots are 1440×1000 PNGs. Both `demo-en.gif` and `demo-fa.gif` are 960×667, 6 frames, looping.

Provider logos live in `assets/providers/`. The bundled `google-ai-studio.svg` is the Gemini logo used in the preset dropdown, selected-provider trigger, and About provider list. Future providers can point their `logo` field at a local `assets/providers/...` file (preferred) or an HTTPS URL; missing or failed images fall back to initials.

## How the app uses these files

The About dialog includes an `<img id="aboutDemoGif">` preview. Its source is chosen by the selected UI language:

- English → `assets/demo-en.gif`
- فارسی → `assets/demo-fa.gif`

If one GIF is missing, the app falls back to the other language's GIF; if both are missing, it hides the image and shows a short localized notice instead of a broken image. The web bundle (`dist/API.Checker-web-bundle.zip`) and the Windows portable build include both GIFs.

If the UI changes, retake the screenshots from the root `index.html` and rebuild both GIFs. Keep these filenames so both READMEs and the app's About preview stay valid.

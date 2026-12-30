API Checker — Web bundle
========================

Open index.html in a modern browser (Chrome, Edge, Firefox or Safari). No server or install is needed.
Keep this README.txt, logo.png, logo.ico and the assets/ folder next to index.html.

The About dialog plays assets/demo-en.gif in English and assets/demo-fa.gif in Persian.
If one GIF is missing, the app falls back to the other one; if both are missing, a short notice is shown instead.

What's inside
-------------
index.html            The complete web app (single HTML file)
logo.png              Brand logo and favicon
logo.ico              Windows icon (for shortcuts)
assets/demo-en.gif    English demo GIF
assets/demo-fa.gif    Persian demo GIF
README.txt            This file

Notes
-----
- Profiles, model lists and settings are stored in this browser's localStorage.
- Chats and test results stay in memory until you close the tab.
- API requests go directly from your browser to the provider, so CORS rules apply.
  If a provider blocks browser requests, enter a local Proxy URL in settings.
- Safe mode keeps the API key out of localStorage and only in memory for this tab.
- On the web, API keys are stored as plain text in localStorage unless Safe mode is on.
- The Windows portable build (separate download) adds native HTTP and Windows DPAPI.

Project: https://github.com/roy2418/api-checker
Releases: https://github.com/roy2418/api-checker/releases
Issues:   https://github.com/roy2418/api-checker/issues

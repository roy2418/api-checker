# راهنمای آپلود و انتشار API Checker

## وضعیت فعلی GitHub

- مخزن: <https://github.com/roy2418/api-checker> — شاخه `main`
- نسخه منتشرشده: **[v1.1.0](https://github.com/roy2418/api-checker/releases/tag/v1.1.0)**
- نسخه وب: <https://roy2418.github.io/api-checker/> (با هر push روی `main` خودکار deploy می‌شود)

> طبق درخواست این مرحله، فعلاً commit/push یا بازسازی Release انجام نشده است. تغییرات فعلی فقط در پوشه کاری محلی هستند.

## این مرحله چه چیزی اضافه می‌کند؟

- فقط **Google AI Studio (Gemini)** و **OpenAI-compatible (custom)** در فهرست پریست‌ها مانده‌اند.
- `providers.json` در ریشه مخزن، منبع زنده فهرست پریست‌ها است؛ دکمه **Update Providers** آن را از `raw.githubusercontent.com` می‌خواند و fallback داخلی/کش دارد.
- لوگوی Gemini در `assets/providers/google-ai-studio.svg` و نمایش آن در دراپ‌داون، کارت و About.
- قالب Issue برای پیشنهاد پرووایدر رایگان در `.github/ISSUE_TEMPLATE/provider-suggestion.yml`.
- صف کنترل‌شده تست (concurrency + `defaultDelayMs`)، وضعیت‌های تفکیک‌شده، Auto Retry و دکمه Retry Queued.
- اسکریپت‌های بیلد حالا پوشه `assets/providers/` را هم داخل خروجی‌ها کپی می‌کنند.

## فایل‌های تغییریافته/جدید

از زمان آخرین commit روی GitHub، این فایل‌ها تغییر کرده یا اضافه شده‌اند (دو مرحله توسعه):

```text
index.html
providers.json                                   (جدید)
assets/providers/google-ai-studio.svg            (جدید)
assets/README.md
.github/ISSUE_TEMPLATE/provider-suggestion.yml   (جدید)
.github/workflows/windows-build.yml
desktop/Program.cs
desktop/build.ps1
desktop/portable-README.txt
scripts/build-web-bundle.ps1
scripts/web-bundle-README.txt
README.md
README.fa.md
GITHUB_UPLOAD.md
```

خروجی‌های محلی `portable/`، `dist/` و `.build/` در Git نیستند. برای این مرحله نیازی به بازسازی/جایگزینی Assetهای Release نیست؛ بعد از تأیید می‌توان در مرحله انتشار، zipهای جدید را ساخت و به Release اضافه کرد.

## کارهای دستی لازم روی GitHub (بعد از تأیید)

### ۱) commit و push

```powershell
cd "C:\Users\ASUS\Desktop\agant"
git status --short

git add index.html providers.json assets/providers assets/README.md .github/ISSUE_TEMPLATE/provider-suggestion.yml .github/workflows/windows-build.yml desktop scripts README.md README.fa.md GITHUB_UPLOAD.md
git commit -m "Add live Gemini provider registry, logos, queue and retry controls"
git push origin main
```

اگر `git` در PATH نبود، از `& "C:\Program Files\Git\cmd\git.exe" ...` استفاده کن.

### ۲) فعال‌شدن منبع زنده `providers.json`

هیچ تنظیم دیگری در GitHub لازم نیست؛ فقط `providers.json` باید در شاخه `main` باشد. بعد از push این آدرس باید 200 بدهد:

<https://raw.githubusercontent.com/roy2418/api-checker/main/providers.json>

سپس در برنامه (نسخه وب/Pages یا local) دکمه **Update Providers** را بزن؛ وضعیت باید به **Updated from GitHub** تغییر کند. اگر 404 یا خطای شبکه بدهد، برنامه طبق طراحی به لیست داخلی برمی‌گردد.

### ۳) قالب Issue

بعد از push، در تب Issues مخزن باید گزینه **Suggest a free provider** دیده شود (از `.github/ISSUE_TEMPLATE/provider-suggestion.yml`). نیازی به ساختن Label نیست.

### ۴) GitHub Pages

چون Pages فعال است، بعد از push نسخه وب جدید خودکار deploy می‌شود. بعد از چند دقیقه صفحه <https://roy2418.github.io/api-checker/> را باز کن و وجود **Preset provider**، لوگوی Gemini، **Update Providers** و بخش **Auto Retry / Retry Queued** را بررسی کن.

## ساخت مجدد خروجی‌ها (فقط برای تست/انتشار بعدی)

```powershell
# تست بیلد در پوشه موقت تا خروجی‌های Release دست نخورند:
powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1 -OutputDir .build\portable-test -SkipZip
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-web-bundle.ps1 -OutputDir .build\web-test

# ساخت واقعی (بعد از تأیید، برای انتشار):
powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-web-bundle.ps1
```

## چک‌لیست بعد از push

- [ ] `providers.json` از GitHub raw قابل خواندن است و فقط Google AI Studio (Gemini) را دارد.
- [ ] **Update Providers** در برنامه وضعیت «Updated from GitHub» را نشان می‌دهد.
- [ ] قالب Issue «Suggest a free provider» در GitHub دیده می‌شود.
- [ ] لوگوی Gemini در دراپ‌داون، کارت و About نمایش داده می‌شود.
- [ ] وضعیت‌های Healthy، Rate-limited/Queued، Auth error و Network/CORS/Timeout در Test All دیده می‌شوند.
- [ ] Auto Retry و Retry Queued کار می‌کنند و `Retry-After`/Backoff رعایت می‌شود.
- [ ] `secrets.dat`، `data/`، `dist/`، `portable/` و `.build/` در مخزن نیستند.

# راهنمای آپلود و انتشار مستندات API Checker

## وضعیت فعلی مخزن

- مخزن: <https://github.com/roy2418/api-checker> — شاخه `main`
- نسخه منتشرشده: **[v1.1.0](https://github.com/roy2418/api-checker/releases/tag/v1.1.0)**
- فایل ضمیمه Release: `API.Checker-portable-win-x64.zip`
- دانلود مستقیم: <https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-portable-win-x64.zip>
- نسخه وب: `index.html` و `logo.png` در ریشه مخزن هستند؛ **GitHub Pages هنوز فعال نیست** (در زمان آماده‌سازی این راهنما بررسی شد).

این راهنما برای آپلود همین تغییرات مستندات است: `README.md` انگلیسی، `README.fa.md` فارسی، پوشه `assets/` (GIF و اسکرین‌شات‌ها) و همین فایل. نیازی به ساخت Release جدید برای تغییرات مستندات نیست.

## ۱) بررسی تغییرات

در PowerShell وارد پوشه پروژه شو:

```powershell
cd "C:\Users\ASUS\Desktop\agant"
git status --short
```

اگر دستور `git` شناخته نشد، Git for Windows را نصب کن یا از مسیر کامل استفاده کن (روی این سیستم در `C:\Program Files\Git\cmd\git.exe` بود):

```powershell
& "C:\Program Files\Git\cmd\git.exe" status --short
```

فایل‌های این به‌روزرسانی باید شامل این‌ها باشند:

```text
README.md
README.fa.md
GITHUB_UPLOAD.md
assets/demo.gif
assets/screenshot-main.png
assets/screenshot-main-fa.png
assets/screenshot-dropdowns.png
assets/screenshot-base-url-helper.png
assets/screenshot-about.png
assets/screenshot-theme-menu.png
assets/screenshot-dark.png
```

مطمئن شو این‌ها staged نمی‌شوند: `portable/`، `.build/`، `**/data/`، `**/secrets.dat`، `*.log`، `*.apk`، `*.aab`، `*.keystore`، `mobile/android/local.properties` و خروجی‌های Gradle. همه در `.gitignore` هستند.

## ۲) Commit و push (روش Git)

```powershell
git add README.md README.fa.md GITHUB_UPLOAD.md assets
git status
git commit -m "Docs: bilingual README, real screenshots and demo GIF"
git push origin main
```

اگر فایل تغییرکرده دیگری هم عمداً داری، آن را هم اضافه کن. اگر push با خطای `rejected` روبه‌رو شد:

```powershell
git pull --rebase origin main
git push origin main
```

ورود با Git Credential Manager یا Personal Access Token انجام می‌شود. توکن را در فایل‌های پروژه یا چت قرار نده.

### روش جایگزین: GitHub Desktop

1. GitHub Desktop را باز کن و مخزن محلی `C:\Users\ASUS\Desktop\agant` را انتخاب کن.
2. در تب **Changes** فایل‌های بالا را بررسی و stage کن.
3. Commit با پیام `Docs: bilingual README, real screenshots and demo GIF`.
4. **Push origin** را بزن.

## ۳) بررسی بعد از push

- [ ] صفحه اصلی مخزن `README.md` انگلیسی را نشان می‌دهد.
- [ ] لینک بالای README به `README.fa.md` کار می‌کند و در نسخه فارسی هم لینک بازگشت به English هست.
- [ ] GIF نمایشی و همه اسکرین‌شات‌ها در GitHub لود می‌شوند (مسیرها نسبت به ریشه‌اند: `assets/...`).
- [ ] لینک مستقیم دانلود Release v1.1.0 کار می‌کند.
- [ ] بخش «وضعیت نسخه وب» در README با واقعیت مخزن هماهنگ است.

## ۴) Release v1.1.0 و لینک دانلود

Release از قبل منتشر شده است. صفحه آن:

<https://github.com/roy2418/api-checker/releases/tag/v1.1.0>

لینک مستقیم فایل:

<https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-portable-win-x64.zip>

نام فایل روی GitHub با نقطه است (`API.Checker-portable-win-x64.zip`)؛ لینک‌های README هم دقیقاً همین نام را دارند. اگر بعداً فایل Release را عوض کردی، از **Releases → Edit release** فایل قدیمی را حذف و نسخه جدید را با همان نام آپلود کن، یا لینک README را با نام جدید به‌روز کن. دکمه/لینک دانلود در README یک لینک Markdown معمولی است و به تنظیم خاصی در GitHub نیاز ندارد. برای اینکه Release به‌عنوان Latest نمایش داده شود، هنگام ویرایش گزینه **Set as the latest release** را روشن نگه دار.

## ۵) نسخه وب و فعال‌سازی GitHub Pages

نسخه وب از قبل در ریشه مخزن است:

- [`index.html`](index.html)
- [`logo.png`](logo.png)

Pages در حال حاضر فعال نیست. برای انتشار:

1. در GitHub وارد **Settings → Pages** شو.
2. در **Build and deployment** گزینه **Deploy from a branch** را انتخاب کن.
3. Branch را **`main`** و Folder را **`/ (root)`** بگذار و **Save** را بزن.
4. چند دقیقه صبر کن تا deployment تمام شود؛ آدرس نسخه وب این خواهد بود:
   <https://roy2418.github.io/api-checker/>

هیچ فایل یا workflow اضافه‌ای برای این روش لازم نیست. اگر بعد از فعال‌سازی، README را به‌روز کردی، جمله «Pages هنوز فعال نیست» را به لینک زنده تغییر بده. توجه: `localStorage` نسخه Pages با نسخه `file://` یکی نیست و CORS در نسخه وب اعمال می‌شود.

> اگر می‌خواهی نسخه وب را به‌صورت فایل آفلاین در Release هم داشته باشی، می‌توانی `index.html` و `logo.png` را zip کنی و به همان Release ضمیمه کنی؛ اما برای نمایش آنلاین، GitHub Pages کافی است.

## ۶) GitHub Actions (اختیاری)

workflow موجود در `.github/workflows/windows-build.yml` با تغییر `index.html`، `desktop/**` یا اجرای دستی، نسخه پرتابل را روی `windows-latest` می‌سازد و zip را به‌عنوان Artifact در تب Actions قرار می‌دهد. تغییرات صرفاً مستندات (README/assets) این workflow را اجرا نمی‌کنند؛ این طبیعی است.

## چک‌لیست نهایی

- [ ] `README.md` انگلیسی و `README.fa.md` فارسی در ریشه مخزن هستند.
- [ ] هر دو فایل لینک جابه‌جایی زبان در بالا دارند.
- [ ] `assets/demo.gif` و اسکرین‌شات‌ها آپلود شده‌اند.
- [ ] `secrets.dat`، `data/`، `portable/` و `.build/` در مخزن نیستند.
- [ ] Release v1.1.0 و فایل `API.Checker-portable-win-x64.zip` سالم هستند.
- [ ] (اختیاری) GitHub Pages فعال است و `https://roy2418.github.io/api-checker/` باز می‌شود.
- [ ] (اختیاری) در صورت فعال‌شدن Pages، وضعیت «فعال نشده» در READMEها به‌روز شده است.

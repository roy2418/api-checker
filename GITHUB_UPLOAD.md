# راهنمای آپلود و انتشار API Checker

## وضعیت فعلی GitHub

- مخزن: <https://github.com/roy2418/api-checker> — شاخه `main`
- نسخه منتشرشده: **[v1.1.0](https://github.com/roy2418/api-checker/releases/tag/v1.1.0)**
- فایل ضمیمه فعلی Release: `API.Checker-portable-win-x64.zip` (نسخه قدیمی؛ با zip بازسازی‌شده جایگزین شود)
- دانلود مستقیم پرتابل: <https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-portable-win-x64.zip>
- نسخه وب: `index.html`، `logo.png` و `assets/` در ریشه مخزن هستند؛ **GitHub Pages هنوز فعال نیست**.
- بسته وب آماده ضمیمه‌شدن به Release: `dist/API.Checker-web-bundle.zip`

این به‌روزرسانی شامل سه بخش است:

1. تغییر کد برنامه برای عوض‌شدن GIF پنجره About با زبان انتخاب‌شده (`index.html` و نسخه پرتابل).
2. اضافه‌شدن `assets/demo-en.gif` و `assets/demo-fa.gif` و ساخت بسته وب (`scripts/build-web-bundle.ps1`).
3. به‌روزرسانی READMEها و همین راهنما برای دانلود دو نسخه (پرتابل ویندوز + بسته وب).

`dist/API.Checker-web-bundle.zip` و `portable/` در Git نیستند (`.gitignore`)؛ zipها باید به‌صورت دستی به Release ضمیمه شوند.

## ۱) بررسی و آپلود فایل‌ها

در PowerShell وارد پوشه پروژه شو:

```powershell
cd "C:\Users\ASUS\Desktop\agant"
git status --short
```

اگر `git` در PATH نبود:

```powershell
& "C:\Program Files\Git\cmd\git.exe" status --short
```

فایل‌هایی که باید در این commit باشند:

```text
index.html                         (پیش‌نمایش GIF وابسته به زبان در About)
desktop/build.ps1                  (کپی‌کردن assets داخل نسخه پرتابل)
.gitignore                         (اضافه‌شدن dist/)
README.md                          (انگلیسی؛ GIF انگلیسی، دانلود بسته وب)
README.fa.md                       (فارسی؛ GIF فارسی، دانلود بسته وب)
GITHUB_UPLOAD.md                   (همین راهنما)
assets/README.md
assets/demo-en.gif                 (جدید؛ جایگزین demo.gif قدیمی)
assets/demo-fa.gif                 (جدید)
assets/screenshot-about.png        (به‌روز؛ About با پیش‌نمایش GIF)
assets/screenshot-main.png
assets/screenshot-main-fa.png
assets/screenshot-dropdowns.png
assets/screenshot-base-url-helper.png
assets/screenshot-theme-menu.png
assets/screenshot-dark.png
scripts/build-web-bundle.ps1       (اسکریپت ساخت zip وب)
scripts/web-bundle-README.txt      (README داخل zip وب)
```

اگر `assets/demo.gif` قبلاً در مخزن بوده، با `git add` حذفش هم stage می‌شود؛ در نسخه جدید لینکی به آن نیست.

فایل‌های زیر را **commit نکن** (خارج از Git هستند و در `.gitignore` آمده‌اند): `dist/`، `portable/`، `.build/`، `**/data/`، `**/secrets.dat`، `*.log`، `*.apk`، `*.aab`، `*.keystore`، `mobile/android/local.properties` و خروجی‌های Gradle.

### Commit و push

```powershell
git add index.html desktop/build.ps1 .gitignore README.md README.fa.md GITHUB_UPLOAD.md assets scripts
git status
git commit -m "Add language-aware demo GIFs and web bundle for Releases"
git push origin main
```

اگر فایل تغییرکرده دیگری هم عمداً داری، آن را هم اضافه کن. اگر push با خطای `rejected` روبه‌رو شد:

```powershell
git pull --rebase origin main
git push origin main
```

### روش جایگزین: GitHub Desktop

1. GitHub Desktop را باز کن و مخزن محلی `C:\Users\ASUS\Desktop\agant` را انتخاب کن.
2. در تب **Changes** فایل‌های بالا را stage کن.
3. Commit با پیام `Add language-aware demo GIFs and web bundle for Releases`.
4. **Push origin** را بزن.

## ۲) به‌روزرسانی فایل‌های Release (پرتابل + بسته وب)

دو فایل خروجی با نام‌های دقیقِ Release در پوشه `dist` آماده‌اند:

```text
C:\Users\ASUS\Desktop\agant\dist\API.Checker-portable-win-x64.zip   (کپی تغییرنام‌یافته از خروجی بازسازی‌شده؛ حدود ۵٫۶ مگابایت)
C:\Users\ASUS\Desktop\agant\dist\API.Checker-web-bundle.zip             (بسته وب؛ حدود ۳٫۴ مگابایت)
```

> فایل پرتابل فعلی روی Release v1.1.0 نسخه قدیمی (قبل از تغییرات GIF) است. برای اینکه دانلود پرتابل هم رفتار جدید را داشته باشد، آن را با zip بازسازی‌شده عوض کن. فایل `dist\API.Checker-portable-win-x64.zip` همان کپی با نام نقطه‌دار و آماده آپلود است.

### روش ساده: ضمیمه به همان v1.1.0

لینک‌های README به نسخه `v1.1.0` اشاره می‌کنند؛ پس همین روش توصیه می‌شود:

1. وارد <https://github.com/roy2418/api-checker/releases/tag/v1.1.0> شو.
2. روی **Edit release** بزن.
3. فایل قدیمی `API.Checker-portable-win-x64.zip` را از بخش Assets حذف کن.
4. از بخش **Attach binaries by dropping them here or selecting them**، این دو فایل را آپلود کن:
   - `C:\Users\ASUS\Desktop\agant\dist\API.Checker-portable-win-x64.zip`
   - `C:\Users\ASUS\Desktop\agant\dist\API.Checker-web-bundle.zip`
5. مطمئن شو نام فایل‌ها روی GitHub دقیقاً `API.Checker-portable-win-x64.zip` و `API.Checker-web-bundle.zip` است.
6. **Update release** را بزن (نیازی به ساخت Tag جدید نیست).
7. لینک‌های مستقیم زیر باید بعد از آپلود کار کنند (پاسخ 200):
   - <https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-portable-win-x64.zip> (حجم جدید حدود ۵٫۶ مگابایت)
   - <https://github.com/roy2418/api-checker/releases/download/v1.1.0/API.Checker-web-bundle.zip> (حدود ۳٫۴ مگابایت)

نکته: نام فایل‌ها در README با نقطه است؛ اگر نام فایل را روی GitHub تغییر دادی، لینک READMEها و همین راهنما را هم عوض کن. دکمه/لینک دانلود در README یک لینک Markdown معمولی است و به تنظیم دیگری در GitHub نیاز ندارد. گزینه **Set as the latest release** را هنگام Edit روشن نگه دار.

### روش جایگزین: ساخت Release بعدی (v1.1.1)

اگر ترجیح می‌دهی Release جدید بسازی:

1. **Releases → Draft a new release**، Tag جدید `v1.1.1`، عنوان `API Checker v1.1.1`.
2. **هر دو** فایل زیر را ضمیمه کن:
   - `C:\Users\ASUS\Desktop\agant\dist\API.Checker-portable-win-x64.zip`
   - `C:\Users\ASUS\Desktop\agant\dist\API.Checker-web-bundle.zip`
3. Tagهای داخل READMEها، `GITHUB_UPLOAD.md` و متن Release را از `v1.1.0` به `v1.1.1` عوض کن.
4. Publish release کن.

## ۳) بررسی بعد از push

- [ ] صفحه اصلی مخزن README انگلیسی را نشان می‌دهد و لینک بالای آن به `README.fa.md` کار می‌کند.
- [ ] GIF انگلیسی (`assets/demo-en.gif`) و فارسی (`assets/demo-fa.gif`) در GitHub لود می‌شوند.
- [ ] در برنامه، با تغییر زبان و باز کردن **About / درباره**، GIF به همان زبان عوض می‌شود (برای تست: صفحه را روی `file://` یا Pages باز کن؛ نسخه پرتابل هم همین assets را دارد).
- [ ] فایل پرتابل Release با نسخه بازسازی‌شده جایگزین شده و حجم جدیدش حدود ۵٫۶ مگابایت است.
- [ ] بسته وب به Release ضمیمه شده و لینک مستقیم آن 200 می‌دهد.
- [ ] لینک مستقیم پرتابل همچنان 200 می‌دهد.
- [ ] `secrets.dat`، `data/`، `dist/`، `portable/` و `.build/` در مخزن نیستند.

## ۴) نسخه وب و GitHub Pages

نسخه وب از فایل‌های ریشه استفاده می‌کند: `index.html`، `logo.png`، `logo.ico` و `assets/demo-en.gif` + `assets/demo-fa.gif` (برای پیش‌نمایش About). هیچ فایل جدیدی برای Pages لازم نیست.

Pages هنوز فعال نیست. برای فعال‌سازی:

1. GitHub → **Settings → Pages**
2. **Build and deployment → Deploy from a branch**
3. Branch: **`main`**، Folder: **`/ (root)`** → **Save**
4. آدرس نسخه وب بعد از deploy: <https://roy2418.github.io/api-checker/>

اگر Pages را فعال کردی، عبارت «Pages هنوز فعال نشده است» را در READMEها و همین فایل به لینک زنده به‌روز کن. `localStorage` نسخه Pages با نسخه `file://` یکی نیست و CORS در نسخه وب اعمال می‌شود.

## ۵) ساخت مجدد فایل‌ها (اختیاری)

```powershell
# نسخه پرتابل ویندوز (شامل app/assets/demo-*.gif)
powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1

# بسته وب تمیز (index.html + logo.png + logo.ico + GIFها + README.txt)
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\build-web-bundle.ps1
```

خروجی‌ها: `portable/API Checker-portable-win-x64.zip` و `dist/API.Checker-web-bundle.zip`.

## ۶) GitHub Actions (اختیاری)

workflow موجود در `.github/workflows/windows-build.yml` با تغییر `index.html`، `desktop/**` یا اجرای دستی، نسخه پرتابل را روی `windows-latest` می‌سازد و zip را به‌عنوان Artifact در تب Actions قرار می‌دهد. بسته وب فعلاً به‌صورت خودکار در workflow ساخته نمی‌شود و با اسکریپت بالا به‌صورت محلی ساخته و دستی ضمیمه می‌شود.

# راهنمای آپلود API Checker به گیت‌هاب

مخزن مقصد: <https://github.com/roy2418/api-checker>

در زمان آماده‌سازی این راهنما، مخزن عمومی و خالی بود و شاخه پیش‌فرض آن `main` بود. اگر بعداً در مخزن فایل یا commit اضافه کرده‌ای، قبل از push آن را `pull` کن.

> در این سیستم Git نصب نبود؛ بنابراین commit و push انجام نشده و این راهنما را باید روی سیستم خودت (یا با GitHub Desktop) اجرا کنی.

## ۱) فایل‌هایی که باید در Git باشند

این فایل‌ها و پوشه‌ها را commit کن:

```text
index.html
logo.png
logo.ico
README.md
GITHUB_UPLOAD.md
.gitignore
.gitattributes
.github/workflows/windows-build.yml

desktop/
  Program.cs
  app.manifest
  build.ps1
  portable-README.txt
  vendor/                 (WebView2 SDK، reference assemblyهای net462 و لایسنس‌ها)

mobile/
  README.md
  android/
    gradlew
    gradlew.bat
    gradle/wrapper/gradle-wrapper.jar
    gradle/wrapper/gradle-wrapper.properties
    settings.gradle
    build.gradle
    gradle.properties
    app/build.gradle
    app/src/main/AndroidManifest.xml
    app/src/main/java/com/roy2418/apichecker/MainActivity.java
    app/src/main/res/values/strings.xml
    app/src/main/res/mipmap-*/ic_launcher.png
```

این‌ها را **commit نکن** (در `.gitignore` هستند):

```text
portable/                          ← خروجی build؛ zip را در GitHub Releases آپلود کن
.build/
**/data/
**/secrets.dat
**/*.log
mobile/android/.gradle/
mobile/android/build/
mobile/android/app/build/
mobile/android/local.properties
mobile/android/app/src/main/assets/www/   ← با Gradle به‌صورت خودکار از ریشه کپی می‌شود
*.apk / *.aab / *.keystore / *.jks
.idea/ / .vscode/ / .DS_Store / Thumbs.db
```

## ۲) روش الف — Git در PowerShell (پیشنهادی)

### نصب Git
اگر Git نداری، Git for Windows را نصب کن: <https://git-scm.com/download/win>
بعد PowerShell را باز کن و بررسی کن:

```powershell
git --version
```

### تنظیم نام و ایمیل (فقط بار اول)
ایمیل همان ایمیل حساب گیت‌هاب یا ایمیل no-reply آن باشد:

```powershell
git config --global user.name "roy2418"
git config --global user.email "YOUR_GITHUB_EMAIL"
```

### ساخت commit و push
در PowerShell وارد پوشه پروژه شو:

```powershell
cd "C:\Users\ASUS\Desktop\agant"

git init -b main
# اگر Git قدیمی‌تر بود و -b را نشناخت:
# git init
# git branch -M main

git status --short
git add .
git status
```

در خروجی `git status` مطمئن شو این‌ها staged **نیستند**: `portable/`، `.build/`، `data/`، `secrets.dat`، `local.properties`، `*.apk`.

```powershell
git commit -m "Initial release: API Checker web, Windows portable source, Android wrapper"
```

حالا مخزن دور را وصل کن و push کن:

```powershell
git remote add origin https://github.com/roy2418/api-checker.git
git push -u origin main
```

اگر قبلاً remote را تنظیم کرده بودی:

```powershell
git remote set-url origin https://github.com/roy2418/api-checker.git
git push -u origin main
```

### ورود به گیت‌هاب
Git برای push از تو احراز هویت می‌خواهد. ساده‌ترین راه با Git for Windows، باز شدن مرورگر و ورود با حساب `roy2418` است (Git Credential Manager). اگر از Personal Access Token استفاده می‌کنی، آن را به‌جای رمز وارد کن و **هرگز توکن را داخل فایل‌های پروژه یا commit قرار نده**. توکن را در چت هم نفرست.

اگر push با خطای `rejected` مواجه شد (یعنی روی GitHub commit جدیدتری هست):

```powershell
git pull --rebase origin main
git push -u origin main
```

## ۲) روش ب — GitHub Desktop (بدون خط فرمان)

1. GitHub Desktop را نصب و با حساب `roy2418` وارد شو.
2. **File → Add local repository** و پوشه `C:\Users\ASUS\Desktop\agant` را انتخاب کن.
3. اگر گفت مخزن Git نیست، گزینه **create a repository** را بزن؛ نام `api-checker` و مسیر همان پوشه باشد.
4. در تب Changes، فقط فایل‌های checklist بالا را stage کن (portable/ و .build/ نباید باشند).
5. یک commit با پیام `Initial release: API Checker web, Windows portable source, Android wrapper` بساز.
6. اگر مخزن قبلاً به‌صورت remote وجود دارد، **Repository → Repository settings → Remote** و URL را `https://github.com/roy2418/api-checker.git` بگذار؛ سپس **Push origin**. اگر مخزن محلی تازه است، **Publish repository** را بزن و نام `api-checker` را وارد کن (Public، بدون Initialize با README چون مخزن از قبل ساخته شده).

## ۳) ساخت GitHub Release و آپلود نسخه پرتابل

فایل‌های build شده در Git نیستند؛ zip را به Releases ببر:

1. وارد <https://github.com/roy2418/api-checker/releases> شو.
2. **Draft a new release** را بزن.
3. Tag: `v1.1.0` (یا مثلاً `v1.0.0`؛ با `versionName` در `mobile/android/app/build.gradle` هماهنگ باشد).
4. Title: `API Checker v1.1.0`.
5. فایل زیر را با drag & drop به بخش **Attach binaries** اضافه کن:
   `C:\Users\ASUS\Desktop\agant\portable\API Checker-portable-win-x64.zip`
6. توضیح کوتاه بنویس (ویندوز x64، نیاز به WebView2 Runtime، تغییرات نسخه) و **Publish release** را بزن.

می‌توانی فایل `.exe` را هم جداگانه ضمیمه کنی، اما zip کامل‌تر است (DLLها، `app/`، آیکون و README را با هم دارد).

## ۴) اختیاری: GitHub Pages برای نسخه وب

چون `index.html` و `logo.png` در ریشه هستند:

1. **Settings → Pages**
2. Source: **Deploy from a branch** → Branch: `main` → Folder: `/ (root)` → **Save**
3. چند دقیقه بعد آدرس زیر فعال می‌شود:
   <https://roy2418.github.io/api-checker/>

نکته: `localStorage` هر origin جداست؛ پروفایل‌هایی که در نسخه `file://` ذخیره کرده‌ای در نسخه Pages دیده نمی‌شوند.

## ۵) اختیاری: ساخت خودکار ویندوز با GitHub Actions

ورک‌فلو `.github/workflows/windows-build.yml` اضافه شده است. با هر push روی `main` (یا اجرای دستی از تب Actions) نسخه پرتابل را روی `windows-latest` می‌سازد و zip را به‌عنوان Artifact در همان اجرا قرار می‌دهد:

**Actions → Build Windows portable → آخرین Run → Artifacts → API-Checker-portable-win-x64**

## ۶) چک‌لیست نهایی بعد از push

- [ ] در صفحه اصلی مخزن، `README.md` نمایش داده می‌شود.
- [ ] فایل‌های `index.html`، `logo.png` و `logo.ico` در ریشه هستند.
- [ ] پوشه `desktop/` شامل `Program.cs`، `build.ps1` و `vendor/` است.
- [ ] پوشه `mobile/android/` شامل Gradle wrapper، `MainActivity.java` و منابع است.
- [ ] `secrets.dat`، پوشه `data/`، `portable/` و `.build/` در مخزن نیستند.
- [ ] در تب **Releases** فایل `API Checker-portable-win-x64.zip` ضمیمه شده است.
- [ ] (اختیاری) GitHub Pages فعال است و `index.html` از آن باز می‌شود.
- [ ] (اختیاری) اجرای Actions موفق شده و Artifact قابل دانلود است.

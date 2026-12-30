# API Checker

ابزار سبک و محلی برای کار با APIهای سازگار با OpenAI: مدیریت چند پروفایل ارائه‌دهنده، گرفتن و تست دسته‌جمعی مدل‌ها، فیلتر و مرتب‌سازی نتیجه‌ها و چت آزمایشی با هر مدل.

**مخزن:** <https://github.com/roy2418/api-checker> · **نسخه‌ها:** <https://github.com/roy2418/api-checker/releases> · **مسائل:** <https://github.com/roy2418/api-checker/issues> · ساخته‌شده توسط [roy2418](https://github.com/roy2418)

## نسخه وب

فایل اصلی: [`index.html`](index.html) در کنار [`logo.png`](logo.png).

- کافی است `index.html` را با Chrome یا Edge باز کنی. سرور، نصب یا build لازم نیست.
- زبان پیش‌فرض **English** است و از منوی `Language` در نوار بالا می‌شود به فارسی رفت. با تغییر زبان، جهت صفحه و متن‌های UI همان لحظه عوض می‌شوند.
- تم پیش‌فرض **System** است و از منوی `Theme` می‌شود روی Dark یا Light قفل کرد. در حالت System، تغییر تم ویندوز به‌صورت زنده دنبال می‌شود.
- منوهای Language، Theme و انتخاب پروفایل همگی dropdown سفارشی با ظاهر یکسان (رنگ، border، سایه، فونت، فاصله و انیمیشن مشترک) هستند؛ با ماوس یا کیبورد (Arrowها، Home/End، Enter/Space و Escape) کار می‌کنند.
- زیر فیلد Base URL دکمه **Detect from site / تشخیص از آدرس سایت** هست: آدرس سایت یا لینک ورود را وارد می‌کنی، مسیرهای اضافه مثل `/login` یا `/dashboard` حذف می‌شوند و گزینه‌هایی مثل `https://api.<domain>/v1` (دقیقاً تا `/v1`) پیشنهاد می‌شود. هر پیشنهاد دکمه «استفاده» و «استفاده و تست» دارد و ورود دستی Base URL هم ممکن است.
- بخش **About / درباره** در فوتر، سازنده `roy2418` و لینک‌های مخزن، Releases و Issues را نشان می‌دهد.
- Provider Name، Base URL، API Key و Model ID به‌صورت پیش‌فرض خالی‌اند و فقط placeholder دارند.
- دکمه‌های `Fetch Models` و `Test All` به ترتیب از `/models` و `/chat/completions` استفاده می‌کنند. Base URL معمولاً باید با `/v1` تمام شود.
- پروفایل‌ها، لیست مدل‌ها و تنظیمات در `localStorage` همان مرورگر می‌مانند. گفتگوها و نتیجه‌های تست فقط تا بستن تب در حافظه می‌مانند.
- **حالت امن:** کلید API از `localStorage` حذف می‌شود و فقط تا بستن تب در حافظه می‌ماند.
- اگر مرورگر درخواست مستقیم را با CORS رد کرد، در تنظیمات `Proxy URL` یک پراکسی محلی وارد کن.
- لوگوی برنامه از `logo.png` شفاف خوانده می‌شود؛ همان فایل برای favicon هم استفاده می‌شود. پس `index.html` و `logo.png` را کنار هم نگه دار.
- با تغییر نام برنامه، کلید ذخیره‌سازی محلی هم به `api-checker:v1` تغییر کرده است؛ اگر از نسخه قبلی پروفایل ذخیره‌شده داشتی، باید دوباره واردش کنی.

## نسخه پرتابل ویندوز (x64)

خروجی آماده: [`portable/API Checker`](portable/API%20Checker) و فایل فشرده [`portable/API Checker-portable-win-x64.zip`](portable/API%20Checker-portable-win-x64.zip).

پوشه را از zip خارج کن و `API Checker.exe` را اجرا کن. نصب‌کننده ندارد و نیازی به دسترسی Administrator نیست.

### پیش‌نیازهای دقیق
- **سیستم‌عامل:** Windows 10 نسخه 1809 (Build 17763) یا جدیدتر، یا Windows 11 — هر دو **x64**.
- **WebView2 Runtime:** Microsoft Edge WebView2 Runtime (Evergreen، x64). روی Windows 11 از قبل نصب است و روی بیشتر سیستم‌های Windows 10 هم موجود است. اگر نصب نباشد، خود برنامه هنگام شروع پیام دقیق می‌دهد و با انتخاب Yes صفحه رسمی دانلود مایکروسافت را باز می‌کند:
  <https://developer.microsoft.com/microsoft-edge/webview2/>
- **.NET Framework:** نسخه 4.6.2 یا جدیدتر. روی Windows 10 (از 1607 به بعد) و Windows 11 به‌صورت پیش‌فرض موجود است؛ برنامه با reference assemblyهای 4.6.2 کامپایل شده تا به نسخه 4.8 وابسته نباشد.
- Runtimeهای Visual C++ جداگانه لازم نیستند؛ `WebView2Loader.dll` و DLLهای SDK کنار exe هستند.

### تفاوت‌ها و رفتار نسخه پرتابل
- درخواست‌های API از طریق پل بومی برنامه (`HttpClient` در .NET) انجام می‌شوند؛ بنابراین **CORS مرورگر دور زده می‌شود** و نیازی به Proxy URL نیست (پشتیبانی اختیاری Proxy سر جایش است).
- کلید API با **DPAPI ویندوز** برای کاربر فعلی رمزنگاری می‌شود و در `data/secrets.dat` قرار می‌گیرد؛ در `localStorage` نوشته نمی‌شود. با روشن‌کردن Safe mode این فایل پاک می‌شود و کلید فقط در حافظه می‌ماند.
- چون رمزنگاری DPAPI به کاربر ویندوز وابسته است، اگر پوشه را به ویندوز یا کاربر دیگری ببری باید کلیدها را دوباره وارد کنی.
- داده‌ها کنار exe در پوشه `data` ذخیره می‌شوند. اگر پوشه فقط‌خواندنی باشد (مثل Program Files)، داده‌ها به `%LOCALAPPDATA%\API Checker` منتقل می‌شوند.
- آیکون پنجره و exe از `logo.ico` می‌آید که از `logo.png` ساخته شده است. `app/` داخل پوشه پرتابل همان نسخه وب را نگه می‌دارد.
- اگر WebView2 Runtime نصب نباشد، پیام شروع کار نام نسخه موردنیاز، معماری x64، سیستم‌عامل‌های پشتیبانی‌شده و لینک دانلود رسمی را نشان می‌دهد.

### کاهش مصرف رم
- در میزبان WebView2، سرویس‌های پس‌زمینه غیرلازم مثل background networking، component update، sync و default apps غیرفعال شده‌اند.
- Autofill، ذخیره خودکار رمز و swipe navigation در WebView2 خاموش‌اند.
- `HttpRequestMessage` و `HttpResponseMessage` بلافاصله Dispose می‌شوند؛ درخواست‌های لغوشده از دیکشنری درخواست‌های در جریان حذف و CancellationTokenSource آن‌ها آزاد می‌شود.
- در JavaScript، با حذف پروفایل یا مدل، نتیجه‌های تست و تاریخچه چت همان مورد پاک می‌شود؛ درخواست‌های در جریان لغو می‌شوند و نتیجه‌ها یا گفتگوهای بیمصرف نگه داشته نمی‌شوند.
- هنگام بستن پنجره، WebView2، HttpClient و همه درخواست‌های معلق آزاد می‌شوند.

### ساخت مجدد نسخه پرتابل
پیش‌نیاز ساخت: ویندوز x64، `csc.exe` موجود در .NET Framework (روی Windows 10/11 هست) و PowerShell. Rust/Tauri یا Node یا اینترنت لازم نیست؛ همه SDK و reference assemblyهای لازم در `desktop/vendor/` هستند.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\desktop\build.ps1
```

این دستور:
1. `index.html` و `logo.png` را داخل `portable/API Checker/app/` کپی می‌کند.
2. `desktop/Program.cs` را با `csc.exe` و reference assemblyهای .NET Framework 4.6.2 به `API Checker.exe` کامپایل می‌کند.
3. DLLهای WebView2 از `desktop/vendor/`، آیکون و راهنما را کنار exe می‌گذارد.
4. فایل `portable/API Checker-portable-win-x64.zip` را می‌سازد.

گزینه‌ها: `-OutputDir <path>` برای مقصد دلخواه، `-SkipZip` برای نساختن zip، `-DebugPort` برای ساخت نسخه توسعه با پورت دیباگ ۹۳۳۴ (فقط برای تست).

### ساختار پروژه
```text
index.html                          نسخه وب تک‌فایلی (به‌همراه logo.png)
logo.png                            لوگوی اصلی شفاف (بدون کادر سفید در UI)
logo.ico                            آیکون ویندوزی ساخته‌شده از logo.png
README.md
GITHUB_UPLOAD.md                    راهنمای قدم‌به‌قدم آپلود به GitHub
.gitignore / .gitattributes
.github/workflows/windows-build.yml ساخت خودکار zip پرتابل در GitHub Actions
desktop/
  Program.cs                        میزبان WebView2 + پل HTTP + خزانه DPAPI
  app.manifest                      DPI، سازگاری Windows 10/11 و asInvoker
  build.ps1                         اسکریپت ساخت نسخه پرتابل
  portable-README.txt               راهنمای داخل zip
  vendor/                           WebView2 SDK 1.0.4443.33 + لایسنس‌ها
    net462/                         reference assemblyهای .NET Framework 4.6.2 (فقط برای build)
mobile/
  README.md                         راهنمای ساخت APK و محدودیت‌های اندروید
  android/                          پروژه WebView اندروید (minSdk 21 / API 21+)
portable/
  API Checker/                      خروجی اجرایی (exe، DLLها، app/، آیکون، راهنما)
  API Checker-portable-win-x64.zip
```

## نسخه موبایل اندروید (پروژه آماده ساخت)

یک پوسته WebView سبک در [`mobile/android`](mobile/android) اضافه شده است:

- `minSdk 21` (Android 5.0) و `targetSdk 35`؛ بسته `com.roy2418.apichecker`.
- رابط کاربری همان `index.html` و `logo.png` ریشه است و تسک Gradle به نام `syncWebAssets` قبل از build آن‌ها را داخل assets کپی می‌کند.
- APK در این محیط ساخته نشده (Java/Android SDK نصب نبود)؛ ساخت با Android Studio Ladybug+ یا دستور `.\gradlew.bat assembleDebug` از داخل `mobile/android` انجام می‌شود.
- **محدودیت‌ها:** در اندروید DPAPI ویندوز وجود ندارد؛ کلید API در `localStorage` وب‌ویو (متن ساده) می‌ماند مگر حالت امن روشن باشد. درخواست‌ها از WebView با مبدأ `file://` ارسال می‌شوند، پس **CORS همچنان اعمال می‌شود** و در صورت نیاز باید Proxy URL محلی بدهی. همچنین WebView سیستم باید به‌روز باشد؛ WebView خیلی قدیمی روی Android 5 ممکن است جاوااسکریپت مدرن برنامه را اجرا نکند.

جزئیات کامل و دستور ساخت APK در [`mobile/README.md`](mobile/README.md) آمده است.

## آماده‌سازی GitHub

- `.gitignore` شامل `secrets.dat`، پوشه‌های `data/`، `portable/`، `.build/`، خروجی‌های Gradle/Android، فایل‌های `.apk`/`.aab`/keystore و فایل‌های موقت است؛ پس هیچ کلید یا خروجی build به‌اشتباه commit نمی‌شود.
- `.github/workflows/windows-build.yml` در هر push روی `main` یا اجرای دستی، zip پرتابل را روی `windows-latest` می‌سازد و به‌عنوان Artifact در Actions قرار می‌دهد.
- راهنمای کامل commit، push، ساخت Release و فعال‌سازی GitHub Pages در [`GITHUB_UPLOAD.md`](GITHUB_UPLOAD.md) است.

**نکته مهم:** خروجی‌های `portable/` عمداً در Git نیستند؛ فایل zip را از بخش **Releases** مخزن آپلود کن تا کاربران بدون build به آن دسترسی داشته باشند.

### چرا WebView2 به‌جای Tauri؟
هر دو گزینه مناسب‌اند. Tauri 2 پوسته Rust و toolchain جداگانه دارد؛ این پروژه برای اینکه بدون نصب toolchain سنگین و به‌صورت آفلاین قابل build باشد، از یک میزبان WebView2 کوچک با C#/.NET Framework استفاده می‌کند. اگر بعداً Tauri خواستی، همان `app/` و پل پیام‌ها قابل انتقال‌اند: در Tauri معادل `postMessage` دستورهای `invoke` هستند و همان سه قابلیت (HTTP بومی، ذخیره امن کلید با Credential Manager/DPAPI، نگاشت فایل‌های محلی) باید در لایه Rust پیاده شود.

### امنیت
- حالت امن در هر دو نسخه از ذخیره‌شدن کلید جلوگیری می‌کند.
- در نسخه وب، کلید در `localStorage` و به‌صورت متن ساده است؛ برای دستگاه مشترک از حالت امن استفاده کن.
- در نسخه پرتابل، کلیدها با DPAPI کاربر فعلی رمز می‌شوند و در `localStorage` نوشته نمی‌شوند.
- گفتگوها هیچ‌وقت روی دیسک ذخیره نمی‌شوند. محتوای پیام‌ها و پاسخ مدل‌ها همیشه به‌صورت متن امن (escape‌شده) نمایش داده می‌شود.
- `Proxy URL` را فقط به پراکسی محلی یا کاملاً مورد اعتماد بده؛ کلید API از همان مسیر ارسال می‌شود.

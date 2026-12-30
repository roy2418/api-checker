# API Checker — Mobile (Android)

این پوشه یک پوسته سبک **WebView** برای نسخه اندروید API Checker است. رابط کاربری همان `index.html` / `logo.png` ریشه پروژه است و هنگام build به‌صورت خودکار داخل APK کپی می‌شود؛ بنابراین دو نسخه وب و موبایل از یک سورس UI استفاده می‌کنند.

## وضعیت این خروجی
- پروژه اندروید و پیکربندی Gradle آماده است، اما **APK در این محیط ساخته نشده** (Java/Android SDK روی این سیستم نصب نبود). ساخت APK با Android Studio یا Gradle روی سیستم دارای Android SDK انجام می‌شود.
- `minSdk 21` (Android 5.0) و `targetSdk 35`، `compileSdk 35`، پکیج `com.roy2418.apichecker`.
- AGP 8.7.3 + Gradle 8.9 + JDK 17 (موردنیاز Android Studio جدید؛ Android Studio را با JDK داخلی خودش باز کن).

## ساخت APK

### با Android Studio (پیشنهادی)
1. Android Studio (Ladybug 2024.2 یا جدیدتر) را با Android SDK Platform 35 نصب کن.
2. مسیر `mobile/android` را با **Open** باز کن و اجازه بده Gradle Sync کامل شود (اینترنت برای دانلود AGP/Gradle لازم است).
3. از منو: **Build → Build Bundle(s) / APK(s) → Build APK(s)**.
4. خروجی debug در این مسیر است:
   `mobile/android/app/build/outputs/apk/debug/app-debug.apk`
5. برای release: **Build → Generate Signed App Bundle / APK** و یک keystore شخصی بساز/انتخاب کن.

### با خط فرمان (Windows)
از داخل `mobile/android`:
```powershell
.\gradlew.bat assembleDebug
```
برای release (بعد از تنظیم signingConfig در `app/build.gradle`):
```powershell
.\gradlew.bat assembleRelease
```
Gradle Wrapper (8.9) در همین پوشه هست؛ اولین اجرا Gradle و وابستگی‌های AGP را دانلود می‌کند. اگر `JAVA_HOME` تنظیم نیست، از JDK 17 داخل Android Studio استفاده کن.

### کپی خودکار فایل‌های وب
تسک Gradle به نام `syncWebAssets` (قبل از `preBuild`) این فایل‌ها را از ریشه پروژه داخل `app/src/main/assets/www/` کپی می‌کند:
- `index.html`
- `logo.png`

این پوشه در `.gitignore` است؛ فایل‌های اصلی را فقط در ریشه ویرایش کن.

## محدودیت‌ها و تفاوت‌ها با نسخه ویندوز

| موضوع | نسخه پرتابل ویندوز | نسخه اندروید (این پوسته) |
|---|---|---|
| ذخیره امن کلید | DPAPI ویندوز (`data/secrets.dat`) | **ندارد**؛ کلید در `localStorage` وب‌ویو (متن ساده) ذخیره می‌شود مگر «حالت امن» روشن باشد |
| CORS | پل بومی `HttpClient` → بدون CORS | درخواست‌ها از WebView با مبدأ `file://` انجام می‌شوند → **CORS همچنان اعمال می‌شود**؛ یا سرور باید CORS بدهد یا از `Proxy URL` استفاده شود |
| اجرای آفلاین برنامه | بله | بله (فایل‌های UI داخل APK)؛ اتصال به API همچنان اینترنت/شبکه لازم دارد |
| Runtime | WebView2 Runtime (x64) | Android System WebView |
| نسخه ویندوز/اندروید | Windows 10 1809+ / Windows 11 x64 | Android 5.0 (API 21) یا جدیدتر |
| آیکون/برند | `logo.ico` / `logo.png` | آیکون‌های mipmap از `logo.png` + favicon داخل صفحه |

### نکات مهم اندروید ۵
- `minSdk 21` یعنی APK روی Android 5.0 نصب می‌شود، اما **WebView سیستم باید به‌روز باشد**. کد جاوااسکریپت برنامه از قابلیت‌های مدرن (مثل optional chaining) استفاده می‌کند؛ WebViewهای خیلی قدیمی ممکن است صفحه را درست اجرا نکنند. Android System WebView را از Play Store به‌روز کن یا از دستگاه/شبیه‌ساز جدیدتر استفاده کن.
- در نسخه اندروید، `usesCleartextTraffic="true"` فعال است تا APIهای محلی HTTP هم کار کنند؛ با این حال HTTPS توصیه می‌شود.
- کلید API در Android Keystore ذخیره نمی‌شود. اگر امنیت بالاتر می‌خواهی، باید یک پل بومی (مثل Capacitor با افزونه Secure Storage یا یک WebView bridge با Keystore) اضافه شود.
- `android:allowBackup="false"` تا داده‌های برنامه در بکاپ سیستم قرار نگیرند.
- لینک‌های خارجی (GitHub و...) در مرورگر سیستم باز می‌شوند.
- برای CORS در اندروید می‌توانی `Proxy URL` محلی روی همان دستگاه/شبکه وارد کنی؛ این پراکسی باید از داخل WebView قابل دسترسی باشد.
- APK امضاشده و keystore در این پروژه وجود ندارد؛ برای انتشار در Play Store یا نصب release باید خودت امضا کنی.

## ساختار
```text
mobile/
  README.md
  android/
    gradlew / gradlew.bat
    gradle/wrapper/gradle-wrapper.jar + .properties
    settings.gradle / build.gradle / gradle.properties
    app/
      build.gradle
      src/main/AndroidManifest.xml
      src/main/java/com/roy2418/apichecker/MainActivity.java
      src/main/res/values/strings.xml
      src/main/res/mipmap-*/ic_launcher.png
```

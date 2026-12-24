ساخت آنلاین ESKAN COMPANY برای ویندوز

۱) وارد https://github.com شوید.
۲) روی علامت + و سپس New repository کلیک کنید.
۳) نام مخزن را ESKAN-COMPANY-Windows بگذارید و Public یا Private انتخاب کنید.
۴) Create repository را بزنید.
۵) در صفحه مخزن، Add file > Upload files را انتخاب کنید.
۶) تمام فایل‌ها و پوشه‌های داخل همین بسته را انتخاب و بارگذاری کنید؛ پوشه .github نیز باید همراه فایل‌ها باشد.
۷) پایین صفحه Commit changes را بزنید.
۸) از منوی مخزن Actions را باز کنید.
۹) روند Build ESKAN COMPANY for Windows باید خودکار آغاز شود. اگر آغاز نشد، آن را باز کنید و Run workflow را بزنید.
۱۰) پس از سبز شدن موفقیت، وارد همان اجرای Workflow شوید. در بخش Artifacts روی ESKAN-COMPANY-Windows-x64 کلیک کنید تا فایل ZIP خروجی دانلود شود.
۱۱) ZIP خروجی را Extract کنید و ESKAN COMPANY.exe را اجرا نمایید.

نیازمندی مهم:
- این خروجی برای Windows 10/11 نسخه 64-bit ساخته می‌شود.
- Microsoft Edge WebView2 Runtime باید روی ویندوز نصب باشد. در صورت باز نشدن برنامه، از لینک رسمی زیر نصب کنید:
  https://developer.microsoft.com/microsoft-edge/webview2/
- فایل EXE با .NET self-contained ساخته می‌شود؛ نصب جداگانه .NET SDK در کامپیوتر مقصد لازم نیست.
- این پروژه فقط بسته‌بندی دسکتاپ رابط فعلی است. فرم درخواست فعلاً در مرورگر/دستگاه محلی ذخیره می‌شود؛ دیتابیس، پنل مدیریت واقعی و سرور هنوز به آن وصل نشده‌اند.

ESKAN COMPANY — نسخه مستقل Windows بدون WebView2

این نسخه با Windows Forms ساخته می‌شود و هیچ وابستگی به Microsoft Edge WebView2 ندارد.

ساخت در GitHub:
1) محتویات این پوشه را جایگزین فایل‌های پوشه ESKAN_Windows_App در مخزن کنید.
2) Workflow فعلی باید دستور dotnet publish را روی ESKAN_Windows_App/ESKAN.Company.Windows.csproj اجرا کند.
3) در تب Actions اجرای Build ESKAN Windows App را باز کنید.
4) پس از موفقیت، Artifact با نام ESKAN-COMPANY-Windows-x64 را دانلود و Extract کنید.
5) فایل ESKAN COMPANY.exe را اجرا نمایید.

خروجی self-contained است و به نصب .NET Runtime جداگانه نیاز ندارد. برنامه برای Windows x64 ساخته می‌شود.
توجه: فرم درخواست در این نسخه، اطلاعات را فقط در Documents\ESKAN Requests ذخیره می‌کند. این نسخهٔ اولیهٔ دسکتاپ است و هنوز به سرور یا دیتابیس آنلاین وصل نیست.

# ESKAN COMPANY — Starter Project

**Build Better · Live Better**

This is a clean, static, responsive web app starter for ESKAN COMPANY.

## Included
- Responsive website for desktop and mobile
- Dari (default), Pashto and English interface
- Services, illustrative portfolio, preliminary estimator, local request form
- Demo chatbot interface (not connected to an AI service)
- PWA manifest and service worker for installable/offline-capable web app
- GitHub Pages deployment workflow

## Important before publishing
1. Replace illustrative project cards with real, approved company projects and images.
2. Add the company's confirmed phone, WhatsApp, email and address.
3. Connect the contact form to a secure backend or official contact channel. Currently it stores requests in browser localStorage only.
4. The estimator uses sample rates and is not an official quotation.
5. The chatbot is a demo response interface, not a live AI chatbot.

## Publish on GitHub Pages
1. Upload all files and folders in this package to the root of a GitHub repository on branch `main`.
2. Open **Settings → Pages** and set the source to **GitHub Actions** if it is not already selected.
3. Open **Actions** and wait for `Deploy ESKAN COMPANY to GitHub Pages` to finish.
4. The published URL will be shown in the workflow deployment summary.

## Install as an app
- Android: open the published HTTPS website in Chrome, then use the browser menu → Install app / Add to Home screen (availability varies by browser).
- iPhone/iPad: open the HTTPS website in Safari → Share → Add to Home Screen.
- Windows: open the HTTPS website in Edge or Chrome and use the Install app icon/menu.

## Native Android / iOS / Windows packages
This starter is a PWA first. Native APK/IPA/Windows installer packages are a separate packaging step:
- Android APK requires a wrapper/build environment such as Capacitor and Android Studio.
- iOS IPA requires macOS with Xcode and Apple signing.
- A Windows installer requires a Windows packaging project (for example, WebView2 plus an installer such as Inno Setup).
Do not assume the PWA ZIP itself is an APK, IPA, or Setup.exe.

## Local preview
Open `index.html` in a browser for a basic preview. PWA installation and service worker caching require HTTPS or localhost.

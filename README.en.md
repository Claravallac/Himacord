<div align="center">
  <img src="src/Brisa/Assets/Brisa.png" width="112" alt="Himacord icon: a white kitten on a purple background">

  <h1>Himacord</h1>

  <p><strong>A tunnel just for Discord. The rest of your PC stays on your normal connection.</strong></p>

  <p>
    <img src="https://img.shields.io/badge/platform-Windows%20x64-6C4BD8?style=flat-square" alt="platform: Windows x64">
    <img src="https://img.shields.io/badge/built%20with-.NET%2010-6C4BD8?style=flat-square" alt="built with .NET 10">
    <a href="LICENSE"><img src="https://img.shields.io/badge/license-GPL--3.0-6C4BD8?style=flat-square" alt="license GPL-3.0"></a>
  </p>

  [About](#about) · [Features](#features) · [Install](#install) · [Usage](#usage) · [Requirements](#requirements) · [Credits](#credits) · [Português (Brasil)](README.md)
</div>

## About

Himacord is a fork of [Brisa VPN](https://github.com/insxnsive/brisa) with its own look. It uses WireGuard, through WireSock, to put only Discord in the tunnel.

> The app is called Himacord on screen. Internal files, such as `Brisa.exe` and the data folder, keep the original name.

What differs from the original (December 2026):

- New icon: a white kitten peeking over a purple background.
- Custom title bar, with minimize and close buttons in the app's style.
- Purple theme and the Himacord name.

## Features

- Only Discord takes the tunnel. Browser and games keep the normal route.
- Sign in with your Proton account or import a WireGuard `.conf` file.
- Closing the window keeps the app and the connection in the tray.
- Interface in English and Brazilian Portuguese.

## Install

Himacord does not publish its own Releases yet. To build the installer:

1. Open the [Actions](https://github.com/Claravallac/Himacord/actions) tab and run the **Windows build and release** workflow.
2. When it finishes, download the **Brisa-win-x64** artifact and extract the ZIP.
3. Run `Brisa-win-Setup.exe`.

To build on your own PC, see [how to build](docs/development.md) and use this repository's address in `git clone`.

The installer is not code-signed, so SmartScreen may warn about an unknown publisher. The `SHA256SUMS` file in the build lets you check the SHA-256 of each download.

> **Warning:** automatic updates still point to the original Brisa. A newer version there may replace your installed Himacord.

## Usage

1. Open the app from the Start menu.
2. Sign in to Proton, or import your profile under Settings → Advanced.
3. Pick a route if you want one, then press **Connect**.

Connecting and disconnecting close and reopen Discord. Leave any call first.

## Requirements

- Windows x64, ideally Windows 11.
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). Setup downloads it if missing; for the portable build, install it first.
- Administrator rights to connect or disconnect.
- [WireSock Secure Connect SDK](https://wiresock.net/wiresock-sdk), downloaded on the first connection if missing.
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) for Proton's verification.
- A Proton account or your own `.conf`.
- No other WireSock or GoLiveBypass tunnel running.

## Credits

Himacord exists thanks to the people who built the original projects:

- [**Brisa VPN**](https://github.com/insxnsive/brisa) by **insxnsive**: the native Windows app Himacord is based on.
- [**GoLiveBypass**](https://github.com/bezumiya/GoLiveBypass) by **bezumiya** and contributors: the project Brisa grew from.
- [**protonvpn-wg-confgen**](https://github.com/hatemosphere/protonvpn-wg-confgen) by **hatemosphere**: the base of the Proton profile generator.

Licenses of everything inside are listed in the [third-party notices](THIRD-PARTY-NOTICES.md).

## License

[GPL-3.0-or-later](LICENSE), no warranty. The original copyright notices are preserved.

Himacord is not affiliated with Discord, Proton or WireSock. Don't use it to evade moderation or to get around legal or platform restrictions.

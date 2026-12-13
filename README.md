# Word VSTO add-in (offline install)

Sample Microsoft Word add-in built with VSTO (.NET Framework 4.8). It adds a "My Add-in" tab with a "Hello" button.

## Build

GitHub Actions builds the add-in on every tag that starts with `v` (for example `v1.0.0`).
Each build produces `WordAddin-Setup.zip`, attached to the GitHub Release.

## Install (offline, Windows + Word desktop)

1. Download `WordAddin-Setup.zip` from the Releases page and extract it.
2. Run `setup.exe`.
3. Open Word. The "My Add-in" tab should appear on the ribbon.

No internet connection is needed after download.

## Requirements

- Windows with Microsoft Word (desktop).
- .NET Framework 4.8.
- VSTO runtime (installed with Office or Visual Studio).

# Install Account Deck

Ready-to-run builds for Windows and macOS. Nothing else needs to be installed (.NET is included).

| File | Platform | How to install |
| --- | --- | --- |
| **AccountDeck-Setup.exe** | Windows (x64) | Double-click → Install. No administrator rights needed. |
| **AccountDeck-mac.zip** | macOS (Apple silicon / Intel matching this build) | Unzip → drag **Account Deck** into Applications. First open: right-click → **Open**. |

## Windows

1. Download `AccountDeck-Setup.exe`.
2. If SmartScreen says “Windows protected your PC”, choose **More info → Run anyway**.
3. The app installs under `%LOCALAPPDATA%\Programs\AccountDeck` and opens itself.

## macOS

1. Download `AccountDeck-mac.zip` and unzip it.
2. Drag **Account Deck.app** into `/Applications` (or `~/Applications`).
3. The first time, right-click the app → **Open** (or System Settings → Privacy & Security → **Open Anyway**).
4. Account Deck lives in the menu bar; closing the window keeps it running there.

These files are the same artefacts produced by `release.ps1` (Windows) and `build-mac.sh` (macOS).

# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [v1.1] - 2026-12-22

### Added
- **Start with Windows Option:** Added a toggleable `Start with Windows` setting persisted in `schedule.json`, synced with the tray menu, and applied to the current user's Windows startup registry (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`).
- **Start Minimized Option:** Added a toggleable `Start minimized` setting persisted in `schedule.json` and synced with the tray menu so the app starts minimized to the system tray when enabled.
- **Close to System Tray Option:** Added a toggleable `Close to system tray` setting (defaulting to `false`) persisted in `schedule.json` and synced with the tray menu so closing the window hides to the tray only when enabled.
- **Always Minimize to System Tray:** Updated window resize behavior so minimizing the window always sends DriveMirror to the system tray without a setting to disable it.
- **Plain-English Sync Confirmation Prompts:** Added Yes/No confirmation prompts explaining in plain terms that the destination will become an exact copy of the source and extra items on the destination will be permanently deleted before manual syncs or saving an enabled schedule.
- **Same-Drive Sync Protection:** Prevents mirroring a drive onto itself with `/MIR`.
- **Duplicate Sync Prevention:** Blocks overlapping manual and scheduled sync jobs while a sync is already running.
- **Resizable Log View:** Anchors the sync log so it resizes cleanly with the window and sets it to read-only.
- **Synced Tray & Schedule Toggle:** Keeps the tray menu's Enable Scheduling option in sync with the schedule tab and saved settings.

### Fixed
- **Robocopy Path & Argument Handling:** Properly quotes drive paths and system folder exclusions so syncing drives with trailing slashes or spaces works reliably.
- **Schedule Settings Persistence:** Unified schedule loading and saving so settings are read from and written to the same `DriveMirrorData\schedule.json` file.
- **Portable Folder Resolution:** Uses the application's base folder consistently for logs and schedule data.
- **Schedule Timing & Duplicate Run Checks:** Improved daily, weekly, biweekly, and monthly run tracking and added thread safety around scheduled syncs and file writes.
- **Build & Resource Cleanup:** Resolved `Timer` type ambiguity in `Scheduler.cs` and cleaned up icon and timer resources on exit.

## [v1.0] - 2025-05-31

First official stable release of DriveMirror, a lightweight Windows utility for safe and automated drive mirroring.

### Added
- **Manual Drive Sync:** Core manual mirroring workflow.
- **System Tray Integration:** Quick app access, manual sync trigger, and scheduling toggle from the system tray.
- **Scheduling System:** Select days of the week, time, frequency, and drive-specific schedules, with tray enable/disable support.
- **Built-in Logging:** Logs output to both the UI and a local log file.
- **Persistent Settings:** Saved schedule configuration in `scheduleSettings.json`.
- **Safe Defaults:** No drives pre-selected in the manual sync tab by default to help prevent accidental mirroring.
- **Licensing:** Licensed under CC BY-NC-ND 4.0 (personal, non-commercial use only).

## [v0.2-PR] - 2025-05-22 (Pre-release)

A simple GUI drive mirroring tool to mirror one drive to another.

### Added
- Drive refresh support.
- Removable drive support.

## [v0.1-PR] - 2025-05-22 (Pre-release)

- Initial pre-release with a simple GUI to mirror one drive to another.

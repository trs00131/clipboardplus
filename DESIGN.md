# ClipboardPlus — Software Design Document

**Project Name:** ClipboardPlus  
**Version:** 0.1.0  
**Platform:** Windows 10 / 11  
**Language:** C#  
**Framework:** .NET 10 LTS / WPF  
**Architecture:** MVVM  
**Database:** SQLite  
**License:** MIT  
**Development Style:** AI-assisted development  
**Status:** Planning

---

# 1. Project Overview

## 1.1 Purpose

ClipboardPlus is a free, open-source, ultra-lightweight clipboard history manager for Windows.

It automatically records copied text, stores it locally, and allows users to search, reuse, favorite, and delete clipboard entries.

The application must be extremely lightweight while remaining reliable, secure, and easy to use.

## 1.2 Core Principles

1. Extremely lightweight resource consumption.
2. Free and open-source.
3. No paid dependencies or subscriptions.
4. Local-first: clipboard data never leaves the user's computer.
5. Privacy and security are priorities.
6. Simple and intuitive user interface.
7. Fast startup and responsive operation.
8. Maintainable architecture.
9. No unnecessary features in the initial release.

## 1.3 Target Users

Windows users who frequently copy and paste text and want to reuse previously copied content without running a resource-heavy application.

---

# 2. Ultra-Lightweight Design

**Ultra-lightweight performance is one of the highest priorities of ClipboardPlus.**

The application should consume as few system resources as reasonably possible, especially while running in the background.

## 2.1 CPU Usage

- Keep idle CPU usage as close to 0% as reasonably possible.
- Avoid continuous polling.
- Use event-driven clipboard monitoring.
- Avoid unnecessary background tasks.
- Avoid repeatedly checking the database without a reason.
- Perform expensive operations only when necessary.
- Avoid unnecessary periodic timers.

## 2.2 Memory Usage

- Minimize RAM consumption.
- Avoid unnecessary object allocations.
- Avoid keeping duplicate clipboard content in memory.
- Load history entries efficiently.
- Avoid loading the entire database into memory.
- Release temporary resources when they are no longer needed.
- Avoid memory leaks during long-running sessions.

## 2.3 Startup Performance

- Start as quickly as possible.
- Avoid unnecessary initialization.
- Load nonessential components only when needed.
- Avoid unnecessary startup dependencies.

## 2.4 Disk Usage

- Minimize unnecessary disk I/O.
- Avoid excessive database writes.
- Use efficient SQLite operations.
- Avoid unnecessary temporary files.
- Keep the database reasonably compact.

## 2.5 Dependencies

- Avoid heavy third-party libraries.
- Prefer built-in .NET and Windows functionality.
- Do not introduce dependencies without a clear reason.
- Prefer small and maintained open-source libraries.

## 2.6 UI Performance

- Keep the interface responsive.
- Avoid unnecessary animations and visual effects.
- Avoid expensive UI rendering.
- Use virtualization for large history lists when appropriate.
- Do not block the UI thread with database or encryption operations.

## 2.7 Performance Measurement

Performance must be measured during development.

Track:

- Idle CPU usage.
- RAM consumption.
- Startup time.
- Database operation time.
- UI responsiveness.

Performance should be evaluated on a normal Windows PC, not only on high-end hardware.

Do not sacrifice reliability or security merely to achieve smaller resource usage.

---

# 3. MVP Features

The first version should focus on completing the following features reliably.

## 3.1 Clipboard History

- Automatically detect copied text.
- Save clipboard entries locally.
- Display recent entries in chronological order.
- Show a preview of each entry.
- Display the copy date and time.
- Support Japanese, English, emoji, and Unicode.
- Prevent unnecessary duplicate entries.
- Limit the maximum number of saved entries.

## 3.2 Search

- Search clipboard history by text.
- Update results while typing.
- Support Japanese and English.
- Search locally without uploading data.
- Avoid unnecessary database queries.

## 3.3 Re-copy

- Click an entry to copy it again.
- Provide a dedicated copy button.
- Avoid recording the application's own copy operation as a new entry.

## 3.4 Favorites

- Allow users to favorite entries.
- Display favorites separately.
- Favorite entries should not be automatically removed by retention cleanup.

## 3.5 Deletion

- Delete individual entries.
- Delete all history.
- Ask for confirmation before deleting all history.

## 3.6 Recording Control

- Allow users to pause and resume clipboard recording.
- Clearly display whether recording is active.
- When paused, do not save new clipboard entries.
- Recording must be disabled by default until the user explicitly enables it.

---

# 4. Technology Stack

| Component | Technology |
|---|---|
| Programming language | C# |
| Framework | .NET 10 LTS |
| UI | WPF |
| Architecture | MVVM |
| Database | SQLite |
| Encryption | AES-GCM |
| Key protection | Windows DPAPI |
| Clipboard monitoring | Windows Clipboard API |
| Testing | xUnit |
| License | MIT |

Use free, open-source dependencies wherever practical.

Avoid unnecessary third-party libraries.

Do not add large frameworks or packages without demonstrating a clear benefit.

---

# 5. Architecture

Separate the application into four projects.

```text
ClipboardPlus/
├── src/
│   ├── ClipboardPlus.App/
│   ├── ClipboardPlus.Core/
│   ├── ClipboardPlus.Platform/
│   └── ClipboardPlus.Storage/
│
├── tests/
│   ├── ClipboardPlus.Core.Tests/
│   └── ClipboardPlus.Storage.Tests/
│
├── docs/
│   ├── ARCHITECTURE.md
│   ├── SECURITY.md
│   └── CONTRIBUTING.md
│
├── .github/
│   └── workflows/
│
├── AGENTS.md
├── DESIGN.md
├── README.md
├── LICENSE
├── CHANGELOG.md
└── .gitignore
```

## 5.1 ClipboardPlus.App

Responsibilities:

- WPF user interface.
- Application startup and shutdown.
- MVVM ViewModels.
- User settings interface.
- Tray icon integration.

## 5.2 ClipboardPlus.Core

Responsibilities:

- Business logic.
- Clipboard entry models.
- Search logic.
- History management.
- Interfaces for storage and platform services.

This project must not depend on WPF or SQLite implementations.

## 5.3 ClipboardPlus.Platform

Responsibilities:

- Windows Clipboard API.
- Clipboard change notifications.
- Windows-specific functionality.
- Clipboard access and validation.

## 5.4 ClipboardPlus.Storage

Responsibilities:

- SQLite database operations.
- Data persistence.
- Encryption and decryption.
- Data retention and cleanup.

Keep dependencies between projects minimal and clearly defined.

---

# 6. Data Storage

Store application data locally in the user's application data directory.

Example:

```text
%LOCALAPPDATA%/ClipboardPlus/
├── clipboardplus.db
└── encryption.key
```

## 6.1 Database Schema

### ClipboardHistory

| Column | Type | Description |
|---|---|---|
| Id | INTEGER | Primary key |
| Content | BLOB | Encrypted clipboard content |
| Nonce | BLOB | AES-GCM nonce |
| AuthenticationTag | BLOB | AES-GCM authentication tag |
| CreatedAt | TEXT | Creation timestamp |
| IsFavorite | INTEGER | Favorite status |

### Settings

| Column | Type | Description |
|---|---|---|
| Key | TEXT | Setting name |
| Value | TEXT | Setting value |

Do not store clipboard content in plaintext.

## 6.2 Encryption

- Encrypt clipboard content using AES-GCM.
- Protect the encryption key using Windows DPAPI.
- Use the CurrentUser protection scope.
- Never silently fall back to plaintext storage.
- If encryption fails, skip saving the entry and notify the user appropriately.
- Never write clipboard contents or encryption keys to logs.

The application must clearly explain that encryption at rest does not protect data from malware running with the same user's permissions or from data currently present in application memory.

## 6.3 Database Efficiency

- Use prepared statements.
- Use transactions where appropriate.
- Avoid unnecessary database connections.
- Avoid unnecessary writes.
- Use appropriate indexes.
- Keep database operations asynchronous where appropriate.
- Do not perform continuous database polling.

---

# 7. Clipboard Monitoring

Use Windows clipboard change notifications.

Recommended Windows API:

- AddClipboardFormatListener
- RemoveClipboardFormatListener
- WM_CLIPBOARDUPDATE

Processing flow:

1. Receive clipboard change notification.
2. Check whether recording is enabled.
3. Attempt to read clipboard text.
4. Validate the content.
5. Check for duplicates.
6. Encrypt the content.
7. Save it to SQLite.
8. Update the UI.

Additional requirements:

- Handle temporary clipboard access failures.
- Use short retries when the clipboard is temporarily locked.
- Prevent recursive recording of the application's own copy operation.
- Process clipboard updates safely and sequentially.
- Unregister listeners when the application shuts down.
- Skip unsupported clipboard formats.
- Set a maximum text length of 100,000 characters.
- Avoid continuous polling.

The clipboard listener should be implemented using a suitable hidden or message-only window.

---

# 8. User Interface

The UI should be modern, clean, and lightweight.

## 8.1 Main Window

The main window should contain:

- Application title.
- Search bar.
- Recording status.
- History list.
- Favorites section.
- Settings access.

## 8.2 History Entry

Each history item should display:

- Text preview.
- Copy date and time.
- Favorite button.
- Copy button.
- Delete button.

Long text should be shortened in the preview.

## 8.3 Settings

Initial settings:

| Setting | Default |
|---|---|
| Recording | Off until user enables it |
| Maximum history entries | 500 |
| Retention period | 7 days |
| Start with Windows | Off |
| Theme | System |

Users should be able to change these settings.

---

# 9. Performance Requirements

The following are development targets, not guaranteed results.

- Startup time: aim for under 3 seconds on typical supported hardware.
- Idle CPU usage: as close to 0% as reasonably possible.
- RAM usage: minimize memory consumption.
- History capacity: handle at least 500 entries smoothly.
- Background activity: avoid unnecessary processing.
- UI: remain responsive during database operations.
- Disk I/O: minimize unnecessary writes.
- Long-running operation: avoid memory leaks and resource accumulation.

Measure actual performance instead of making unsupported performance claims.

---

# 10. Security and Privacy

Security is a core feature, not an optional improvement.

Requirements:

1. No external transmission of clipboard contents.
2. No analytics or telemetry by default.
3. No plaintext clipboard storage.
4. Recording must be user-controlled.
5. Recording status must be visible.
6. Users must be able to delete their history.
7. Logs must never contain clipboard contents.
8. Encryption failures must not cause plaintext fallback.
9. Database corruption must be handled safely.
10. Dependencies should be kept minimal and maintained.

Important limitation:

Deleting database records does not guarantee that every physical copy has been erased from SSDs, backups, or operating-system storage.

Do not claim guaranteed secure erasure.

---

# 11. Error Handling

The application must handle:

- SQLite connection failures.
- Database corruption.
- Encryption failures.
- Decryption failures.
- Clipboard access failures.
- Invalid settings.
- Unsupported clipboard formats.
- Unexpected application shutdown.

Errors should be logged without exposing sensitive clipboard data.

The application should continue operating where safe to do so.

---

# 12. Testing

Create automated tests for:

- Clipboard entry creation.
- Duplicate prevention.
- Search.
- Favorites.
- Individual deletion.
- Delete all.
- Retention cleanup.
- Encryption and decryption.
- Invalid encrypted data.
- Japanese text.
- Emoji and Unicode.
- Long text.
- Database persistence after restart.
- Recording pause and resume.

Also perform manual testing on supported Windows versions.

Test clean installation, normal usage, shutdown, restart, and uninstallation.

Performance testing must include:

- Idle CPU usage.
- RAM consumption.
- Startup time.
- Database operation speed.
- Long-running memory stability.

---

# 13. Development Roadmap

## Phase 1 — Foundation

- Create solution and projects.
- Set up dependencies.
- Implement basic models.
- Implement SQLite storage.
- Build successfully.
- Establish a lightweight application foundation.

## Phase 2 — Clipboard History

- Implement clipboard monitoring.
- Save copied text.
- Display history.
- Implement duplicate prevention.

## Phase 3 — Core UI

- Implement search.
- Implement re-copy.
- Implement favorites.
- Implement deletion.

## Phase 4 — Security

- Implement AES-GCM encryption.
- Implement DPAPI key protection.
- Implement recording controls.
- Implement retention cleanup.

## Phase 5 — Settings and Stability

- Implement settings.
- Add tray integration.
- Improve error handling.
- Optimize performance.

## Phase 6 — Release

- Complete automated tests.
- Write documentation.
- Add GitHub Actions.
- Prepare release builds.
- Publish v0.1.0.

Do not skip unfinished phases simply to publish faster.

---

# 14. Future Features

These features are explicitly outside the MVP.

Potential future additions:

- Image clipboard history.
- File clipboard history.
- Custom categories.
- Pinned entries.
- Custom keyboard shortcuts.
- Import and export.
- Theme customization.
- Better filtering.
- Optional sensitive-content exclusion.

Only add these after the MVP is stable.

---

# 15. Definition of Done

The MVP is complete when:

- Clipboard text is captured reliably.
- History is stored locally.
- Stored content is encrypted.
- Search works.
- Re-copy works.
- Favorites work.
- Deletion works.
- Recording can be paused and resumed.
- Settings persist after restart.
- Automated tests pass.
- The application builds successfully.
- README and security documentation are complete.
- Performance has been measured and reviewed.

Do not describe a feature as complete unless it has actually been implemented and tested.

---

# 16. Project Philosophy

ClipboardPlus should not try to become a huge application immediately.

The first goal is a small, reliable, extremely lightweight clipboard manager.

Prioritize:

1. Reliability.
2. Security.
3. Resource efficiency.
4. Usability.
5. Performance.
6. Additional features.

A finished and stable lightweight application is better than a large unfinished application.

**ClipboardPlus should do its job with minimal impact on the user's PC.**

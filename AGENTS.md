# AGENTS.md

## Project Overview

ClipboardPlus is a free, open-source, ultra-lightweight clipboard history manager for Windows.

Always read DESIGN.md before implementing or modifying features.

## Development Principles

- Follow DESIGN.md as the primary specification.
- Prioritize ultra-lightweight performance.
- Minimize CPU and RAM usage.
- Keep idle CPU usage as close to 0% as reasonably possible.
- Avoid unnecessary background processes and polling.
- Minimize disk I/O and memory allocations.
- Avoid unnecessary dependencies.
- Prioritize security, reliability, and maintainability.
- Do not introduce paid dependencies or services.

## Coding Rules

- Use C# and the technology stack specified in DESIGN.md.
- Keep the architecture modular.
- Follow the existing project structure.
- Write readable and maintainable code.
- Avoid unnecessary abstractions.
- Do not add features that are not specified.
- Do not duplicate existing functionality.

## Security Rules

- Never store clipboard contents in plaintext.
- Never send clipboard contents over the network.
- Never log clipboard contents or encryption keys.
- Never silently fall back to plaintext storage if encryption fails.
- Handle sensitive data carefully.
- Explain security-related changes.

## Testing Rules

- Build the project after implementation.
- Run relevant automated tests.
- Fix errors introduced by your changes.
- Do not claim that untested features work.
- Report any tests that could not be executed.

## Git Rules

- Do not overwrite or delete existing user work without permission.
- Keep changes focused and small.
- Do not commit or push changes unless explicitly requested.
- Explain important file changes.

## Communication

- Explain what was changed.
- Report build and test results.
- Clearly identify unfinished work.
- Ask before making major architectural changes.
- Never invent missing specifications.

## Important

Do not start implementing the application yet.

# agent-actions

[English](README.md) | [日本語](README.ja.md)

Windows-native App Action provider for AI coding agents (Claude Code / Codex).

Pass files, folders, text, and images as typed entities to Claude Code / Codex directly from the Explorer right-click menu (and other OS action surfaces). No WSL2 required.

> **Status**: pre-v0.0.1 (spike not yet done). Nothing runnable exists yet.

## Why App Actions?

| Approach | Direction | What you can pass | Result returned |
|---|---|---|---|
| Registry context menu (existing OSS) | OS → agent | Path string only | No |
| MCP (Desktop Commander, etc.) | agent → OS | — | In chat |
| **App Actions (this project)** | **OS → agent** | **Typed entities (File/Folder/Text/Photo/Document)** | **Yes (COM)** |

## Prerequisites

- Windows 11 25H2 (OS build 26200) or 24H2 — builds with App Actions support
- Visual Studio 2022 (.NET desktop + Windows Application Development + MSIX Packaging Tools)
- Developer Mode enabled
- Native Windows CLI of Claude Code / Codex, logged in

See [docs/setup.md](docs/setup.md) (Japanese) for verification commands and step-by-step install instructions, including the official one-shot `winget configure` setup.

## Documentation

- Contributing / handing off to Claude Code → start with [CLAUDE.md](CLAUDE.md)
- Plans: [docs/implementation-plan.md](docs/implementation-plan.md) / [docs/release-plan.md](docs/release-plan.md)

Most documents are currently in Japanese; English versions will follow as the project matures.

## License

[MIT](LICENSE)

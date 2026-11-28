# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.2.0

Fixes from the November 2026 code review:

- `EngineLog.MinimumLevel` resets on play start; `EngineEvents.Publish` no longer allocates per call. README names `3d-unity-net`.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## [Unreleased]

### Added

- Initial Unity package structure (`Runtime`, `Editor`, `Tests` assemblies).
- `EngineLog` (categories, minimum level), `EngineStorage` / `IEngineStorage` (PlayerPrefs default), `EngineEvents` (typed pub/sub), `EngineServices` (replaceable services).

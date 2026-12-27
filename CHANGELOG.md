# Changelog

All notable changes to this package are documented in this file. Since 0.2.0 the entries are written by
[Changesets](https://github.com/changesets/changesets) when the release pull request is merged; do not edit
the new sections by hand. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) and
the package adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## 0.3.0

### Minor Changes

- [#2](https://github.com/IT-Kamianets/3d-unity-core/pull/2) [`768bdd1`](https://github.com/IT-Kamianets/3d-unity-core/commit/768bdd1754ece1a2605bc902354baf198532f75f) Thanks [@DmytroHoncharUA](https://github.com/DmytroHoncharUA)! - Needs Unity 6000.7 or newer (was 6000.6). The API did not change.

## 0.2.0

Fixes from the November 2026 code review:

- `EngineLog.MinimumLevel` resets on play start; `EngineEvents.Publish` no longer allocates per call. README names `3d-unity-net`.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.1.0

### Added

- Initial Unity package structure (`Runtime`, `Editor`, `Tests` assemblies).
- `EngineLog` (categories, minimum level), `EngineStorage` / `IEngineStorage` (PlayerPrefs default), `EngineEvents` (typed pub/sub), `EngineServices` (replaceable services).

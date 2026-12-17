# IT-Kamianets 3D Engine: Unity Core

`3d-unity-core` is the foundation package for Unity applications built on the **IT-Kamianets 3D Engine**.

It contains shared runtime infrastructure that other Unity engine packages depend on. It should remain product-independent and contain no VRoom-, racing-, or game-specific functionality.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-core.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-core": "https://github.com/IT-Kamianets/3d-unity-core.git#v0.2.0"
  }
}
```

The versions are the tags `v0.2.0`, `v0.3.0` and so on, listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-core/releases) with their changelog. Unity needs 6000.6 or newer.

### Logic

This package acts as the common base for:

`3d-unity-scene` → `3d-unity-assets` → `3d-unity-interaction` → `3d-unity-xr` → `3d-unity-spatial`

Its responsibility is to provide common configuration, services, lifecycle handling, events, utilities, logging, dependency access, and shared runtime abstractions.

### Status

Version 0.1. Only what the other packages actually needed so far; no framework to learn.

* `EngineLog`: logging with a category and a minimum level (`[Network] Player 1 joined.`). Debug level in the Editor and development builds, Info in release builds.
* `EngineStorage` / `IEngineStorage`: the player's own settings on this device (key bindings, volumes, sensitivity), keys namespaced by package (`input.bindings`). PlayerPrefs by default; JSON and bool helpers. Shared progress between devices belongs to `3d-unity-firebase`.
* `EngineEvents`: typed publish/subscribe between parts that should not know each other (the game publishes `RoundEnded`, the HUD and audio subscribe). A failing subscriber is logged and does not stop the others. Local to the process; it does not cross the network.
* `EngineServices`: one instance per type, for replacing a default (a cloud `IEngineStorage`, a test double).

Events and services are cleared when Play mode starts, so nothing leaks between sessions with fast Enter Play Mode.

Used by `3d-unity-input` (saved key bindings) and `3d-unity-net` (logging).

```csharp
EngineLog.Info("Arena", "Round 3 started");

var storage = EngineStorage.Current;
storage.SetFloat("camera.sensitivity", 1.4f);

public struct RoundEnded { public int WinnerTeam; }
EngineEvents.Subscribe<RoundEnded>(OnRoundEnded);
EngineEvents.Publish(new RoundEnded { WinnerTeam = 1 });

EngineServices.Set<IEngineStorage>(new MyCloudStorage());
```

### Roadmap

* Initial Unity package structure
* Global engine configuration
* Runtime service architecture
* Event system
* Logging and debugging
* Common interfaces and abstractions
* Shared utilities
* Package initialization lifecycle
* Error handling
* Integration with `3d-scene-schema`
* Tests and example project
* Stable v1 API

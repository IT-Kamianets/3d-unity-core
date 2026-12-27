# AI.md: 3d-unity-core (for coding agents)

`com.itkamianets.3d-unity-core` is the foundation Unity package of the IT-Kamianets 3D Engine. Other engine
packages (`3d-unity-input`, `3d-unity-net`, ...) and games depend on it. It is product-independent: no game,
VRoom or racing code. Namespace `ITKamianets.Engine.Core`, assembly `ITKamianets.Engine.Core` (Runtime),
`ITKamianets.Engine.Core.Editor` (Editor, empty so far). Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/EngineLog.cs` | `enum LogLevel { Debug, Info, Warning, Error, None }`; static `EngineLog`: `MinimumLevel` (get/set), `Debug/Info/Warning/Error(category, message, context = null)`, `IsEnabled(level)`. Lines are `[category] message` through `UnityEngine.Debug`. |
| `Runtime/EngineEvents.cs` | static `EngineEvents`: `Subscribe<T>(Action<T>)`, `Unsubscribe<T>(Action<T>)`, `Publish<T>(T)`. The type `T` is the channel. |
| `Runtime/EngineServices.cs` | static `EngineServices`: `Set<T>(T)` (null removes), `Get<T>()` (throws `InvalidOperationException` when absent), `TryGet<T>(out T)`, `Remove<T>()`. `T` is a class or interface. |
| `Runtime/EngineStorage.cs` | `interface IEngineStorage` (`HasKey`, `Get/SetString`, `Get/SetFloat`, `Get/SetInt`, `Delete`, `Save`); static `EngineStorage`: `Current`, extension `GetBool/SetBool/GetJson<T>/SetJson<T>`; `sealed class PlayerPrefsStorage : IEngineStorage`. |
| `Runtime/ITKamianets.Engine.Core.asmdef` | The Runtime assembly, no references. |
| `Editor/ITKamianets.Engine.Core.Editor.asmdef` | Editor-only assembly, references Runtime. No code yet. |
| `Tests/Runtime`, `Tests/Editor` | Test assemblies (NUnit through the Unity Test Framework). No test cases yet. |

## Usage rules

- Use `EngineLog` instead of `Debug.Log` in engine packages, with the package or feature as the category.
- Read settings through `EngineStorage.Current`, never `PlayerPrefs` directly, so a game can replace the storage
  with `EngineServices.Set<IEngineStorage>(...)`. Keys are namespaced by package (`input.bindings`).
- `EngineEvents` is for decoupled, same-process messages. Subscribe in `OnEnable`, unsubscribe in `OnDisable`.
  Use a struct or class per event type. It never crosses the network (that is `3d-unity-net`).
- `EngineServices` is for replacing defaults (cloud storage, test doubles), one instance per type.
- This package depends on nothing of ours and must stay that way: never reference another `3d-unity-*` package.
  Anything that needs a game concept belongs in a higher package or in the game.

## Traps

- `EngineEvents` and `EngineServices` statics are cleared at `SubsystemRegistration` (Play mode start), and
  `EngineLog.MinimumLevel` is reset to its default then. Register services after that (`RuntimeInitializeOnLoadMethod`
  with `BeforeSceneLoad` or later, or `Awake`), never in a static constructor or `SubsystemRegistration`.
- `EngineEvents.Publish` calls subscribers synchronously; a throwing subscriber is logged and the rest still run.
  Subscribing or unsubscribing inside a handler applies from the next `Publish`.
- `EngineStorage.GetJson/SetJson` use `JsonUtility`: public or `[SerializeField]` fields only, no dictionaries.
- `PlayerPrefsStorage` writes to disk on `Save()` and on quit; it is not for shared progress between devices
  (`3d-unity-firebase`).
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or copy the guid format by hand and check with
  `node .release/check-package.mjs`. Never rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled and `Tests/` do not run there. CI checks the changeset,
`package.json`, the `.meta` pairs and the release step. Compile and run the Test Runner (EditMode and PlayMode)
in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.

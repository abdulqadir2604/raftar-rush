# Raftar Rush (رفتار رش)

**Tagline:** *Feel the Speed. Chase the Adventure.*  
**Engine:** Unity 6 (URP, C#) — Android-first, offline-first 3D endless runner.

## Project Layout
- `Assets/_Project/Documentation/blueprint.md` — Full Game Design & Technical Blueprint.
- `Assets/_Project/Scripts/` — Modular C# gameplay, core services, save, localization, and monetization interfaces.
- `Assets/_Project/Localization/` — English (`en`) and Urdu (`ur`) string tables.
- `Assets/_Project/Tests/EditMode/` — NUnit unit tests for core gameplay, track generation, save integrity, and progression.
- `TestHarness/` — Standalone `.NET` test project to compile and run EditMode core logic tests without launching Unity Editor.

## Running Core Logic Tests (CLI)
```bash
dotnet test TestHarness/RaftarRush.Tests.csproj
```

## Opening in Unity 6
1. Open **Unity Hub** → **Add project from disk** → select `RaftarRush/`.
2. Ensure Unity 6 (`6000.0.x`) with **Android Build Support** is installed.
3. Open `Assets/_Project/Scenes/` and create/wire the `Boot`, `MainMenu`, and `Gameplay` scenes as described in the blueprint.

# Emberwake — Vertical Slice

> **A retired warrior and his apprentice carry the last living ember across a
> world frozen mid-breath to relight the beacon that holds back the long night.**

This repository contains a **complete Unity 6.3 / URP project** for *Emberwake*,
an original third-person action-adventure built for ARM64 Android phones.

---

## Important: what this project is

This is the **Step 1** foundation, already assembled into a Unity 6.3 project:

- `Assets/Emberwake/` — runtime code, Editor tooling, scenes, URP settings.
- `Assets/Settings/` — the template's renderer and global URP assets.
- `ProjectSettings/` — Android ARM64, IL2CPP, Vulkan/GLES3, three quality tiers.
- `Docs/` — setup, test checklist, IP bible, asset/licence rules.

**Phone-only?** Use [START_HERE_CLOUD.md](START_HERE_CLOUD.md) and
[Docs/PHONE_ONLY_CLOUD_BUILD.md](Docs/PHONE_ONLY_CLOUD_BUILD.md) to build the APK
with Unity Build Automation — no PC required.

**On a PC?** Open the project with Unity **6000.3.29f1** (or a compatible 6000.3
LTS patch), let it import, and run the **Emberwake > Setup** menus. Unity was not
available in the environment where this project was assembled, so the first Editor
import is also the compile check.

---

## Quick start (about 30–45 minutes)

1. Install **Unity 6000.3.29f1** (or a compatible 6000.3 LTS patch) with
   **Android Build Support** (SDK, NDK, OpenJDK) through Unity Hub.
2. In Unity Hub, choose **Add project from disk** and select this folder. Do not
   create a new project.
3. Wait for the first import and check the Console for compile errors.
4. Run the **Emberwake > Setup** menus **1 → 2 → 3 → 4** in order. They are
   idempotent and verify the Android, URP and quality configuration.
5. Build a development APK with **Emberwake > Build > Build Development APK** and
   install it on the Poco with `adb install -r ...`.

For a phone-only build, skip steps 1–5 and follow
**[START_HERE_CLOUD.md](START_HERE_CLOUD.md)**.

Full instructions, URP tables, build commands and the acceptance checklist:
**[Docs/STEP_01_PROJECT_SETUP.md](Docs/STEP_01_PROJECT_SETUP.md)**

---

## What Step 1 delivers

| Area | Delivered |
|---|---|
| Project | Unity 6 + URP + Android ARM64 configuration, exact settings |
| Rendering | Three URP assets (Low / Medium / High), one per quality level |
| Frame pacing | 60 FPS target on High, 30 FPS on Medium/Low, VSync off |
| Device detection | Model-agnostic scoring from GPU/RAM/CPU/texture/shader data |
| Persistence | Quality preference, sensitivity, volume, invert-Y, haptics |
| On-device QA | Runtime diagnostic overlay with tier buttons and live stats |
| Safe area | `SafeAreaFitter` for notches/punch-holes and rotation |
| Build | One-click development and release APK menus |
| Validation | Strict Editor validator for every setting that commonly breaks Android |
| Original IP | Title, characters, world, enemy/boss outline, visual/audio direction |
| Assets | Free/licensed source list with explicit chain-of-title rules |

---

## Quality architecture

```
GameBootstrap (persistent)
 ├─ GameSettingsService   PlayerPrefs options
 └─ GraphicsQualityService
     ├─ DeviceTierDetector  → Auto tier
     ├─ QualitySettings.SetQualityLevel(0/1/2)
     └─ Application.targetFrameRate = 60 / 30

Quality levels in Unity:
  Emberwake Low     → URP_Low.asset
  Emberwake Medium  → URP_Medium.asset
  Emberwake High    → URP_High.asset
```

The names are contractual. If they are missing, the runtime falls back to indices
0–2 and logs a warning; the Editor validator treats it as an error.

---

## Folder map

```
Emberwake/
├─ Assets/Emberwake/
│  ├─ Art/                  original models, materials, textures, VFX, UI
│  ├─ Audio/                original music, SFX, ambience
│  ├─ Code/
│  │  ├─ Runtime/Core/      bootstrap, settings, quality, device detection
│  │  ├─ Runtime/Debug/     on-device diagnostics
│  │  ├─ Runtime/UI/        safe-area fitting
│  │  └─ Editor/            setup, scene builder, validator, APK builder
│  ├─ Data/                 ScriptableObjects (combat data, skills, waves)
│  ├─ Scenes/               Boot.unity (created by the Editor menu)
│  ├─ Settings/Rendering/   URP_Low / URP_Medium / URP_High, volume profile
│  └─ ThirdParty/           only fully-cleared third-party assets
├─ Docs/
│  ├─ STEP_01_PROJECT_SETUP.md
│  ├─ ORIGINAL_IP_BIBLE.md
│  ├─ ASSET_SOURCES_AND_LICENSES.md
│  └─ PERFORMANCE_BUDGET.md
└─ Builds/Android/          generated APKs (git-ignored)
```

---

## Step 1 acceptance gate

Do not start Step 2 until all of these are true on a **physical device**:

- [ ] Unity Console has zero compile errors and zero red errors on Play.
- [ ] **Emberwake > Setup > 4. Validate Setup** reports PASS (warnings allowed).
- [ ] Boot scene renders URP materials with no pink.
- [ ] Diagnostic overlay shows the correct device, tier and target FPS.
- [ ] Low / Medium / High buttons change quality immediately.
- [ ] Preference survives an app restart.
- [ ] Development APK installs and launches on ARM64 hardware.
- [ ] APK contains only `lib/arm64-v8a`; Vulkan is the active API.
- [ ] High-end device holds the 60 FPS target in the empty test scene.
- [ ] Mid-range device holds the 30 FPS target in the empty test scene.
- [ ] No `NullReferenceException`, `MissingReferenceException` or shader errors in
      `adb logcat`.

The full checklist with expected values is in the setup guide.

---

## Roadmap

| Step | Deliverable |
|---|---|
| **1** | **Project setup, URP tiers, Android build, on-device QA** ← you are here |
| 2 | Player movement, over-the-shoulder camera, target lock, input abstraction |
| 3 | Combat core: light/heavy combos, dodge, block, parry, hitstop, stamina |
| 4 | Chain-hammer throw/recall, lock-on interactions, animation events |
| 5 | Companion AI (Yrsa): follow, assist, interrupt, revive |
| 6 | Enemy AI: Rime Husk, Frostmaw, Chanter + boss phase machine |
| 7 | Vertical-slice level: frozen pass, bridge, beacon arena, baked lighting |
| 8 | UI/UX: HUD, menus, skill tree, XP, health, settings, gamepad glyphs |
| 9 | Optimization: LODs, occlusion, texture compression, frame profiling |
| 10 | Final APK, signing, device matrix, 10-minute playtest |

Each step ends with complete scripts, exact Editor steps and a test checklist. No
step starts until you confirm the previous one.

---

## Originality rules (non-negotiable)

- All characters, story, weapons, art and music are **original work**.
- Third-party assets are allowed only for **raw materials** (CC0 textures, HDRIs,
  ambient SFX, OFL fonts) and must be logged in `Docs/ASSET_LEDGER.csv`.
- No Mixamo characters/animations, no downloaded character models, no library
  music, no traced concept art.
- Keep source files (`.blend`, `.krita`, `.wav`, `.mid`) and version history. That
  is your chain of title.

---

## Recommended reading order

1. [Step 1 setup and checklist](Docs/STEP_01_PROJECT_SETUP.md)
2. [How to play / preview the current build](Docs/HOW_TO_PLAY.md)
3. [Original IP bible](Docs/ORIGINAL_IP_BIBLE.md)
4. [Asset sources and licences](Docs/ASSET_SOURCES_AND_LICENSES.md)
5. [Performance budget](Docs/PERFORMANCE_BUDGET.md)
6. [Device test report template](Docs/STEP_01_TEST_REPORT.md)

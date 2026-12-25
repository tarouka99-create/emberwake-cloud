# Step 1 — Project Setup, URP Tiers, Android Build

**Goal:** a Unity 6 / URP project that builds a real ARM64 APK, runs on a physical
phone, switches between Low / Medium / High quality, and proves the rendering and
frame-pacing foundation before any gameplay is written.

**Time:** 30–45 minutes for setup, 20–30 minutes for device verification.

**Done when:** the acceptance checklist at the end of this document passes on at
least one high-end and one mid-range physical device.

> **Using the complete `EmberwakeCloud` project?** Skip Sections 1–3; the project,
> packages and URP assets are already present. Open the folder with Unity
> 6000.3.29f1 and start at Section 4.

> Labels in the URP Inspector can move by one or two pixels between URP 17 patch
> releases. The *values* below are the contract; if a label is named slightly
> differently, match the nearest equivalent field.

---

## 0. Prerequisites

### Hardware

- A Windows or macOS/Linux development machine with at least 16 GB RAM and 40 GB
  free disk space.
- A **physical Android phone** with:
  - ARM64 CPU (all current phones).
  - Android 8.0 (API 26) or newer.
  - USB debugging enabled.
  - A good USB cable (data, not charge-only).
- Do **not** use an emulator for performance validation. Emulators cannot measure
  mobile GPU cost or thermal behaviour.

### Software

- **Unity Hub** (latest).
- **Unity 6 LTS**, version `6000.0.x`.
  - In Unity Hub: **Installs > Install Editor > Unity 6 LTS**.
  - Add modules: **Android Build Support**, **Android SDK & NDK Tools**,
    **OpenJDK**.
- **Android Platform Tools** (`adb`). Unity installs a copy; you can also install
  Google's standalone platform-tools.
- Optional: **scrcpy** for low-latency device mirroring while testing.

Verify `adb`:

```bash
adb version
adb devices
```

The device must appear as `device`, not `unauthorized` or `emulator-*`. Accept the
RSA fingerprint prompt on the phone if needed.

---

## 1. Create the Unity project

1. Open **Unity Hub > Projects > New project**.
2. Select the **Universal 3D** template (Unity 6 URP template).
3. Project name: `Emberwake`.
4. Location: a short local path, e.g. `D:\Projects\Emberwake` or
   `~/Projects/Emberwake`.
   - Avoid OneDrive/Dropbox/iCloud-synced folders. They corrupt `Library/` and
     slow down asset imports.
   - Avoid paths with unusual characters.
5. Click **Create project**. Wait for the template to finish importing.
6. Open **Edit > Project Settings > Player** and confirm the project is using URP
   (the URP Global Settings asset exists under `Assets/Settings/`).

---

## 2. Install packages

Open **Window > Package Manager**, select **Unity Registry**, and install:

| Package | Why | Version |
|---|---|---|
| **Input System** | touch, gamepad, rebinding, UI module | latest verified for Unity 6 |
| **Cinemachine** | over-the-shoulder camera, target lock, collision | 3.x |
| **AI Navigation** | NavMesh surfaces, agents, off-mesh links | 2.x |
| **Universal RP** | already in the template | template version |
| **uGUI** | HUD and menus | template version |
| **Test Framework** | later automated tests | template version |

Do not hand-edit `Packages/manifest.json` to force versions. Let Unity resolve the
latest verified version for your Editor.

When the Input System asks to enable the new input backends:

1. Choose **Yes**.
2. Let the Editor restart.
3. Verify **Project Settings > Player > Other Settings > Active Input Handling** is
   **Input System Package (New)**.

> If you skip this, `BootDiagnostics` will have no UI input module and the quality
> buttons will not respond on device.

Optional packages for later steps (install now if you want a single restart):

- **Animation Rigging** — procedural weapon grips, look-at, companion aiming.
- **Addressables** — not needed for a 10-minute slice; skip to avoid build
  complexity.
- **Post Processing** — not needed; URP Volume is built in.

---

## 3. Import the Step 1 seed

1. Copy the entire `Assets/Emberwake` folder from this package into your Unity
   project's `Assets/` folder.
2. Copy the `Docs` folder to the project root (next to `Assets/`).
3. Copy the seed's `.gitignore` to the Unity project root (next to `Assets/`).
4. Return to Unity and wait for the import to finish.
5. Check the Console:
   - You may see warnings about missing URP assets and missing quality levels.
     That is expected until Section 5.
   - There must be **no compile errors**. If there are, stop and fix them before
     continuing; the setup menus will not appear until the Editor scripts compile.

The **Emberwake** menu should now appear in the menu bar.

---

## 4. Player settings (exact)

Open **Edit > Project Settings > Player**. Select the **Android** tab (the settings
are per-platform; make sure the Android icon is selected, not the standalone icon).

### 4.1 Identification

| Field | Value |
|---|---|
| Company Name | `Emberwake Studio` (or your studio) |
| Product Name | `Emberwake` |
| Bundle Version | `0.1.0` |
| Bundle Version Code | `1` |
| Package Name | `com.yourstudio.emberwake` |

The package name must be globally unique before any store release. Change
`yourstudio` now; the setup script also writes this placeholder.

### 4.2 Resolution and Presentation

| Field | Value |
|---|---|
| Default Orientation | **Auto Rotation** |
| Allowed orientations | **Landscape Left** and **Landscape Right** only |
| Portrait / Portrait Upside Down | **Off** |
| Render outside safe area | **Off** |
| Resizable Window | **Off** |
| Fullscreen Mode | **Fullscreen Window** (or Fullscreen) |
| Hide Navigation Bar | **On** (immersive) |

We render inside the safe area and let `SafeAreaFitter` inset the HUD. This avoids
notches and punch-holes covering health bars or buttons.

### 4.3 Other Settings

| Field | Value | Why |
|---|---|---|
| Color Space | **Linear** | correct PBR lighting; required for URP |
| Auto Graphics API | **Off** | we control the API order |
| Graphics APIs | **Vulkan**, then **OpenGLES3** | Vulkan first; GLES3 fallback |
| Scripting Backend | **IL2CPP** | required for ARM64 and performance |
| Target Architectures | **ARM64 only** | modern devices; smaller APK |
| Minimum API Level | **Android 8.0 (API 26)** | Vulkan/GLES3 baseline |
| Target API Level | **Highest installed** | current Play requirement |
| Active Input Handling | **Input System Package (New)** | touch + gamepad |
| Managed Stripping Level | **Medium** | safe first pass; tune later |
| IL2CPP Code Generation | **Faster runtime** (release) / **Faster (smaller) builds** (iteration) | release quality vs build time |
| Incremental GC | **On** | fewer frame spikes |
| API Compatibility Level | **.NET Standard 2.1** | Unity 6 default |
| Allow 'unsafe' Code | **Off** | not needed |

### 4.4 Graphics

| Field | Value |
|---|---|
| Scriptable Render Pipeline Settings | per quality level (Section 5) |
| SRP Batcher | **On** |
| Static Batching | **On** |
| Dynamic Batching | **Off** |
| GPU Skinning | **On** |
| Graphics Jobs | **Off** for the first build; test later |
| Texture Compression | **ASTC** |
| Lightmap Encoding | **Normal Quality** |
| Lightmap Streaming | **On** |
| 32-bit Display Buffer | **Off** |
| Preserve Framebuffer Alpha | **Off** |
| Multithreaded Rendering | **On** |

ASTC is essential on mobile: it gives good quality at 4–8 bits per pixel and is
supported by all Vulkan/GLES3 phones in scope. Do not ship ETC2 unless you need a
fallback for very old devices.

### 4.5 Time and Audio

| Field | Value |
|---|---|
| Fixed Timestep | `0.0166667` (60 Hz) |
| Maximum Allowed Timestep | `0.1` |
| Audio Sample Rate | `48000` |
| DSP Buffer Size | **Good latency** |

A 60 Hz fixed timestep keeps combat physics deterministic enough for hitboxes and
dodges. If CPU profiling later shows physics cost, move to 50 Hz in Step 9.

### 4.6 Editor / version control

| Field | Value |
|---|---|
| Asset Serialization | **Force Text** |
| Version Control Mode | **Visible Meta Files** |

These make Git diffs and merges sane. Commit `.meta` files.

---

## 5. Quality levels and URP assets

### 5.1 Create the three quality levels

Open **Edit > Project Settings > Quality**.

The URP template may already have levels named *Performant*, *Balanced*,
*High Fidelity*. You have two options:

- **Preferred:** rename the existing three to the exact names below and delete any
  extras.
- Or click **+** to add levels and delete the unused ones.

The three names are contractual:

```
Emberwake Low
Emberwake Medium
Emberwake High
```

They must be **exactly** these strings: same spelling, capitalization and single
spaces. The runtime looks them up by name.

For each level, set **Render Pipeline Asset**:

| Quality level | Render Pipeline Asset |
|---|---|
| Emberwake Low | `Assets/Emberwake/Settings/Rendering/URP_Low.asset` |
| Emberwake Medium | `Assets/Emberwake/Settings/Rendering/URP_Medium.asset` |
| Emberwake High | `Assets/Emberwake/Settings/Rendering/URP_High.asset` |

### 5.2 Create the three URP assets

1. In the Project window, open the template's `Assets/Settings` folder.
2. Select the URP asset that the template uses (often `URP-Balanced` or
   `URP-HighFidelity`).
3. Press **Ctrl+D / Cmd+D** twice to make two copies.
4. Rename and move the three assets to:

```
Assets/Emberwake/Settings/Rendering/URP_Low.asset
Assets/Emberwake/Settings/Rendering/URP_Medium.asset
Assets/Emberwake/Settings/Rendering/URP_High.asset
```

5. Each URP asset references a **Universal Renderer** asset. For Step 1 it is fine
   for all three to share the template renderer. In Step 9 we will split renderer
   features (SSAO, decals) per tier.
6. Do **not** rename the renderer assets yet; the URP asset references them by
   GUID.

### 5.3 URP asset values

Select each URP asset and set the following. The Inspector groups are
**Rendering**, **Quality**, **Lighting**, **Shadows**, **Post-processing**.

#### Core rendering

| Setting | Low | Medium | High |
|---|---|---|---|
| Render Scale | `0.75` | `0.85` | `1.0` |
| Upscaling Filter | Bilinear | Bilinear | Bilinear |
| HDR | Off | Off | **On** |
| MSAA | Disabled | 2x | 4x |
| Depth Texture | Off | Off | **On** (needed for SSAO later) |
| Opaque Texture | Off | Off | Off |
| Terrain Holes | Off | Off | Off |

Render Scale below 1.0 renders 3D at a lower internal resolution and upscales. It
is the cheapest large GPU win on mobile and is less visible on a phone than on a
monitor. Keep the UI at native resolution (uGUI is separate).

#### Shadows

| Setting | Low | Medium | High |
|---|---|---|---|
| Main Light Shadows | On | On | On |
| Shadow Resolution | `512` | `1024` | `2048` |
| Soft Shadows | Off | On | On |
| Shadow Distance | `18` | `30` | `45` |
| Cascade Count | `1` | `2` | `4` |
| Depth Bias | `1.0` | `1.0` | `1.0` |
| Normal Bias | `1.0` | `1.0` | `1.0` |

Four cascades at 45 m on a high-end phone is acceptable with a 2048 atlas. If the
high-end device misses 60 FPS in the real level, reduce to 3 cascades / 35 m before
touching character quality.

#### Additional lights

| Setting | Low | Medium | High |
|---|---|---|---|
| Additional Lights | Disabled | Per Pixel, `2` | Per Pixel, `4` |
| Cast Shadows (additional) | Off | Off | On |
| Shadow Resolution (additional) | `256` | `512` | `1024` |

Ember point lights are central to the art direction. Low disables them entirely;
Medium allows two non-shadowed point lights; High allows four and shadows for the
hero light only.

#### Other

| Setting | Low | Medium | High |
|---|---|---|---|
| Reflection Probe Blending | Off | On | On |
| SH Evaluation Mode | Per Vertex | Per Pixel | Per Pixel |
| Post-processing | On | On | On |
| SRP Batcher | On | On | On |
| Dynamic Batching | Off | Off | Off |

Post-processing is enabled on the URP asset and on the camera. The actual effects
are controlled by the global Volume profile:
`Assets/Emberwake/Settings/Rendering/VP_BootTest.asset`.

If your URP patch does not show a **Post-processing** toggle on the URP asset,
leave it at the default and enable **Post Processing** on the camera's
`Universal Additional Camera Data` component. The Volume profile still drives the
effects.

Step 1 uses:
- Tonemapping: ACES.
- Bloom: threshold 0.9, intensity 0.35.
- Color Adjustments: contrast +8, saturation −4.

Low can later use a cheaper volume profile with only tonemapping. For now, keep the
same profile on all tiers to validate the pipeline; the GPU cost difference is
small at 0.75 render scale.

### 5.4 Unity QualitySettings scalar values

Still in **Project Settings > Quality**, select each level and set:

| Setting | Low | Medium | High |
|---|---|---|---|
| Pixel Light Count | `0` | `2` | `4` |
| Shadows | Hard Only | All | All |
| Shadow Resolution | Low | Medium | High |
| Shadow Projection | Close Fit | Close Fit | Close Fit |
| Shadow Cascades | One | Two | Four |
| Shadow Distance | `18` | `30` | `45` |
| Anti Aliasing | Disabled | 2x | 4x |
| Texture Quality | Half | Full | Full |
| Anisotropic Textures | Disabled | Per Texture | Force Enable |
| LOD Bias | `0.7` | `1.0` | `1.5` |
| Maximum LOD Level | `1` | `0` | `0` |
| Skin Weights | `2` | `4` | `4` |
| Particle Raycast Budget | `64` | `128` | `256` |
| Realtime Reflection Probes | Off | Off | Off |
| Soft Particles | Off | On | On |
| V Sync Count | `0` | `0` | `0` |

> URP uses the **MSAA** value in the URP asset, not the QualitySettings
> `Anti Aliasing` value. Keep the two consistent so the Inspector tells the truth.

### 5.5 Assign the URP assets with the menu

Run:

```
Emberwake > Setup > 2. Assign URP Assets to Quality Levels
```

This finds the three assets by exact path and assigns them to the three exact
quality-level names. If a name is missing, it logs a red error and changes nothing.
The full validator is run after the Boot scene exists (Section 6), because it also
checks that scene and its Build Settings entry.

---

## 6. Create and test the Boot scene

Run:

```
Emberwake > Setup > 3. Create Boot Test Scene
```

This creates `Assets/Emberwake/Scenes/Boot.unity` with:

- A `GameBootstrap` object (persistent, loads settings, picks quality, sets FPS).
- A camera with URP post-processing enabled.
- A directional sun with soft shadows.
- A ground plane, ice/iron/ember primitives, two point lights.
- A global Volume with ACES tonemapping, bloom and color adjustments.
- The scene added to Build Settings as scene 0.

Press **Play** in the Editor.

Expected in the Game view:

- Cold blue-grey sky and fog.
- A dark ground plane, three test objects, warm ember point light.
- The diagnostic panel in the top-left with device/tier/FPS.
- No pink materials.
- Console logs `[Emberwake] Boot complete...`.

If the diagnostic panel does not appear, check that `GameBootstrap` is in the
scene and that `Debug.isDebugBuild` / Editor is true.

Now run:

```
Emberwake > Setup > 4. Validate Setup
```

Expected: a **PASS** dialog, or warnings only (placeholder bundle id, legacy input
if you have not restarted). Fix every red error before building.

### Editor-only quality test

Use the diagnostic buttons:

- **AUTO** — re-runs device detection (Editor returns High).
- **LOW** — switches to Emberwake Low; shadows shrink, MSAA off, render scale 0.75.
- **MEDIUM** — 2x MSAA, 0.85 render scale.
- **HIGH** — 4x MSAA, HDR, 1.0 render scale.

Switching should be immediate. The log prints the tier and quality level. The
choice is stored in `PlayerPrefs` and survives Play-mode restarts.

---

## 7. Build the APK

### 7.1 Prepare the device

1. On the phone: **Settings > About phone > Build number** — tap 7 times.
2. **Developer options > USB debugging** — on.
3. Connect USB; choose **File transfer / MTP** if prompted.
4. Accept the RSA fingerprint.
5. Verify:

```bash
adb devices
# emulator-5554  device      <-- WRONG: do not use
# R58M1234567    device      <-- physical phone, good
```

### 7.2 Build

Run:

```
Emberwake > Build > Build Development APK
```

Output:

```
Builds/Android/Emberwake-dev.apk
```

> **No PC?** Use the phone-only cloud build instead:
> [PHONE_ONLY_CLOUD_BUILD.md](PHONE_ONLY_CLOUD_BUILD.md).

The builder:

- Validates all setup rules first.
- Switches the active build target to Android if needed.
- Uses IL2CPP + ARM64 only + Vulkan/GLES3.
- Uses a development build with debug symbols so you can see logs and the
  diagnostic overlay.
- Sets IL2CPP to Debug for faster iteration.

For a performance/quality test closer to shipping, run **Build Release APK**
(`Builds/Android/Emberwake-release.apk`). It uses IL2CPP Release and no development
overhead. Release builds are still signed with the debug keystore until Step 10;
that is fine for sideloading, not for store upload.

### 7.3 Install and launch

```bash
adb install -r "Builds/Android/Emberwake-dev.apk"
adb shell monkey -p com.yourstudio.emberwake -c android.intent.category.LAUNCHER 1
```

If you changed the bundle id, replace `com.yourstudio.emberwake`.

Tail logs:

```bash
adb logcat -c
adb logcat -s Unity:V
```

Capture a screenshot:

```bash
adb exec-out screencap -p > Boot_high_end.png
```

### 7.4 Verify the APK is really ARM64

```bash
unzip -l Builds/Android/Emberwake-dev.apk | grep "lib/"
```

Expected:

```
lib/arm64-v8a/libil2cpp.so
lib/arm64-v8a/libunity.so
lib/arm64-v8a/libmain.so
```

There must be **no** `lib/armeabi-v7a` or `lib/x86` entries. If there are, the
Target Architectures setting did not apply.

Check the installed ABI:

```bash
adb shell dumpsys package com.yourstudio.emberwake | grep -i primaryCpuAbi
```

Expected: `primaryCpuAbi=arm64-v8a`.

---

## 8. Step 1 acceptance checklist

Record the device model, OS, and results. Do this on **both** a high-end and a
mid-range phone.

### A. Editor and project

- [ ] **A1** Unity opens the project with zero compile errors.
- [ ] **A2** Console has no red errors after the first import.
- [ ] **A3** `Emberwake > Setup > 4. Validate Setup` shows **PASS** (warnings
      allowed).
- [ ] **A4** Quality levels are named exactly `Emberwake Low`, `Emberwake Medium`,
      `Emberwake High`, in that order, and each has the matching URP asset.
- [ ] **A5** Boot scene is scene 0 in **File > Build Settings**.
- [ ] **A6** Play mode shows the test scene, URP materials, shadows, bloom and no
      pink.

### B. Device boot

- [ ] **B1** APK installs with `adb install -r` and launches without a crash.
- [ ] **B2** App is landscape; rotating the phone 180° keeps it landscape and the
      HUD stays inside the safe area.
- [ ] **B3** Diagnostic overlay shows the real device model, GPU, API, RAM and
      tier.
- [ ] **B4** `SystemInfo.graphicsDeviceType` shows **Vulkan** on a device that
      supports it. (Some older devices legitimately fall back to OpenGLES3.)
- [ ] **B5** No `NullReferenceException`, `MissingReferenceException`, shader
      error or `DllNotFoundException` in logcat for 5 minutes.
- [ ] **B6** Startup to first frame is under 8 seconds on the mid-range device.

### C. Quality switching

- [ ] **C1** **LOW** switches to `Emberwake Low`, target FPS 30, shadows at 512,
      MSAA off.
- [ ] **C2** **MEDIUM** switches to `Emberwake Medium`, target FPS 30, 2x MSAA,
      1024 shadows.
- [ ] **C3** **HIGH** switches to `Emberwake High`, target FPS 60, 4x MSAA, HDR,
      2048 shadows.
- [ ] **C4** **AUTO** returns to the detected tier.
- [ ] **C5** After force-stop and relaunch, the last explicit tier is still
      selected.
- [ ] **C6** After selecting AUTO, force-stop and relaunch, the detected tier is
      used again.

### D. Performance baseline (empty test scene)

- [ ] **D1** High-end device (Snapdragon 8 Gen 2/3, Dimensity 9200+, Tensor G3+):
      smoothed FPS ≥ 58 for 60 seconds at High.
- [ ] **D2** Mid-range device (Snapdragon 7-series, Dimensity 8000-series, older
      flagship): smoothed FPS ≥ 28 for 60 seconds at Medium.
- [ ] **D3** Frame time is stable; no repeated 100 ms+ spikes in the overlay or
      `dumpsys gfxinfo`.
- [ ] **D4** After 10 minutes, the device is warm but the app has not dropped
      below 45 FPS (high) / 25 FPS (mid) from thermal throttling.
- [ ] **D5** Memory is stable; no monotonic growth in `dumpsys meminfo` over 10
      minutes.

### E. Build hygiene

- [ ] **E1** APK contains only `arm64-v8a`.
- [ ] **E2** `primaryCpuAbi=arm64-v8a`.
- [ ] **E3** Development APK size is recorded (baseline: expected under 80 MB).
- [ ] **E4** Release APK builds and launches (debug signing is acceptable now).
- [ ] **E5** The app does not request unnecessary permissions. Unity may add
      internet access; remove it later if unused.

Record results in a simple table:

| Device | SoC | RAM | Tier | Low | Medium | High | Notes |
|---|---|---|---|---|---|---|---|
|  |  |  |  |  |  |  |  |
|  |  |  |  |  |  |  |  |

---

## 9. Troubleshooting

### The Emberwake menu is missing

There is a compile error. Open the Console, fix the first error, and wait for Unity
to finish compiling. Editor scripts under `Assets/Emberwake/Code/Editor/` compile
into the Editor assembly and will not load if any script fails.

### Pink materials

URP is not the active render pipeline, or the material shader is not URP/Lit.

1. Check **Project Settings > Graphics > Scriptable Render Pipeline Settings** and
   the per-quality **Render Pipeline Asset**.
2. Re-run **Emberwake > Setup > 2. Assign URP Assets to Quality Levels**.
3. Select a pink material and set its shader to **Universal Render Pipeline/Lit**.

### Black screen on Vulkan

Some vendor Vulkan drivers are broken. For diagnosis only, switch the Graphics API
order to OpenGLES3, rebuild, and confirm the scene appears. Then:

- Update the device firmware.
- Check logcat for `Vulkan` errors.
- Keep GLES3 as the second API; Unity falls back automatically on most devices.

Do not ship a Vulkan-only build until it has been tested on the device matrix.

### Quality buttons do nothing on device

- Input System is not installed, or Active Input Handling is still legacy.
- `BootDiagnostics` created an `EventSystem`, but an existing `StandaloneInputModule`
  is intercepting input.
- Check the overlay text: `Input: Input System (New)` is expected.
- Set Active Input Handling to **Input System Package (New)**, restart, rebuild.

### `Quality level 'Emberwake ...' was not found`

Rename the levels exactly, with no trailing spaces. The validator shows which one
is missing. Do not use "Emberwake Low " or "EmberwakeLow".

### `Missing URP assets`

The paths must be exactly:

```
Assets/Emberwake/Settings/Rendering/URP_Low.asset
Assets/Emberwake/Settings/Rendering/URP_Medium.asset
Assets/Emberwake/Settings/Rendering/URP_High.asset
```

Asset names are case-sensitive in code. Move/rename the duplicates accordingly.

### `adb` is not found

Use Unity's bundled platform-tools. On Windows:

```
C:\Program Files\Unity\Hub\Editor\6000.0.xxf1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe
```

On macOS:

```
/Applications/Unity/Hub/Editor/6000.0.xxf1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb
```

Add it to `PATH` or call it by full path.

### Gradle / IL2CPP build fails

- Confirm Android Build Support, SDK/NDK and OpenJDK are installed through Unity
  Hub (not a random system JDK).
- Close other Unity instances and Android Studio.
- Delete `Library/` only as a last resort; it forces a full reimport.
- Read the **first** error in the Console, not the last.

### Build succeeds but app crashes on launch

```bash
adb logcat -c
adb shell monkey -p com.yourstudio.emberwake -c android.intent.category.LAUNCHER 1
adb logcat -s Unity:V AndroidRuntime:E DEBUG:E
```

Common causes: missing ARM64 libs, Vulkan driver crash, or a script using an API
that was stripped. Test the development build first; it has readable symbols.

---

## 10. Version control

Create a Git repository at the project root and use this `.gitignore` (already in
the seed):

```gitignore
[Ll]ibrary/
[Tt]emp/
[Oo]bj/
[Bb]uild/
[Bb]uilds/
[Ll]ogs/
[Uu]ser[Ss]ettings/
[Mm]emoryCaptures/
[Rr]ecordings/
*.csproj
*.sln
*.suo
*.user
*.pidb
*.booproj
*.svd
*.pdb
*.mdb
.vs/
.idea/
.DS_Store
```

Commit:

- `Assets/`
- `Packages/manifest.json` and `Packages/packages-lock.json`
- `ProjectSettings/`
- `Docs/`
- `.gitignore`

Do not commit `Library/`, `Temp/`, `Builds/`, `Logs/` or IDE files.

For large original art later, add **Git LFS**:

```bash
git lfs install
git lfs track "*.psd" "*.tif" "*.exr" "*.fbx" "*.blend" "*.wav" "*.png"
git add .gitattributes
```

---

## 11. What Step 2 will add

Once Step 1 passes, Step 2 will deliver:

- An `InputReader` abstraction for touch, gamepad and Editor mouse/keyboard.
- A third-person character controller with walk/run, turn assist and slope
  handling.
- An over-the-shoulder Cinemachine rig with collision and zoom.
- Target lock with soft/hard lock, target switching and camera framing.
- A greybox playground scene and a new test checklist.

Do not start Step 2 until the Step 1 gate passes on real hardware. The quality
tier and frame-pacing foundation is what keeps the rest of the project honest.

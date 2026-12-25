# How to Play / Preview Emberwake

## Read this first

**There is no playable game build yet.**

Step 1 is the technical foundation: a Unity 6.3 / URP project that boots, selects a
quality tier, shows an on-device diagnostic overlay and builds an ARM64 APK. The
Boot scene contains a camera, lights, a test environment and a quality-test panel.
There is **no player character, combat, level or boss** in this build.

- To install the Step 1 APK on your phone: use **Path A** (cloud build, no PC).
- To preview the Step 1 test scene on a PC: use **Path B** (Unity Editor).
- To play the actual 10-minute vertical slice: we must complete Steps 2–10 first.

---

## Path A — Phone-only cloud build (recommended for you)

The complete project lives in **Emberwake_Cloud_Project**. Follow
[START_HERE_CLOUD.md](../START_HERE_CLOUD.md) and
[PHONE_ONLY_CLOUD_BUILD.md](PHONE_ONLY_CLOUD_BUILD.md).

Summary:

1. Import the project into a GitHub repository (or upload the ZIP and run the
   unpack workflow).
2. Connect it to Unity Build Automation.
3. Create an Android target with Pre-Export Method
   `Emberwake.EditorTools.CIBuild.Prepare`.
4. Build, download the APK, install it on the Poco X6 Pro.

---

## Path B — Preview in the Unity Editor (PC)

You need Unity **6000.3.29f1** (or a compatible 6000.3 LTS patch) installed.

1. Open **Unity Hub > Add project from disk**.
2. Select the `Emberwake_Cloud_Project` folder (the one containing `Assets/`).
3. Wait for the first import to finish and check the Console for compile errors.
4. Run these menus in order:
   - **Emberwake > Setup > 1. Apply Android Project Settings**
   - **Emberwake > Setup > 2. Assign URP Assets to Quality Levels**
   - **Emberwake > Setup > 3. Create Boot Test Scene**
   - **Emberwake > Setup > 4. Validate Setup**
5. Open `Assets/Emberwake/Scenes/Boot.unity` and press **Play**.

### What you should see

- A cold blue test scene with a ground plane, ice/iron/ember primitives.
- A diagnostic panel in the top-left with device info, tier and FPS.
- **LOW / MEDIUM / HIGH / AUTO** buttons that change the quality tier live.
- A **HIDE / SHOW** button for the panel.

### What you cannot do

- Move a character.
- Attack, dodge, block or parry.
- Throw the chain-hammer.
- Fight enemies or the boss.

Those arrive in later steps.

---

## Path C — Install the APK built on a PC

This is the “no emulator” path. It still only shows the Step 1 test scene.

### Prerequisites

- Android 8.0 (API 26) or newer, ARM64 phone.
- USB debugging enabled, or the ability to copy the APK to the phone.
- Unity Android Build Support installed (SDK, NDK, OpenJDK).

### Build

1. Complete Section 4 (Player settings) and Section 5 (quality levels/URP assets)
   of `Docs/STEP_01_PROJECT_SETUP.md`.
2. Run **Emberwake > Setup > 3. Create Boot Test Scene**.
3. Run **Emberwake > Setup > 4. Validate Setup** and fix every red error.
4. Run **Emberwake > Build > Build Development APK**.
5. Find the APK at:

```
Builds/Android/Emberwake-dev.apk
```

### Install with USB (recommended)

```bash
adb devices
adb install -r "Builds/Android/Emberwake-dev.apk"
adb shell monkey -p com.yourstudio.emberwake -c android.intent.category.LAUNCHER 1
```

If you changed the bundle id, replace `com.yourstudio.emberwake`.

### Install without USB

1. Copy `Emberwake-dev.apk` to the phone (USB file transfer, Google Drive, etc.).
2. Tap the APK in the Files app.
3. Allow **Install unknown apps** for that file manager when prompted.
4. Install and open **Emberwake**.

Android may warn that the app is from an unknown developer. That is expected for
a sideloaded development build.

### What you should see on the phone

- Landscape orientation.
- The same test scene and diagnostic panel.
- Real device model, GPU, Vulkan/GLES3, RAM and detected tier.
- Quality buttons that work with touch.
- The selected tier persists after force-stopping and reopening the app.

### Poco X6 Pro / HyperOS notes

The Poco X6 Pro is a good Step 1 test device:

- ARM64, MediaTek Dimensity 8300-Ultra, Mali-G615 GPU, 12 GB RAM, 120 Hz display.
- Vulkan is supported; the app should report **Vulkan** in the overlay.
- Expect the detector to pick **High** (or Medium if the driver reports shared
  graphics memory conservatively). Tap **HIGH** to test the top tier either way.
- In the empty test scene it should hold 60 FPS easily. That does **not** mean the
  final level will hold 60; the real combat scene is measured in later steps.

HyperOS setup:

1. **Settings > About phone > tap OS version 7 times** to unlock Developer options.
2. **Settings > Additional settings > Developer options**:
   - USB debugging: on
   - Install via USB: on
   - USB debugging (Security settings): on if available
3. Connect USB, choose **File transfer**, and accept the RSA prompt.
4. If `adb install` fails with `INSTALL_FAILED_USER_RESTRICTED`, turn on
   **Install via USB** and sign in to a Mi account if HyperOS asks.
5. For performance tests, disable **Battery saver** and avoid **Game Turbo**
   overlays; they can change frame pacing and hide the real result.
6. Set the display refresh rate to **120 Hz** while testing so a 60 FPS cap is not
   confused with a 60 Hz panel limit.

Useful commands:

```bash
adb devices
adb install -r "Builds/Android/Emberwake-dev.apk"
adb shell monkey -p com.yourstudio.emberwake -c android.intent.category.LAUNCHER 1
adb logcat -s Unity:V
```

If `adb devices` shows `unauthorized`, revoke USB debugging authorizations in
Developer options, reconnect, and accept the prompt again.

---

## Path C — Play the actual game

The playable vertical slice requires the following steps, each with its own
scripts, Editor instructions and test checklist:

| Step | What it adds |
|---|---|
| 2 | Player movement, over-the-shoulder camera, target lock |
| 3 | Light/heavy combos, dodge, block, parry |
| 4 | Chain-hammer throw and recall |
| 5 | Yrsa companion AI |
| 6 | Three enemy types and the Hollow Warden boss |
| 7 | The frozen level, baked lighting, LODs, occlusion |
| 8 | HUD, health, XP, skill tree, menus, touch/gamepad UI |
| 9 | Performance optimization and device tuning |
| 10 | Final signed APK and 10-minute playtest |

Do not skip ahead: each step depends on the previous one compiling and passing its
device test.

---

## Common questions

### “Can I just download an APK from here?”

No. This environment has no Unity Editor or Android SDK, so I cannot compile an
APK here. The Step 1 package is source + exact build instructions. You build the
APK on your Unity machine.

### “Why does the test scene have no character?”

Because Step 1 is deliberately scoped to pipeline, quality tiers, build settings
and device validation. Adding gameplay before that foundation is stable creates
expensive rework.

### “Can I use an emulator?”

For a quick look, yes, but it will not tell you anything about real mobile
performance, thermal behaviour or Vulkan driver issues. The acceptance checklist
requires a physical ARM64 phone.

### “The quality buttons do nothing.”

Check:

- Input System is installed.
- Active Input Handling is **Input System Package (New)**.
- The overlay says `Input: Input System (New)`.
- You rebuilt after changing the setting.

### “The scene is pink.”

URP is not active, or the materials are not using URP/Lit. Re-run
**Emberwake > Setup > 2. Assign URP Assets to Quality Levels** and check the
per-quality Render Pipeline Asset.

### “Unity says the quality level is missing.”

The three quality levels must be named exactly:

```
Emberwake Low
Emberwake Medium
Emberwake High
```

No trailing spaces, no different capitalization.

---

## What to send me after you try it

If you want to continue, send:

- Whether you used the Editor or a phone.
- Phone model / SoC / RAM (if on device).
- The detected tier and active graphics API from the overlay.
- A screenshot of the test scene.
- Any red Console errors or `adb logcat` errors.

Then reply **“Step 1 approved”** and I will deliver Step 2.

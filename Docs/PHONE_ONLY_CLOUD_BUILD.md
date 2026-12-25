# Phone-Only Cloud Build — Real Unity APK

This is the phone-only route to a **real Unity 6 APK** for the Poco X6 Pro.
No PC is required, but you need two free accounts and about 20–30 minutes for the
first setup.

> **What you will get:** the Step 1 Boot test scene, with URP rendering, quality
> tiers and the diagnostic overlay. It is **not** the final game yet. Combat and
> the level arrive in later steps.

---

## What you need

- The Poco X6 Pro (or any Android phone) with a browser.
- A **GitHub account** — free: https://github.com/signup
- A **Unity account** — free: https://id.unity.com
- The file `Emberwake_Cloud_Project.zip` from this package.
- Internet access for the build (Unity Build Automation runs in the cloud).

You do **not** need to install Unity, Android Studio or a JDK on the phone.

---

## Part 1 — Put the project on GitHub

GitHub's mobile upload can upload one file but cannot preserve folders. The ZIP
contains a tiny GitHub Action that unpacks the project for you.

### 1. Create the repository

1. Open GitHub in the phone browser and sign in.
2. Tap **+ > New repository**.
3. Name: `emberwake-cloud`
4. Visibility: **Public** is simplest. Private works too, but Unity Build
   Automation will need a personal access token.
5. Do **not** add a README, .gitignore or license.
6. Tap **Create repository**.

### 2. Upload the ZIP

1. On the new empty repository, tap **Add file > Upload files**.
2. Select `Emberwake_Cloud_Project.zip` from the phone's Downloads.
3. Tap **Commit changes**.

The repository now contains one ZIP file. Do not extract it manually.

### 3. Add the unpack workflow

The workflow must exist before it can run.

1. Tap **Add file > Create new file**.
2. File name:

```
.github/workflows/unpack.yml
```

3. Paste the contents of `unpack.yml` from this package
   (`EmberwakeCloud/.github/workflows/unpack.yml`).
4. Tap **Commit changes**.

### 4. Wait for the unpack action

1. Open the **Actions** tab.
2. You should see **Unpack Emberwake project** running.
3. Wait for the green check.
4. Go back to the **Code** tab. The repository should now contain:

```
Assets/
Packages/
ProjectSettings/
Docs/
README.md
```

The ZIP is removed automatically. The workflow file remains; you can delete it
later if you want a clean repository.

> If the action fails, open the failed step and read the first red line. The most
> common cause is that the ZIP was not at the repository root or the workflow was
> created at the wrong path.

---

## Part 2 — Connect Unity Build Automation

Unity Build Automation is part of Unity DevOps. It has a free usage allowance and
handles the Unity license for you, so you do not need a local Unity install.

### 1. Create/sign in to Unity

1. Open https://cloud.unity.com in the phone browser.
2. Sign in with your Unity ID.
3. Create an organization if prompted. The free plan is enough for this build.
4. Open **Development > Build Automation**.
   - If it is not visible, use the search or **+** next to **Shortcuts**.

### 2. Connect GitHub

1. In Build Automation, choose **Connect to GitHub** (or **Add repository**).
2. Authorize Unity to read your GitHub repositories.
3. Select `emberwake-cloud`.
4. If the repository is private, create a GitHub **fine-grained personal access
   token** with **Contents: Read** for that repository and paste it when Unity
   asks. For a public repository, the OAuth connection is enough.

### 3. Create the Android build target

1. Tap **New build target** / **Create build configuration**.
2. Fill in:

| Field | Value |
|---|---|
| Repository | `emberwake-cloud` |
| Branch | `main` |
| Project subfolder | *(leave empty)* |
| Unity version | **6000.3.29f1** (or the closest 6000.3 LTS offered) |
| Target platform | **Android** |
| Build output | **APK** (not AAB) |
| Bundle ID | `com.yourstudio.emberwake` |

3. Under **Credentials**, choose:

```
Auto-generated debug keystore (for development only)
```

This is fine for sideloading on your own phone. For a store release, create a real
keystore later.

### 4. Set the pre-export method and scene

Open **Advanced settings** for the Android target.

| Field | Value |
|---|---|
| Pre-Export Method | `Emberwake.EditorTools.CIBuild.Prepare` |
| Scenes | `Assets/Emberwake/Scenes/Boot.unity` |

The pre-export method:

- Applies Android player settings (IL2CPP, ARM64, Vulkan first, landscape).
- Regenerates the Boot test scene with the real URP setup.
- Ensures the scene is in Build Settings.

If the UI asks for a scene list and will not accept the path before the first
build, choose **Use Build Settings**. The placeholder scene is already committed,
and the pre-export method replaces it.

### 5. Run the build

1. Tap **Build** / **Start build**.
2. Wait 5–15 minutes for the first build. Unity has to import the project and
   compile IL2CPP.
3. Open the build result. When it succeeds, download the **APK** artifact.

---

## Part 3 — Install on the Poco X6 Pro

1. Download the APK to the phone.
2. Open **Files** and tap the APK.
3. Allow **Install unknown apps** for the browser or file manager when prompted.
4. Install and open **Emberwake**.

HyperOS may warn that the app is from an unknown developer. That is normal for a
sideloaded development build.

### What you should see

- Landscape orientation.
- The Boot test scene: cold ground, ice/iron/ember primitives, sun, bloom.
- A diagnostic panel with device model, GPU, Vulkan/GLES3, RAM and tier.
- **LOW / MEDIUM / HIGH / AUTO** buttons that change quality live.
- On the Poco X6 Pro, expect **High** (or Medium if the driver reports shared
  graphics memory conservatively). Tap **HIGH** to test the top tier.

This is the Step 1 test scene, not combat. It proves the phone, renderer, quality
tiers and APK pipeline.

---

## Troubleshooting

### The GitHub Action fails

- Confirm the ZIP is named exactly `Emberwake_Cloud_Project.zip`.
- Confirm the workflow path is `.github/workflows/unpack.yml`.
- Open the action log; the first red line is the cause.
- If the ZIP was uploaded to a subfolder, move it to the repository root.

### Unity Build Automation cannot see the repository

- Re-authorize GitHub.
- For a private repo, use a fine-grained PAT with **Contents: Read**.
- Make sure the repository contains `ProjectSettings/ProjectVersion.txt` after
  unpacking.

### The build fails at `CIBuild.Prepare`

- The pre-export method name must be exact:
  `Emberwake.EditorTools.CIBuild.Prepare`
- Check the build log for C# compile errors. If the project was only partially
  unpacked, `Assets/Emberwake/Code/Editor/CIBuild.cs` will be missing.
- The quality levels must be named `Emberwake Low`, `Emberwake Medium`,
  `Emberwake High`. They are already in `ProjectSettings/QualitySettings.asset`.

### The build fails with missing URP assets

The ZIP must contain:

```
Assets/Emberwake/Settings/Rendering/URP_Low.asset
Assets/Emberwake/Settings/Rendering/URP_Medium.asset
Assets/Emberwake/Settings/Rendering/URP_High.asset
```

If those are missing, re-upload the complete ZIP and re-run the unpack action.

### The APK installs but the screen is black

- This is usually a Vulkan driver issue. The project lists OpenGLES3 as the second
  API, so Unity should fall back.
- Update HyperOS, then retry.
- If it still fails, report the device model and the Unity log from the build.

### The quality buttons do nothing

- Confirm the overlay says `Input: Input System (New)`.
- The project sets `activeInputHandler: 1` in `ProjectSettings.asset`.
- If you changed it, set **Active Input Handling** to **Input System Package
  (New)** in a local Unity Editor and rebuild.

---

## Important limits

- The free Unity DevOps allowance is finite. A few builds are enough for Step 1;
  don't queue builds repeatedly without changing anything.
- The first IL2CPP build is the slowest. Later builds reuse the cache.
- Build Automation's UI is designed for desktop; the phone browser works but may
  be cramped. Rotate the phone to landscape for the build settings.
- This path produces a **development-signed APK**, not a Play Store release.
- This is still **Step 1**. The playable combat slice arrives after Steps 2–8.

---

## If you get stuck

Send me:

1. A screenshot of the GitHub Actions error, or the first red line.
2. A screenshot of the Unity Build Automation build log error.
3. The exact step where it stopped.

I can adjust the project or the workflow for the error. Do not delete the
repository; the build logs are the fastest way to fix it.

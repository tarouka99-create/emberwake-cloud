# Start Here — Phone-Only Cloud Build

This project is ready for **Unity Build Automation**. You do not need a PC.
You need a GitHub account and a Unity account.

**Full instructions:** [Docs/PHONE_ONLY_CLOUD_BUILD.md](Docs/PHONE_ONLY_CLOUD_BUILD.md)

## 10-step checklist

1. Create a GitHub repository named `emberwake-cloud`.
2. Upload `Emberwake_Cloud_Project.zip` to the repository root.
3. Create `.github/workflows/unpack.yml` with the workflow from this project.
4. Wait for the **Unpack Emberwake project** action to finish.
5. Confirm the repository now contains `Assets/`, `Packages/`, `ProjectSettings/`.
6. Sign in to https://cloud.unity.com and open **Development > Build Automation**.
7. Connect the GitHub repository.
8. Create an **Android** build target:
   - Unity version: **6000.3.29f1** (or closest 6000.3 LTS)
   - Build output: **APK**
   - Bundle ID: `com.yourstudio.emberwake`
   - Credentials: **Auto-generated debug keystore**
9. Advanced settings:
   - Pre-Export Method: `Emberwake.EditorTools.CIBuild.Prepare`
   - Scene: `Assets/Emberwake/Scenes/Boot.unity`
10. Build, download the APK, install it on the Poco X6 Pro.

## What you get

The **Step 1 test scene**:

- URP lighting, bloom, ACES tonemapping.
- Device/tier/FPS diagnostic overlay.
- LOW / MEDIUM / HIGH / AUTO quality buttons.
- Real ARM64 APK, Vulkan/GLES3, 60/30 FPS targets.

It is **not** the final game. Combat and the level come after Step 2.

## Important

- The first IL2CPP build takes 5–15 minutes.
- Select the auto-generated debug keystore for sideloading.
- The free Unity DevOps allowance is limited; don't spam builds.
- If a build fails, send the first red line from the log.

## Why this is necessary

Unity's Android compiler cannot run on an Android phone. Build Automation runs
Unity on a cloud machine and hands you the APK. This is the only phone-only route
to the real Unity build.

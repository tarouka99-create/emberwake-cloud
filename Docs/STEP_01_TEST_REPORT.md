# Step 1 — Device Test Report

Copy this file to `STEP_01_TEST_REPORT_<date>.md` and fill it in for each device.
Attach screenshots and a `logcat` excerpt.

## Build under test

| Field | Value |
|---|---|
| Git commit | |
| Unity version | 6000.0.___f1 |
| Build type | Development / Release |
| APK size | ___ MB |
| Build date | |
| Tester | |

## Device A — high-end

| Field | Value |
|---|---|
| Model | |
| SoC | |
| RAM | |
| Android version | |
| Display | ___ × ___ @ ___ Hz |
| Detected tier | Low / Medium / High |
| Active graphics API | Vulkan / OpenGLES3 |
| `primaryCpuAbi` | |

### Results

| ID | Check | Result | Notes |
|---|---|---|---|
| A1 | Project compiles with zero errors | Pass / Fail | |
| A2 | Validator PASS | Pass / Fail | |
| A3 | Boot scene renders, no pink | Pass / Fail | |
| A4 | Diagnostic overlay visible | Pass / Fail | |
| A5 | Low / Medium / High switch | Pass / Fail | |
| A6 | Preference survives restart | Pass / Fail | |
| A7 | 60 FPS at High, 60 s | Pass / Fail | avg ___ FPS |
| A8 | No exceptions for 5 min | Pass / Fail | |
| A9 | 10 min thermal stability | Pass / Fail | min ___ FPS |
| A10 | Memory stable | Pass / Fail | RSS ___ MB |
| A11 | Safe area / notch | Pass / Fail | |
| A12 | APK only ARM64 | Pass / Fail | |

**Screenshot:** `Boot_high_end.png`

**Logcat issues:**

```
paste first 30 lines of errors here
```

## Device B — mid-range

| Field | Value |
|---|---|
| Model | |
| SoC | |
| RAM | |
| Android version | |
| Display | ___ × ___ @ ___ Hz |
| Detected tier | Low / Medium / High |
| Active graphics API | Vulkan / OpenGLES3 |
| `primaryCpuAbi` | |

### Results

| ID | Check | Result | Notes |
|---|---|---|---|
| B1 | Project compiles with zero errors | Pass / Fail | |
| B2 | Validator PASS | Pass / Fail | |
| B3 | Boot scene renders, no pink | Pass / Fail | |
| B4 | Diagnostic overlay visible | Pass / Fail | |
| B5 | Low / Medium / High switch | Pass / Fail | |
| B6 | Preference survives restart | Pass / Fail | |
| B7 | 30 FPS at Medium, 60 s | Pass / Fail | avg ___ FPS |
| B8 | No exceptions for 5 min | Pass / Fail | |
| B9 | 10 min thermal stability | Pass / Fail | min ___ FPS |
| B10 | Memory stable | Pass / Fail | RSS ___ MB |
| B11 | Safe area / notch | Pass / Fail | |
| B12 | APK only ARM64 | Pass / Fail | |

**Screenshot:** `Boot_mid_range.png`

**Logcat issues:**

```
paste first 30 lines of errors here
```

## Sign-off

- [ ] Both devices pass every **must-pass** check.
- [ ] Tier detection matches the expected class (or the mismatch is explained).
- [ ] Frame pacing is stable, not just a high average.
- [ ] No shader errors, no Vulkan driver crash.
- [ ] APK is ARM64-only and installs cleanly.
- [ ] Step 2 is approved.

**Approved by:** ____________________  **Date:** __________

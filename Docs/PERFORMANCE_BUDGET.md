# Performance Budget — Vertical Slice

**Targets:** 60 FPS on high-end Android, 30 FPS on mid-range, 30 FPS on Low.

These budgets are guardrails, not guesses. Every step must be measured against
them on real hardware. If a feature does not fit, cut it or move it to a lower
tier; do not "optimize later" without a number.

---

## 1. Device classes

| Class | Example SoCs | Screen | Expected tier | Target |
|---|---|---|---|---|
| **High-end** | Snapdragon 8 Gen 2/3, Dimensity 9200/9300, Tensor G3, A17 Pro | 1080p–1440p | High | 60 FPS |
| **Mid-range** | Snapdragon 7+ Gen 2/3, Dimensity 8200/8300, Exynos 1480, Tensor G2 | 1080p | Medium | 30 FPS |
| **Low / fallback** | Snapdragon 6-series, Dimensity 700/900, older flagships | 720p–1080p | Low | 30 FPS |

Test at least one device from each class you intend to support. The vertical slice
must pass high-end and mid-range; Low is a safety tier, not a promise of beauty.

---

## 2. Frame budgets

### 60 FPS (16.67 ms)

| Subsystem | Budget | Notes |
|---|---|---|
| Gameplay scripts | 4.0 ms | player, combat, AI, companion |
| Physics | 2.0 ms | fixed 60 Hz, simple capsules |
| Animation | 3.0 ms | 20–30 skinned characters max |
| Rendering CPU | 3.5 ms | culling, batching, shadows |
| UI | 1.0 ms | Canvas rebuilds are the enemy |
| Audio | 0.8 ms | 32 voices |
| Margin | 2.4 ms | OS, thermal, variance |

### 30 FPS (33.33 ms)

| Subsystem | Budget | Notes |
|---|---|---|
| Gameplay scripts | 8.0 ms | |
| Physics | 3.5 ms | |
| Animation | 5.0 ms | |
| Rendering CPU | 7.0 ms | |
| UI | 2.0 ms | |
| Audio | 1.5 ms | |
| Margin | 6.3 ms | |

If a frame exceeds budget, capture a Profiler trace before changing settings. Do
not tune by feel.

---

## 3. GPU budget (high-end, 16.67 ms)

| Pass | Budget | Notes |
|---|---|---|
| Opaque geometry | 6.0 ms | includes skinning, lighting |
| Shadow maps | 2.5 ms | 2048 atlas, 4 cascades |
| Transparent / VFX | 2.0 ms | overdraw is the main risk |
| Post-processing | 2.0 ms | bloom + tonemap + color |
| UI | 1.0 ms | native resolution |
| Margin | 3.2 ms | |

At 30 FPS the GPU budget doubles, but fill rate and bandwidth do not scale
linearly. A mid-range GPU may still be fill-rate bound at 1080p; render scale is
the first lever.

---

## 4. Geometry and draw calls

| Metric | Low | Medium | High |
|---|---|---|---|
| Draw calls (opaque) | ≤ 120 | ≤ 180 | ≤ 300 |
| Draw calls (total) | ≤ 180 | ≤ 260 | ≤ 420 |
| Triangles (frame) | ≤ 800k | ≤ 1.5M | ≤ 3.0M |
| Unique materials | ≤ 60 | ≤ 90 | ≤ 120 |
| Shadow casters | ≤ 40 | ≤ 80 | ≤ 140 |
| Skinned meshes on screen | ≤ 8 | ≤ 16 | ≤ 24 |
| Particles alive | ≤ 100 | ≤ 250 | ≤ 500 |

Use the **Frame Debugger** and **Rendering Statistics** window. "Draw calls" means
SRP batches, not renderer count. If the number is high, check:

- Material instancing (one material per character, not per limb).
- Static batching for level geometry.
- GPU instancing for repeated props.
- Texture atlases for UI and props.
- LODs and occlusion culling.

---

## 5. Resolution and rendering

| Setting | Low | Medium | High |
|---|---|---|---|
| Render scale | 0.75 | 0.85 | 1.0 |
| Internal 1080p | 810p | 918p | 1080p |
| MSAA | 0 | 2x | 4x |
| HDR | Off | Off | On |
| Shadow atlas | 512 | 1024 | 2048 |
| Cascades | 1 | 2 | 4 |
| Shadow distance | 18 m | 30 m | 45 m |
| Additional lights | 0 | 2 | 4 |
| Additional shadows | Off | Off | On (hero only) |
| Depth texture | Off | Off | On |
| Volumetric fog | Off | Off | On (low density) |
| SSAO | Off | Off | Optional, half-res |
| Post-processing | Tonemap only | Tonemap + bloom + color | Tonemap + bloom + color + vignette |

Dynamic resolution is a later option. Do not enable it before the base frame time
is understood; it can hide CPU bottlenecks and make profiling confusing.

---

## 6. Memory

| Metric | Low | Medium | High |
|---|---|---|---|
| Texture memory | ≤ 300 MB | ≤ 450 MB | ≤ 700 MB |
| Mesh memory | ≤ 120 MB | ≤ 180 MB | ≤ 250 MB |
| Audio memory | ≤ 40 MB | ≤ 60 MB | ≤ 80 MB |
| Managed heap | ≤ 120 MB | ≤ 160 MB | ≤ 220 MB |
| Total RSS | ≤ 900 MB | ≤ 1.2 GB | ≤ 1.8 GB |

Rules:

- Texture streaming on; never load every texture in the level at once.
- 2K max for hero surfaces, 1K for props, 512 for set dressing.
- ASTC 6x6 for hero, 8x8 for props, 10x10 for UI backgrounds.
- No `Resources.Load` in hot paths; use direct references or Addressables.
- Pool VFX, damage numbers, audio sources and enemies.
- Avoid `Instantiate` per hit; use pooled hit VFX.
- No per-frame `GetComponent`, LINQ, `foreach` over dictionaries in combat code.
- Cache `Transform`, `Animator`, `Renderer` references at Awake.

---

## 7. Audio

| Metric | Low | Medium | High |
|---|---|---|---|
| Voices | 16 | 24 | 32 |
| Real-time effects | 8 | 16 | 24 |
| Sample rate | 48 kHz | 48 kHz | 48 kHz |
| Music format | Vorbis | Vorbis | Vorbis |
| SFX format | ADPCM/PCM | ADPCM/PCM | ADPCM/PCM |

- Wind/ambience loops must be seamless and loop-point checked.
- Duck music under dialogue and boss tells.
- Do not use 5.1; stereo only for the slice.
- Compress long ambience; keep short combat SFX uncompressed for latency.

---

## 8. Load and startup

| Metric | Target |
|---|---|
| Cold start to first frame | ≤ 8 s mid-range, ≤ 5 s high-end |
| Level load (Boot → gameplay) | ≤ 6 s mid-range |
| Shader warm-up | ≤ 2 s, hidden behind a loading screen |
| GC allocation at startup | ≤ 2 MB |
| First-combat hitch | none over 100 ms |

Shader variants are a common Android hitch. Use a shader variant collection or a
warm-up scene in Step 9. Do not rely on "it only hitches once".

---

## 9. Thermal and battery

- Run a 20-minute soak test: 10 minutes idle, 10 minutes combat.
- Log FPS and device temperature every 30 seconds.
- Pass: no more than 15% FPS drop from the start of the combat segment on
  high-end; no more than 20% on mid-range.
- Fail: thermal throttling below 45 FPS (high) / 24 FPS (mid) after 10 minutes.
- Keep the screen at a fixed brightness for comparisons.
- Do not test on a charging phone; charging heat distorts results.

---

## 10. APK size

| Item | Target |
|---|---|
| Development APK | ≤ 120 MB |
| Release APK | ≤ 300 MB |
| Base APK (store) | ≤ 200 MB; use asset packs beyond that |
| Texture data | ≤ 60% of APK |
| Audio data | ≤ 20% of APK |

The vertical slice should fit well under 300 MB. If it does not, audit textures
first: 4K textures and uncompressed audio are the usual culprits.

---

## 11. Profiling toolkit

| Tool | Use |
|---|---|
| **Unity Profiler** | CPU/GPU timeline, GC, rendering |
| **Profile Analyzer** | compare two captures, find regressions |
| **Frame Debugger** | draw call order, overdraw, pass cost |
| **Rendering Statistics** | triangles, batches, shadow casters |
| **Memory Profiler** | texture/mesh/audio breakdown |
| **Android GPU Inspector** | GPU counters on supported devices |
| **Arm Performance Studio** | Mali GPU counters |
| **RenderDoc** | frame capture on Android (Vulkan) |
| **adb dumpsys gfxinfo** | frame timing histogram |
| **adb dumpsys meminfo** | RSS and graphics memory |

Commands:

```bash
adb shell dumpsys gfxinfo com.yourstudio.emberwake framestats
adb shell dumpsys meminfo com.yourstudio.emberwake
adb shell dumpsys thermalservice
```

---

## 12. Optimization order (when a frame is over budget)

1. **Measure.** Capture a 10-second trace in the actual combat encounter.
2. **Render scale.** Drop 0.1; measure again. This is the biggest mobile lever.
3. **Overdraw.** Find transparent VFX, fog cards and UI layers; reduce.
4. **Shadows.** Reduce distance, cascades or atlas before reducing character
   quality.
5. **Draw calls.** Batch, instance, atlas, merge materials.
6. **Texture size/compression.** 4K → 2K, ASTC 4x4 → 6x6/8x8.
7. **Post-processing.** Bloom resolution, SSAO off, vignette off.
8. **Geometry.** LOD bias, cull distance, triangle count.
9. **CPU.** Profile gameplay, physics, animation; pool and cache.
10. **Only then** consider cutting content.

Never optimize by lowering the internal resolution so far that the game looks
soft. A stable 30 FPS at a clean 0.85 render scale beats a blurry 60.

---

## 13. Per-step performance gates

| Step | Gate |
|---|---|
| 1 | Empty Boot scene: 60 FPS high / 30 mid; no GC spikes |
| 2 | Player + camera in greybox: 60/30; camera collision no alloc |
| 3 | 1v3 combat: 60/30; hit VFX pooled |
| 4 | Chain throw/recall: 60/30; no per-frame line renderer alloc |
| 5 | Companion + 3 enemies: 60/30; NavMesh cost within budget |
| 6 | Boss phase 3 + adds: 60/30; no more than 24 skinned meshes |
| 7 | Full level with baked lighting: 60/30; draw calls within table |
| 8 | HUD + menus: 60/30; no Canvas rebuild every frame |
| 9 | Final soak: 20 minutes, thermal pass, APK size pass |
| 10 | Device matrix sign-off |

If a gate fails, stop and fix it before adding the next feature. Performance debt
compounds faster than content debt.

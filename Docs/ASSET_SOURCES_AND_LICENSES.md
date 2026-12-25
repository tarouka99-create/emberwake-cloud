# Free / Properly Licensed Assets and Tools

**Rule:** *Emberwake* ships only original characters, story, weapons, level art,
UI art and music. Third-party material is limited to raw ingredients — CC0
textures, HDRIs, ambient sound effects and OFL fonts — and every item must be
logged in `Docs/ASSET_LEDGER.csv`.

This page is a sourcing guide, not a licence. Always open the source page and keep
a copy of the licence text with the asset. Licences can change; verify before you
ship.

---

## 1. Safe CC0 sources (textures, HDRIs, materials)

| Source | What to use | Licence | Link |
|---|---|---|---|
| **Poly Haven** | PBR textures, HDRIs, some models | **CC0 1.0** | https://polyhaven.com/license |
| **ambientCG** | PBR materials, ground/rock/snow/ice | **CC0 1.0** | https://ambientcg.com/license |
| **Freesound** (CC0 filter only) | Wind, ice cracks, metal impacts, cloth, footsteps | **CC0 1.0** per sound; filter by licence | https://freesound.org/help/faq/ |
| **VSCO 2 Community Edition** | Orchestral sample library for an original score | **CC0 1.0** | https://versilian-studios.com/vsco-community/ |
| **Google Fonts** | UI typefaces | **SIL Open Font License 1.1** (per font) | https://fonts.google.com/ |

### Suggested texture set for the Stillreach

| Material | Search terms | Notes |
|---|---|---|
| Basalt | `basalt`, `dark rock`, `volcanic` | tile 2–3 m; dark, low albedo |
| Snow | `snow`, `snow field`, `powder` | avoid pure white; use 0.75–0.85 albedo |
| Ice | `ice`, `glacier`, `frozen lake` | pair with a custom shader for depth/refraction |
| Frozen wood | `old wood`, `driftwood`, `bark` | grey, desaturated |
| Wool | `wool`, `cloth`, `linen` | high roughness, dirty hem |
| Iron | `rusted metal`, `wrought iron` | roughness variation, edge wear |
| Bronze | `bronze`, `patina`, `copper` | green-black patina, polished edges |
| Bone | `bone`, `ivory`, `antler` | warm, cracked |

Import settings for these:

- **Texture Type:** Default (albedo/normal/mask) or Single.
- **sRGB:** on for albedo, off for normal/mask/roughness/metalness.
- **Compression:** ASTC 6x6 for 2K hero surfaces; ASTC 8x8 for 1K props.
- **Max Size:** 2048 high, 1024 medium, 512 low; override per texture.
- **Mip Maps:** on; **Streaming:** on for large sets.
- **Aniso Level:** 2–4 on ground; 1 elsewhere.
- **Generate Physical Material:** optional; do not rely on it for final look.

Do not download a 8K texture and leave it at 8K. On mobile, 2K is already a hero
asset.

---

## 2. Tools for original art, audio and code

These are free and their licences allow commercial use of the **output**. The tool
licence does not automatically clear third-party content you import into it.

| Tool | Use | Licence | Link |
|---|---|---|---|
| **Blender** | original characters, weapons, environment, animation | GPL (output is yours) | https://www.blender.org/about/license/ |
| **Krita** | original concept art, texture painting, UI art | GPLv3 | https://krita.org/en/about/license/ |
| **Material Maker** | procedural PBR materials | MIT | https://github.com/RodZill4/material-maker |
| **Inkscape** | original UI icons, Cinder-script glyphs, logo | GPL | https://inkscape.org/ |
| **GIMP** | texture cleanup, compositing | GPL | https://www.gimp.org/ |
| **Audacity** | SFX editing, field-recording cleanup | GPLv2 | https://www.audacityteam.org/ |
| **LMMS** | original music production | GPL | https://lmms.io/ |
| **MuseScore** | original score notation and MIDI | GPLv3 | https://musescore.org/ |
| **Unity** packages | URP, Input System, Cinemachine, AI Navigation, Animation Rigging, VFX Graph | Unity Companion / free | https://unity.com/ |

### Original asset pipeline (recommended)

1. **Concept:** Krita/Inkscape. Keep layered source files.
2. **Model:** Blender. Metric scale, 1 unit = 1 m. Apply transforms. Origin at feet.
3. **Sculpt/detail:** Blender multires or a high-poly bake to a game mesh.
4. **UVs:** non-overlapping, 0–1, texel density consistent (e.g. 512 px/m for
   characters, 256 px/m for props).
5. **Textures:** Material Maker or Krita. Export albedo, normal, roughness,
   metalness, AO. Pack ORM if using a custom shader.
6. **Rig:** Blender armature, humanoid-compatible for Unity. 4 skin weights max.
7. **Animation:** Blender NLA or Unity Timeline. Bake at 30 or 60 fps; root motion
   on a separate track.
8. **Import:** FBX 2020 or glTF 2.0; Unity import settings per asset type.
9. **LODs:** Blender decimate or hand-model 3 levels; name `_LOD0/_LOD1/_LOD2`.
10. **Collision:** separate low-poly meshes, never the render mesh.

Keep `.blend`, `.kra`, `.wav`, `.mid` and export scripts in version control (LFS).

---

## 3. What to avoid (and why)

| Asset | Why not |
|---|---|
| **Mixamo characters/animations** | Not original; licence/chain-of-title complications for a commercial game. Use only as a temporary internal reference if you must, never ship. |
| **Sketchfab "free" models** | Licences vary (CC-BY, CC-BY-NC, personal-use only). NC and personal-use assets cannot ship commercially. |
| **Quixel Megascans / Fab free packs** | Many are licensed for Unreal Engine only. Do not assume they are usable in Unity. |
| **Unity Asset Store characters, weapons, music** | Usually not original and often per-seat/single-title licensed. Use only tools, and read the EULA. |
| **OpenGameArt / FreeSound "CC-BY"** | Allowed with attribution, but adds legal surface. Prefer CC0 for the slice. |
| **Library/trailer music** | Not original. Commission or compose the score. |
| **AI-generated art** | Copyright status is unsettled in many jurisdictions. Avoid for the vertical slice unless the team adopts a written policy. |
| **Rune fonts / Elder Futhark** | Use the original Cinder-script instead. |

If you need a placeholder, use Unity primitives or a solid-colour material. A
greybox is honest; a stolen asset is not.

---

## 4. Attribution and ledger

Even CC0 does not require attribution, but a ledger is still essential for
provenance, re-downloads and publishing. Use `Docs/ASSET_LEDGER.csv`:

```csv
asset,author,source_url,license,license_url,date_downloaded,used_in,modified
```

Example rows (replace with real data):

```csv
Rock 07,Poly Haven,https://polyhaven.com/a/rock_07,CC0,https://polyhaven.com/license,2026-12-25,Level/Cliffs,resized 2K, hue shifted
Wind Loop A,Freesound user 12345,https://freesound.org/s/000000,CC0,https://creativecommons.org/publicdomain/zero/1.0/,2026-12-25,Ambience,trimmed and layered
```

For OFL fonts, ship the `OFL.txt` next to the font in `Assets/Emberwake/ThirdParty/Fonts/`
and add the font name to `Docs/THIRD_PARTY_NOTICES.md` (create it when the first
font is added).

---

## 5. Unity-specific free packages

| Package | Use in Emberwake | Notes |
|---|---|---|
| **Universal RP** | render pipeline | template |
| **Input System** | touch + gamepad | required |
| **Cinemachine** | over-the-shoulder camera, lock-on | 3.x |
| **AI Navigation** | NavMesh for companion/enemies | 2.x |
| **Animation Rigging** | procedural grips, look-at, chain aim | add in Step 4/5 |
| **VFX Graph** | ember, frost, chain sparks | add when VFX start |
| **Test Framework** | EditMode/PlayMode tests | template |
| **Addressables** | large level streaming | skip for the slice |
| **Unity Cloud Diagnostics** | crash reporting | optional, free tier |

---

## 6. Licence hygiene checklist

- [ ] Every third-party asset has a row in `ASSET_LEDGER.csv`.
- [ ] The licence allows commercial use and modification.
- [ ] The licence text/URL is saved locally (not just bookmarked).
- [ ] No NC, personal-use, or "editorial only" assets.
- [ ] Font licences are shipped with the build.
- [ ] Music and sound are original or CC0 with a logged source.
- [ ] Character/weapon/story assets are original and have source files.
- [ ] A lawyer or publisher review is scheduled before store submission.

This is not legal advice. For a commercial release, have a lawyer review the
ledger and the final build's notices.

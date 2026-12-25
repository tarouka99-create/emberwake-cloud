# ThirdParty

Only fully cleared third-party assets belong here.

Rules:

- Add one row per asset to `Docs/ASSET_LEDGER.csv`.
- Prefer CC0 for textures, HDRIs, ambient SFX and fonts (OFL).
- No characters, weapons, story, music or UI art from third parties.
- Keep the licence text next to the asset.
- Never commit an asset whose licence you cannot prove.

Suggested layout:

```
ThirdParty/
├─ Fonts/
│  ├─ <FontName>-OFL.txt
│  └─ <FontName>.ttf
├─ Textures/
├─ Audio/
└─ NOTICES.md
```

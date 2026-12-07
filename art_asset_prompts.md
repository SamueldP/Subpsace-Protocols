# Subspace Protocols — Focused Missing Art Prompt Manifest (Build 7B)

> **Scope Summary:** Covers **only** static illustrations and room backdrops currently missing from the live Build 7B game (**19 slots total**: **16 Tier 1 core slots** + **3 Tier 2 optional desk polish slots**).  
> **Runtime Status Breakdown:** **6** `LIVE-WIRED (Drop PNG in now)` slots (`POST-01`–`POST-06`, pre-wired via `data/lift_posters.json` + `AssetManager.TryGetTexture` inside `UI/CageLiftScreen.cs`) vs. **13** `NEEDS CODE HOOK (Wire later)` slots.

### Excluded Assets (Already Present on Disk or Drawn Procedurally)
- **Already in `assets/images/` (Excluded):** `app_icon.png` / `.ico` / `.jpg`, `ui/main_menu_banner.png`, `intro/card_01.png`–`card_04.png` (and Intro Card 5 intentionally uses code-drawn solid void `#0f1319`).
- **Procedurally Generated in Code (Excluded):** All ships and hull silhouettes (`Procedural/ShipRendererV2.cs`, `ShipRenderer.cs`), all random and scripted character/species portraits (`Procedural/PortraitRenderer.cs`), the Deck 4 Cage Lift hoistway, wire mesh, sliding gate, and passing shaft landings (`UI/CageLiftScreen.cs`), the `286x52` Pocket Memo LCD schematics (`BOOK-01`–`BOOK-14` in `UI/FieldBooklet.cs`), `16x16` cargo icons, `32x32` valid/forged wafer seals, and individual small desk buttons/bezels.

---

## 1. Palette & Downscale Quick Reference

> Use this table **only for manual post-processing** after downscaling with **Nearest-Neighbor** (never Bicubic or Bilinear) onto the integer target grid. Zero hex codes or pixel numbers appear inside any copy-paste prompt below.

| Role | Hex Code(s) | Usage |
| :--- | :--- | :--- |
| **Outline Void / Deep Space** | `#080b10` / `#0f1319` | Hard outer outlines, unlit booth voids, starfields |
| **Brown Dwarf Glow (Deep / Rim)** | `#3b1518` / `#7a2b26` | Dim infrared rust-crimson haze and rim reflections |
| **Weathered Gunmetal (Mid / Edge)** | `#262d36` / `#434e5c` | Bulkheads, riveted desk plates, armored bezels |
| **Oxidized Bronze (Shadow / Worn)** | `#5c3a21` / `#8c5832` | Heavy trim, hatch framing, industrial housings |
| **CRT Sodium Amber (Primary / Dim)** | `#ffb84d` / `#b45309` | Terminals, corridor lamps, utility notices |
| **Clearance Teal** | `#2dd4bf` | Union thrusters, terminal glow, dock readouts |
| **Alert Crimson** | `#dc2626` | Security strobes, warning stripes, martial emblems |
| **Brengop Mustard Yellow / Brass** | `#968826`, `#bdb040` / `#8a6d33` | Consortium uniforms, posters, ledger slats |
| **Kordani Cold Blue-Green / Slate** | `#0f4c5c`, `#2e8b8f` / `#1e293b` | KDF armor, cruisers, monochrome security prints |
| **Quarantine Emerald Green** | `#22c55e` | Bio-quarantine seals and clearance stamps |

### Shared Style Suffix (Append to Prompts if Tweaking Individually)
> gritty classic nineties DOS VGA LucasArts industrial sci-fi pixel art, bleak border customs bureaucracy meets aging bolted orbital utility machinery, muted gunmetal grey steel, oxidized bronze, dim infrared rust-crimson brown dwarf glow, warm sodium-amber lamp light, and sparse muted teal accents, harsh overhead industrial lighting, structured ordered pixel dithering, crisp single-pixel dark outlines, zero anti-aliasing, zero smooth airbrush gradients, zero glossy modern neon.

### Universal Negative Prompt
> anti-aliasing, smooth blur, mixed pixel sizes, mixels, smooth painterly gradients, lens flare, outer neon bloom glow, bright modern cyberpunk pink and cyan lights, photorealism, soft drop shadows, gibberish text, readable words, watermarks, Star Trek Federation delta logos.

---

## 2. Focused Checklist Table

| ID | Asset Name | Runtime Status | Target Size | Gen Aspect Ratio | Drop-In Path | Done |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `POST-01` | Lift Poster — Torn Far-Line Welcome (`ftc_torn`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_01_ftc_torn.png` | [ ] |
| `POST-02` | Lift Poster — Brengop Productivity Quota (`bmc_productivity`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_02_bmc_productivity.png` | [ ] |
| `POST-03` | Lift Poster — Brown Dwarf Solar Flare Advisory (`rift_flare`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_03_rift_flare.png` | [ ] |
| `POST-04` | Lift Poster — KDF Chute Treason Warning (`kdf_chute_warning`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_04_kdf_chute_warning.png` | [ ] |
| `POST-05` | Lift Poster — Stoker Brownout Notice (`stoker_brownout`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_05_stoker_brownout.png` | [ ] |
| `POST-06` | Lift Poster — Kordani Security Directive (`kdf_security`) | `LIVE-WIRED (Drop PNG in now)` | `272x368` (`136x184` @ `2x`) | `3:4` | `assets/images/posters/poster_06_kdf_security.png` | [ ] |
| `END-01` | Ending Path A — The Extraction (`PathA_AcrossTheLine`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/path_a_across_the_line.png` | [ ] |
| `END-02` | Ending Path B — The Iron Collar (`PathB_TheKordaniCoup`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/path_b_the_kordani_coup.png` | [ ] |
| `END-03` | Ending Path C — The Buyout (`PathC_TheBuyout`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/path_c_the_buyout.png` | [ ] |
| `END-04` | Ending Path D — The Hollow Gate (`PathD_TheQuietReturn`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/path_d_the_quiet_return.png` | [ ] |
| `END-05` | Ending Path E — Out into the Dark (`PathE_OutIntoTheDark`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/path_e_out_into_the_dark.png` | [ ] |
| `END-06` | Standard Contract Completion (`Ending_StandardContractRenewal`) | `NEEDS CODE HOOK (Wire later)` | `688x384` (`344x192` @ `2x`) | `16:9` | `assets/images/endings/ending_standard_contract_renewal.png` | [ ] |
| `END-07` | Failure Ending — Security Detainment (`Fail_SecurityDetainment`) | `NEEDS CODE HOOK (Wire later)` | `640x320` (`320x160` @ `2x`) | `16:9` | `assets/images/endings/fail_security_detainment.png` | [ ] |
| `END-08` | Failure Ending — Debt Foreclosure (`Fail_DebtForeclosure`) | `NEEDS CODE HOOK (Wire later)` | `640x320` (`320x160` @ `2x`) | `16:9` | `assets/images/endings/fail_debt_foreclosure.png` | [ ] |
| `ENV-01` | Officer Quarters Backdrop — Morning (Left-Sun) | `NEEDS CODE HOOK (Wire later)` | `1280x720` (`640x360` @ `2x`) | `16:9` | `assets/images/locations/quarters_morning.png` | [ ] |
| `ENV-02` | Officer Quarters Backdrop — Evening (Right-Sun) | `NEEDS CODE HOOK (Wire later)` | `1280x720` (`640x360` @ `2x`) | `16:9` | `assets/images/locations/quarters_evening.png` | [ ] |
| `OPT-01` | *(Optional Tier 2)* Booth 04 Full Console & Desk Surface | `NEEDS CODE HOOK (Wire later)` | `1280x720` (`640x360` @ `2x`) | `16:9` | `assets/images/locations/desk_surface_locked.png` | [ ] |
| `OPT-02` | *(Optional Tier 2)* Clearance `"CLEARED TO DOCK"` Stamp | `NEEDS CODE HOOK (Wire later)` | `156x50` (`78x25` @ `2x`) | `16:9` | `assets/images/seals/stamp_cleared_to_dock.png` | [ ] |
| `OPT-03` | *(Optional Tier 2)* Charred `"CRYSTAL BURNT"` Mission Slate | `NEEDS CODE HOOK (Wire later)` | `160x188` (`80x94` @ `2x`) | `3:4` | `assets/images/desk/slate_crystal_burnt.png` | [ ] |

---

## 3. Tier 1 — Priority Missing Illustrations & Backdrops (16 Slots)

### Deck 4 Cage Lift Posters (6 Slots)

> **Wiring Note:** `data/lift_posters.json` registers all 6 paths under `assetKey`, and `UI/CageLiftScreen.cs` already calls `AssetManager.TryGetTexture(...)` with strict point filtering for wall view, Day 12+ layered over-paste, and zoomed modal inspection. Generate fully opaque vertical `3:4` illustrations (`272x368`, i.e., `136x184` @ `2x`) with **zero baked words or numbers**—headlines, body copy, footers, and the diagonal tear cutout on `POST-01` are rendered live in code.

### [POST-01] Lift Poster 01 — Torn Far-Line Welcome (`ftc_torn`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: ftc_torn` in `data/lift_posters.json`, rendered on the left cage bulkhead (`Days 1–28`, peekable underneath `POST-04` on `Days 12–28`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_01_ftc_torn.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` illustration (code automatically stamps the jagged diagonal tear across the lower-right corner). Keep upper-left shuttle & arch iconography bold so exposed corners remain recognizable beneath `POST-04`. Zero baked text.
- **Prompt:**
  > Tall vertical weathered vintage corporate transit poster illustration without any words, faded mid-century orbital spaceport enamel lithograph in worn bone-cream and faded navy steel showing a cheerful retro orbital gate arch and streamlined passenger shuttle, heavily defaced by wide gouged putty-scraper scratches, deep rust streaks, worn paper creases, and a blank unlabelled mustard-yellow inventory lease sticker slapped crookedly near the lower corner, gritty classic nineties DOS VGA pixel art, structured ordered pixel dithering, crisp single-pixel dark outlines, zero anti-aliasing.
- **Negative Prompt:**
  > clean brand-new poster, readable company names, numbers, pre-cut transparent background, modern neon shine, smooth gradients, mixels.

### [POST-02] Lift Poster 02 — Brengop Productivity Quota (`bmc_productivity`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: bmc_productivity` in `data/lift_posters.json`, right bulkhead (`Days 1–6`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_02_bmc_productivity.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` illustration. Keep completely free of baked headlines or fine print (`"IDLE LANES ARE UNCOLLECTED SCRIP."` renders beside it in the inspection modal).
- **Prompt:**
  > Tall vertical industrial propaganda poster illustration without any words, bold blocky woodcut lithograph print style in sickly mustard yellow, tarnished brass, rust brown, weathered warm parchment, and dark slate grey, stark centered visual composition showing a heavy mechanical freight tariff balance scale loaded with stacked metal bullion ingots above an open orbital docking lane barrier, subtle paper scuff wear and tiny corner tape details, gritty classic nineties DOS VGA LucasArts industrial sci-fi pixel art, structured ordered pixel dithering, crisp single-pixel dark outlines, zero anti-aliasing.
- **Negative Prompt:**
  > readable words, small paragraph text, numbers, modern photography, glowing neon lights, blurry gradients, mixels.

### [POST-03] Lift Poster 03 — Brown Dwarf Solar Flare Advisory (`rift_flare`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: rift_flare` in `data/lift_posters.json`, right bulkhead (`Days 7–13`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_03_rift_flare.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` technical magnetic hazard placard reflecting outer-rim Brown Dwarf comm interference (no Rift-entity horror clichés, zero baked text).
- **Prompt:**
  > Tall vertical industrial space-weather hazard poster illustration without any words or numbers, gritty screenprint palette in deep space charcoal, rust crimson, burnt orange, and warm sodium amber, stark graphic showing a giant dim infrared brown dwarf horizon erupting with jagged magnetic flare loops sweeping past an orbital navigation relay buoy with disrupted signal waves inside a heavy caution border, subtle paper grime dithering, classic nineties DOS VGA LucasArts industrial sci-fi pixel art, crisp single-pixel dark outlines, zero anti-aliasing.
- **Negative Prompt:**
  > bright yellow daytime sun, alien monsters, readable words, numbers, neon pink bloom, smooth gradients, mixels.

### [POST-04] Lift Poster 04 — KDF Internal Affairs Chute Warning (`kdf_chute_warning`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: kdf_chute_warning` in `data/lift_posters.json`, over-pasted on the left cage bulkhead (`Days 12–28`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_04_kdf_chute_warning.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` security tribunal placard (rendered slightly offset atop `POST-01` in code). Zero baked text.
- **Prompt:**
  > Tall vertical austere internal security warning poster illustration without any text or numbers, high-contrast propaganda print in alert crimson red, heavy gunmetal charcoal, obsidian black, and aged bone off-white, stark geometric security surveillance aperture hovering above a slashed-out rectangular data slate and severed maintenance conduit icon framed top and bottom by sharp red-and-black hazard chevrons, flat tonal planes with structured ordered pixel dithering, gritty classic nineties DOS VGA pixel art, hard pixel outlines.
- **Negative Prompt:**
  > readable warning text, cartoon skulls, modern glowing HUD holograms, bright neon colors, soft blur, mixels.

### [POST-05] Lift Poster 05 — Stoker Brownout Maintenance (`stoker_brownout`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: stoker_brownout` in `data/lift_posters.json`, right bulkhead (`Days 14–19`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_05_stoker_brownout.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` electrical hazard placard. Zero baked numbers or text.
- **Prompt:**
  > Tall vertical industrial electrical engineering safety poster illustration without any numbers or text, gritty screenprint style in warm sodium-amber, oxidized rust-brown, crimson overload red, and charcoal steel, bold utilitarian schematic graphic of an analog dial gauge with its needle pinned hard into a red danger arc beside a stark high-voltage lightning bolt symbol and bolted power conduits inside top and bottom caution stripes, subtle oil grime dithering, classic nineties DOS VGA pixel art, crisp dark outlines.
- **Negative Prompt:**
  > cartoon mascot, cyberpunk wireframe grid, readable numbers or words, glowing neon bloom, blur, mixels.

### [POST-06] Lift Poster 06 — Kordani Security Directive (`kdf_security`)
- **Runtime Status:** `LIVE-WIRED (Drop PNG in now)` — `id: kdf_security` in `data/lift_posters.json`, right bulkhead (`Days 20–28`).
- **Drop-In Path & Target Size:** `assets/images/posters/poster_06_kdf_security.png` | Target `272x368` (`136x184` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Fully opaque `3:4` military security graphic print. Zero baked text.
- **Prompt:**
  > Tall vertical military security poster illustration without any text or letters, stern Constructivist print palette in cold sea-teal, slate grey, aged bone white, charcoal black, and alert crimson stripes, bold geometric winged alien raptor crest clamping a heavy iron customs padlock over a silhouetted freighter hull crossed by red security chevrons, stark flat color planes with structured ordered pixel dithering, gritty classic nineties DOS VGA pixel art, crisp single-pixel dark outlines, zero smooth shading.
- **Negative Prompt:**
  > readable words, slogans, smiling mascot, cartoon weapons, neon glow, soft airbrush blur, mixels.

---

### Campaign & Failure Ending Illustrations (8 Slots)

> **Verified Ending Inventory:** Matches all **6** Day-28 campaign outcomes returned by `EconomyEngine.EvaluateCampaignEnding` (`Simulation/EconomyEngine.cs`) plus both active early failure endings in `QuartersScreen.DrawFailureEndingScreen` (`UI/QuartersScreen.cs`). Framed at `688x384` (Endings A–E + Standard) or `640x320` (Failures) so modal title, narrative summary, and return button render cleanly outside the art box.

### [END-01] Ending Path A — The Extraction (`PathA_AcrossTheLine`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "PathA_AcrossTheLine"`)
- **Drop-In Path & Target Size:** `assets/images/endings/path_a_across_the_line.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque widescreen scene inside `DrawCampaignEndingScreen` modal `(200, 110, 880, 490)` (re-layout modal above/beside text summary cleanly when wiring). Keep entire frame free of captions or UI borders.
- **Prompt:**
  > Wide horizontal widescreen pixel art space departure vista seen from astern, a battered weathered off-white and rust-streaked civilian tramp freighter slipping steadily away into dark open star-dotted deep space with soft muted teal thruster plumes burning cleanly, while an aging bolted gunmetal multi-ring orbital customs station and a dim infrared rust-crimson brown dwarf star shrink smaller far behind in the lower distance, moody structured ordered pixel dithering, gritty classic nineties DOS VGA LucasArts industrial sci-fi pixel art, crisp single-pixel dark outlines.
- **Negative Prompt:**
  > giant explosions, bright cheerful white sun, Star Trek Enterprise silhouette, baked text subtitles, UI frame, lens flare, anti-aliasing, mixels.

### [END-02] Ending Path B — The Iron Collar (`PathB_TheKordaniCoup`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "PathB_TheKordaniCoup"`)
- **Drop-In Path & Target Size:** `assets/images/endings/path_b_the_kordani_coup.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `688x384` illustration. Zero baked text or HUD elements.
- **Prompt:**
  > Wide horizontal widescreen pixel art interior vista looking down from a cold steel upper command gallery aboard an orbital checkpoint station: in the left shadow stands a lone dark-uniformed port overseer silhouetted from behind against armored observation glass; below through the glass lies an empty curfew-locked industrial concourse patrolled by armored cold blue-green reptilian security troopers under harsh red alarm strip lights, while angular dark Kordani naval warships hover outside against a dim rust-crimson brown dwarf glow, ordered pixel dithering, gritty classic nineties DOS VGA sci-fi pixel art.
- **Negative Prompt:**
  > celebratory crowd, bright heroic sunlight, neon purple lights, readable screen text, anti-aliasing, blur, mixels.

### [END-03] Ending Path C — The Buyout (`PathC_TheBuyout`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "PathC_TheBuyout"`)
- **Drop-In Path & Target Size:** `assets/images/endings/path_c_the_buyout.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `688x384` illustration highlighting Zenith burgundy/pearl/gold interior luxury contrasting the fading utilitarian station outside. Zero baked text on table tablet.
- **Prompt:**
  > Wide horizontal widescreen pixel art scene inside the quiet upper observation lounge of a sleek luxury interstellar liner finished in deep burgundy paneling, pearl white bulkheads, and brushed gold trim, pulling smoothly away from an aging orbital customs gate: in the foreground rests a clean glass cocktail table bearing a blank mustard-brass commercial ledger tablet and an untouched glass, while through the wide curved panoramic window the cramped rust-lit orbital station and dim crimson brown dwarf shrink calmly into deep space, structured ordered pixel dithering, gritty nineties DOS VGA pixel art.
- **Negative Prompt:**
  > champagne party crowds, legible text on tablet, glossy modern photoreal reflections, rainbow lens flare, blur, mixels.

### [END-04] Ending Path D — The Hollow Gate (`PathD_TheQuietReturn`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "PathD_TheQuietReturn"` — covers both quiet survival and silent Rift takeover flavor lines cleanly)
- **Drop-In Path & Target Size:** `assets/images/endings/path_d_the_quiet_return.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `688x384` atmospheric scene. Zero baked text or horror exaggeration.
- **Prompt:**
  > Wide horizontal widescreen pixel art interior scene inside an eerie powered-down orbital customs booth during final watch turnover, illuminated solely by dim crimson brown dwarf light filtering through the armored observation window: dead dark monitors and a closed blank paper logbook sit untouched across the empty gunmetal console, while behind the frosted glass corridor doorway stand two tall quiet silhouettes in crisp command coats with strangely blank smooth pale-tan faces waiting to assume control, heavy shadow ordered dithering, gritty classic nineties DOS VGA sci-fi pixel art.
- **Negative Prompt:**
  > monster fangs, gore, glowing evil red eyes, bright office lighting, baked captions, soft blur, mixels.

### [END-05] Ending Path E — Out into the Dark (`PathE_OutIntoTheDark`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "PathE_OutIntoTheDark"`)
- **Drop-In Path & Target Size:** `assets/images/endings/path_e_out_into_the_dark.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `688x384` spartan cabin departure scene. Zero baked text.
- **Prompt:**
  > Wide horizontal widescreen pixel art interior view inside a tight spartan tramp-freighter sleeper berth built from worn slate steel and rusted metal bulkheads: a narrow bolted metal bunk with rolled blanket on one side, a heavy worn utility jacket hanging on a bulkhead peg under a solitary dim sodium-amber wall sconce, and a small thick-riveted circular porthole framing only empty black void with a tiny dying red ember point of the brown dwarf star left far behind, quiet stoic mood, structured ordered dithering, gritty classic nineties DOS VGA pixel art.
- **Negative Prompt:**
  > bright sunny stars, luxury cabin decor, giant sci-fi hologram screens, text overlays, soft brush blur, mixels.

### [END-06] Standard Contract Completion (`Ending_StandardContractRenewal`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawCampaignEndingScreen`, `EndingId == "Ending_StandardContractRenewal"`)
- **Drop-In Path & Target Size:** `assets/images/endings/ending_standard_contract_renewal.png` | Target `688x384` (`344x192` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `688x384` exhausted cyclical booth scene matching the booth's dark slate + sodium amber + red dwarf palette. Zero baked text.
- **Prompt:**
  > Wide horizontal widescreen pixel art scene inside a cramped customs booth at drab morning watch reset: dim overhead sodium-amber tubes illuminate the worn dark gunmetal console, empty bolted swivel chair, and dead oxidized bronze scanner bays, with an unlabelled mustard-yellow Consortium contract renewal tablet sitting neatly beside an empty data dock under the exact same unchanging dim crimson brown dwarf horizon framing the armored glass viewport, exhausting bureaucratic atmosphere, structured ordered dithering, gritty nineties DOS VGA pixel art.
- **Negative Prompt:**
  > celebratory banners, clean bright white desk, people standing around, readable contract text, blur, mixels.

### [END-07] Failure Ending — Security Detainment (`Fail_SecurityDetainment`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawFailureEndingScreen`, `EndingFlags["Fail_SecurityDetainment"]`)
- **Drop-In Path & Target Size:** `assets/images/endings/fail_security_detainment.png` | Target `640x320` (`320x160` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque horizontal still inside `DrawFailureEndingScreen` modal `(280, 140, 720, 440)`. Zero baked alert text or sirens with words.
- **Prompt:**
  > Wide horizontal pixel art middle-of-the-night raid scene inside cramped gunmetal officer quarters: the left airlock bulkhead door stands forced wide open under harsh flashing crimson alert lights, two armored cold blue-green reptilian security troopers shine heavy amber hand lamps across a pried-open metal floor ventilation grate beside an empty terminal desk and seized matte-black data slates scattered on the metal deck, stark dramatic deep shadows, ordered pixel dithering, gritty classic nineties DOS VGA pixel art.
- **Negative Prompt:**
  > muzzle flashes, blood splatter, readable alert text, bright daylight, soft gradient blur, mixels.

### [END-08] Failure Ending — Debt Foreclosure (`Fail_DebtForeclosure`)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawFailureEndingScreen`, `EndingFlags["Fail_DebtForeclosure"]`)
- **Drop-In Path & Target Size:** `assets/images/endings/fail_debt_foreclosure.png` | Target `640x320` (`320x160` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque horizontal still inside `DrawFailureEndingScreen` modal `(280, 140, 720, 440)`. Zero baked words or numbers on the badge/counter.
- **Prompt:**
  > Wide horizontal pixel art foreclosure intake scene deep inside an orbital station reactor deck: in the immediate foreground rest a stripped battered metal officer lapel badge and an unplugged terminal access key atop a stained dull mustard-ochre bursar intake counter, framed behind heavy steel security grating overlooking hazy sodium-amber lower reactor catwalks, steam vents, and cramped bolted bunks far below in heavy gunmetal shadow, structured ordered dithering, gritty nineties DOS VGA pixel art.
- **Negative Prompt:**
  > readable words on badge, smiling clerk, futuristic neon holograms, bright sunlight, soft blur, mixels.

---

### Station Room Backdrops (2 Slots)

### [ENV-01] Officer Quarters Backdrop — Morning (Left-Sun)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawRoomInterior` when `QuartersPhase == Morning`)
- **Drop-In Path & Target Size:** `assets/images/locations/quarters_morning.png` | Target `1280x720` (`640x360` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Fully opaque `1280x720` room scene with subtle 1-point wall perspective (`back wall x=160..1120, y=48..544`; floor `y=544..720`). Respect exact `UI/QuartersScreen.cs` interactive hitboxes & overlays so furniture lines up beneath code tooltips and indicators:
  - **Top HUD Strip `(0, 0, 1280, 32)`** (`PauseBtn (1236, 4, 36, 24)`): keep upper band quiet dark bulkhead trim.
  - **3 Back-Wall Windows (`y = 88..216`, `224x128` each at `x = 224`, `528`, `832`):** Left window faces the dim rust-red brown dwarf; Center and Right windows show deep starless void.
  - **Corner Stoker Strips:** `(160, 88, 16, 448)` and `(1104, 88, 16, 448)` (keep vertical wall edges flat beside back wall seams).
  - **Left Wall:** Service Chute `(40, 240, 88, 96)` directly above Corridor Airlock Door `(16, 360, 128, 280)`.
  - **Main Floor/Wall Props:** Personal Terminal Desk `(216, 336, 248, 136)` (unread LED sits at `(356, 396, 12, 12)`), Under-Desk Vent Grate `(256, 480, 136, 72)`, Visual-only Food Replicator `(560, 352, 160, 144)`, Narrow Steel Bunk `(776, 400, 296, 168)`.
  - **Right Angled Wall:** Glowing Sector Star Chart wall unit `(1136, 176, 120, 144)` directly above dead Broken Apparatus panel `(1136, 344, 120, 152)`.
  - **Bottom Floor Dead Zones:** Minimized memo slate `(16, 654, 232, 44)` and Coat Pocket tray `(344, 648, 592, 64)` — leave dark uncluttered metal deck floor here.
- **Prompt:**
  > Wide widescreen cross-section room background of cramped utilitarian officer berth quarters aboard an aging gunmetal orbital customs station during morning watch: flat back metal bulkhead centered between slim angled left and right side walls above dark riveted metal decking, three horizontal armored rectangular viewport windows across the upper back wall where the leftmost window frames a low glowing infrared rust-crimson brown dwarf arc casting soft warm reddish morning rays diagonally rightward across the metal deck while center and right windows look out into cold empty deep space, far-left pneumatic wall chute directly above a heavy riveted corridor airlock hatch door, personal computer terminal desk on the left with dark monitor and square steel floor vent grate tucked underneath the desk, compact brushed steel wall food replicator inset at center wall, narrow bolted bunk bed on the right, slim mounted astrogation display unit above an unpowered broken fuse housing on the right wall, subtle clean uncluttered bottom floor band, zero people, zero text labels, gritty classic nineties DOS VGA LucasArts room interior pixel art, ordered pixel dithering, crisp dark outlines.
- **Negative Prompt:**
  > houseplants, cozy carpets, cluttered posters on wall, person in room, floating tooltips, readable screen words, bright white daylight, soft airbrush blur, mixels.

### [ENV-02] Officer Quarters Backdrop — Evening (Right-Sun)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/QuartersScreen.cs` (`DrawRoomInterior` when `QuartersPhase == Evening`)
- **Drop-In Path & Target Size:** `assets/images/locations/quarters_evening.png` | Target `1280x720` (`640x360` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Exact same furniture positions, window rects (`LeftWinX=224`, `CenterWinX=528`, `RightWinX=832`), and bottom Coat Tray safe zones as `ENV-01`. Flipped external lighting: Left & Center windows face deep black void, **Right window (`x = 832`)** frames the crimson brown dwarf beaming low evening rays diagonally leftward across the bunk and terminal desk.
- **Prompt:**
  > Exact matching architectural layout of cramped gunmetal orbital officer berth quarters during post-watch evening cycle: identical back wall proportions, left corridor door and pneumatic chute, terminal desk with under-desk floor vent, center wall food replicator, right narrow steel bunk, and right-wall instruments, now lit with calm evening atmosphere where left and center upper viewport windows frame dark deep space while the rightmost viewport window frames the dim crimson-rust brown dwarf star beaming subtle reddish evening glare diagonally leftward across the bunk and floor decking, deeper cool charcoal shadows gathering beside the left door and warm sodium-amber bounce light around the terminal monitor on the desk, zero people, zero text, gritty classic nineties DOS VGA pixel art, structured ordered dithering.
- **Negative Prompt:**
  > moved furniture, extra windows, bright noon sunlight, person sleeping in bed, readable screen words, smooth gradients, blur, mixels.

---

## 4. Tier 2 — Optional Desk Polish (`OPTIONAL — ONLY IF FLAT CODE ART FEELS TOO STARK`) (3 Slots)

> **When to Use This Section:** The procedural Booth 04 hardware UI (`DeskScreen*.cs`), Cert-Wafers, Data Slates, and Manual already play cleanly and sharply in pure code. Skip this section completely unless you decide during final polish that the flat code desk surface, clearance stamp, or burnt mission slate feels too stark—and **always lock your final `DeskLayoutMode` before generating `OPT-01`**.

### [OPT-01] Booth 04 Full Console & Desk Surface (Optional Locked-Layout Skin)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/DeskScreen.cs`, `UI/DeskLayout.cs` (`1280x720` background layer)
- **Drop-In Path & Target Size:** `assets/images/locations/desk_surface_locked.png` | Target `1280x720` (`640x360` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** **LOCK `DeskLayoutMode` FIRST (`LayoutA/B/D` vs `LayoutC_VerticalSpine` in `UI/DeskLayout.cs`).** Everything below must remain dark, recessed, uncluttered `#161b22`/`#080b10` bays with `8px` gutters so live screens/buttons sit over them cleanly:
  - Fixed Left Region (all layouts): `TopBar (0, 0, 1280, 32)`, `DetainLever (8, 40, 96, 216)`, `Viewport (112, 40, 448, 216)` (`(118, 46, 436, 204)` transparent glass zone), `SpsToggle (568, 40, 104, 60)`, `SpsMini (568, 108, 104, 148)`, `StokerDial (8, 264, 96, 88)`, `WarpPrinter (112, 264, 320, 88)`, `WarpRefSpot (440, 264, 232, 88)`, subtle unlabelled bottom-left `LapPocket (8, 656, 280, 56)`, and lower free-drag desk mat `FreeDragBounds` (`(8, 352, 1056, 360)` in A/B/D; `(8, 360, 1036, 352)` in C).
  - Layouts A/B/D Right Columns: `Transcript/Comms/ProtocolReview (680, 40..300)`, `SlateBus (752, 308, 220, 44)`, `WaferWriter (752, 624, 220, 88)`, `Viewscreen/FeedBox (1052, 40..352)`, `ClearanceDock/DestroyOverride (1072, 360..712)`. *(Layout C shifts `Viewscreen/FeedBox/SlateBus/WaferWriter` to `x = 680..900` and `Transcript/Comms/ProtocolReview` to `x = 908..1272`.)*
- **Prompt:**
  > Strictly flat orthographic top-down workstation surface for an industrial orbital border inspection booth, weathered brushed gunmetal steel console panels divided by clean dark recessed gutters and tiny oxidized bronze corner rivets, empty dark screen cavities across the upper console row, a broad matte dark charcoal-slate work desk mat spanning the lower-left and center work surface with faint metallic wear scuffs and a discreet dark shadow pocket recess tucked subtly along the bottom-left desk lip with zero labels, gritty classic nineties DOS VGA industrial pixel art, structured ordered dithering, crisp dark pixel lines.
- **Negative Prompt:**
  > perspective tilt, angled desk, printed screen text, glowing neon buttons, loose papers or slates on desk, coffee cup clutter, soft drop shadows, mixels.

### [OPT-02] Clearance Dock `"CLEARED TO DOCK"` Ink Stamp (Optional Overlay)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/DeskScreen.DocumentsAndDrag.cs` (`DrawClearanceSeal`, explicit Milestone 5 art swap comment at `156x50` over `(sx + 14, sy + 94)`)
- **Drop-In Path & Target Size:** `assets/images/seals/stamp_cleared_to_dock.png` | Target `156x50` (`78x25` @ `2x`) | Gen Aspect Ratio: `16:9`
- **Layout / Safe-Zone Notes:** Transparent PNG cutout (author isolated on **solid `#FF00FF` bright magenta**, cut cleanly to binary `alpha = 0` so dark Data Slate surface shows through underneath). Rare intentional exception where stamped `"CLEARED TO DOCK"` text is baked inside the border.
- **Prompt:**
  > Strictly flat crisp horizontal stamped rubber ink security seal isolated on a solid flat bright magenta background: double-line notched customs stamp frame in muted emerald green ink enclosing bold blocky distressed pixel capital text reading CLEARED TO DOCK flanked by small notched registration chevrons and realistic tiny ink-break distressing along corners, zero outer glow, crisp nineties DOS VGA pixel art UI stamp.
- **Negative Prompt:**
  > paper texture background, angled perspective stamp, neon green glow blur, red ink, unreadable smudges, anti-aliasing, mixels.

### [OPT-03] Charred `"CRYSTAL BURNT"` Mission Slate Substrate (Optional Overlay)
- **Runtime Status:** `NEEDS CODE HOOK (Wire later)` — `UI/DeskScreen.DocumentsAndDrag.cs` (`DrawBurntContrabandSlateBody`, `160x188`)
- **Drop-In Path & Target Size:** `assets/images/desk/slate_crystal_burnt.png` | Target `160x188` (`80x94` @ `2x`) | Gen Aspect Ratio: `3:4`
- **Layout / Safe-Zone Notes:** Transparent PNG cutout (author isolated on **solid `#FF00FF` bright magenta**, binary `alpha = 0` outer border). Leave horizontal center glass strip (`y = 78..112`) relatively dark/soot-mottled so live `"CRYSTAL BURNT // ONE-TIME USE"` label remains crisp over the crystal cracks.
- **Prompt:**
  > Strictly flat top-down tall dark ruined handheld data slate casing isolated on a solid flat bright magenta background: scorched ash-grey polymer bezel frame with blackened burned metal contact pins along top rim, dead obsidian display glass scorched dark in the middle and etched with sharp pale-grey quartz fracture cracks radiating outward from an internal thermal burnout point, zero glow and zero text, crisp nineties DOS VGA pixel art prop.
- **Negative Prompt:**
  > glowing flames, readable baked text, unbroken clean screen, perspective tilt, drop shadow, anti-aliasing, mixels.

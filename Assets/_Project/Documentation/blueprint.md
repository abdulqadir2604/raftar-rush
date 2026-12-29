# RAFTAR RUSH — Game Design & Technical Blueprint

**Working title:** Raftar Rush  
**Tagline:** Feel the Speed. Chase the Adventure.  
**Urdu rendering (provisional):** رفتار رش  
**Genre:** 3D endless runner / arcade adventure  
**Initial platform:** Android  
**Development environment:** Google Antigravity  
**Recommended engine:** Unity 6, Universal Render Pipeline (URP), C#  
**3D content pipeline:** Blender + Unity  
**Product principle:** Global arcade fashion, Pakistani cultural identity, accessible offline-first play.

> This document is the product and implementation baseline. Treat values marked **Tunable** as starting defaults to validate in the vertical slice, not immutable requirements. Keep the title and visual identity original: the game may use genre-level endless-runner conventions, but must not copy Subway Surfers' characters, artwork, UI, sound, branding, level layouts, or proprietary assets.

---

## 1. Product vision

Raftar Rush is a colourful, accessible, high-quality 3D endless runner set in a fictionalised but recognisably Pakistani railway world. Players control original animated characters who sprint through railway stations, city edges, countryside, railway yards and special event routes. A fluffy cat companion follows the runner, reacts to the action and adds personality without interfering with gameplay.

The game should feel immediately familiar to fans of mobile endless runners while building its own identity through:

- Pakistani railway-inspired trains, stations, signals, platforms, coaches and freight yards.
- Location-inspired environments based on Lahore, Sialkot, Rawalpindi/Islamabad, Karachi, Peshawar and other regions.
- Local everyday details: chai stalls, dhabas, vendors, rickshaws, truck-art motifs, Urdu/English signs, regional architecture, fields, canals and bazaars.
- A diverse launch cast of four original playable characters (two male and two female).
- Global clothing influences with a modest, tasteful Pakistani design approach for female outfits.
- A Persian cat as the default companion and a Ragdoll cat as an alternative.
- Original music blending Pakistani regional influences with contemporary electronic and arcade energy.
- English and Urdu interface support.
- Offline-first play. Online services must never be required to start or complete a normal run.

### 1.1 Design pillars

1. **Instant fun:** controls should be readable and responsive within the first 30 seconds.
2. **Readable spectacle:** colourful characters and dramatic trains, but obstacles must remain easy to identify at speed.
3. **Pakistani authenticity:** cultural details should feel observed and researched, not random decoration.
4. **Warm character appeal:** expressive faces, clear silhouettes, appealing animation and a lovable companion.
5. **Fair progression:** skill, distance and missions matter more than spending money.
6. **Mobile practicality:** reliable performance on budget and mid-range Android hardware, with scalable quality settings.
7. **Offline by default:** local save, local content and local gameplay; connectivity adds optional features only.

### 1.2 Non-goals for the first release

- No multiplayer races or live PvP.
- No mandatory sign-in, cloud save or internet connection.
- No large open world; the core is a modular endless track system.
- No runtime AI asset or music generation.
- No pay-to-win power-ups or paid gameplay advantages.
- No promise of exact railway operations or route geography where the game uses fictionalised set pieces.

---

## 2. Approved creative decisions

| Area | Decision |
|---|---|
| Game identity | **Raftar Rush**; tagline: **Feel the Speed. Chase the Adventure.** |
| Art direction | Cartoonish, expressive, appealing 3D characters; highly detailed, recognisable Pakistani-inspired environments and trains. |
| World | Real locations are inspiration and research references; game routes may be fictionalised for fun and safe gameplay. |
| Launch cast | Four original playable characters: two male and two female. Names and biographies are to be finalised during character pre-production. |
| Female fashion | Global fashion is welcome, but outfits should retain a modest, tasteful design approach. Hijab and dupatta are optional style choices, not compulsory for every female character. |
| Wardrobe | Western surfer/streetwear, sportswear, casual fashion, Pakistani traditional and fusion outfits. Tasteful makeup and jewellery are supported. |
| Companion | Adorable Persian cat by default; Ragdoll as an alternative. Cosmetic accessories and expressive animations. |
| Companion gameplay | Primarily a companion, not a mandatory combat/power mechanic. Keep its collision and animation out of the player's movement path. |
| Gameplay | Familiar three-lane endless runner plus original Pakistani-themed bonus routes and set pieces. |
| Language | English and Urdu, switchable in Settings. |
| Music | Pakistani regional musical influences blended with modern electronic/arcade styles. Generate and curate music during development. |
| Monetisation | Owner-configurable optional rewarded ads and cosmetic purchases; no forced ads and no pay-to-win. |
| Platform | Android first. Keep architecture portable for a later platform, but do not delay Android launch for cross-platform work. |
| Connectivity | Offline-first. Leaderboards and cloud services are optional future extensions. |

---

## 3. Brand and visual identity

### 3.1 Brand system

- **Primary wordmark:** RAFTAR RUSH.
- **Primary tagline:** Feel the Speed. Chase the Adventure.
- **Brand motif:** a curved railway track merging into speed streaks.
- **Supporting motifs:** tasteful truck-art geometry, star/flower patterns, railway signals and green/gold accents.
- **Suggested palette:** deep navy, energetic cobalt, warm gold/yellow, clean white, Pakistani green and small accents of red/orange.
- **Typography:** bold, rounded display type for the English logo; highly legible UI type for both scripts. Urdu should be typeset with a properly licensed Urdu-capable font and verified shaping/RTL support.

The generated logo supplied with this project is a **visual concept**, not a final production vector. Rebuild or refine the final mark as editable vector artwork (SVG/AI) and create raster exports for the app icon, splash screen, store listing, in-game header and social media. The checkerboard in the generated PNG is part of the preview image and should not be assumed to be a genuine alpha-transparent background.

### 3.2 Art direction

- Characters: exaggerated but attractive proportions, expressive eyes and faces, appealing silhouettes, clean colour blocking and readable outfits.
- Environments: detailed, grounded and recognisable. Use believable railway geometry, layered depth, textured platforms, local signage, vegetation, shops and distant architecture.
- Trains: original, properly proportioned models inspired by Pakistani railway references. Use generic or fictionalised liveries (for example, replacing `"PR"` markings seen in early concept art with an original `"RR"` or custom railway crest); do not imply official affiliation without permission.
- Lighting: bright, inviting daylight for the first world, with carefully controlled golden-hour, dusk, rain and night variants for later updates.
- VFX: coins, magnet trails, speed streaks, dust puffs, sparks and pickup glows. Keep particle counts and transparency overdraw constrained on mobile.
- Visual readability outranks decoration. Hazard colours and silhouettes must remain distinguishable from scenery.

### 3.3 Character art production

Character concepts can be designed in ChatGPT/ImageGen as front, side, back, face and outfit references. Those images are **reference sheets**, not production-ready 3D meshes. Each selected character then needs a proper 3D asset pipeline:

1. Approve a character brief and turnaround reference.
2. Sculpt/model a clean base mesh in Blender (or an appropriate 3D tool).
3. Retopologise for mobile performance; create UVs and texture maps.
4. Create a consistent humanoid skeleton and skin weights.
5. Produce shared animation clips and character-specific idles/emotes.
6. Export FBX to Unity and validate scale, root motion, materials and rig.
7. Test silhouette and animations at actual phone resolution.

### 3.4 Launch character roster

Create four original characters, with names and biographies finalised after visual concepts are reviewed (matching the four distinct silhouettes in the Lahore concept art):

- **Male character A:** energetic, cheeky, sporty streetwear identity (e.g., green/red athletic hoodie and joggers).
- **Male character B:** clever, relaxed, expressive personality; a different silhouette and colour palette (e.g., yellow jacket, backwards cap and headphones).
- **Female character A:** confident, adventurous, modest street-sport or casual hijab styling; headscarf/dupatta optional.
- **Female character B:** playful, creative personality; traditional/fusion options (e.g., embroidered shalwar kameez with dupatta and trainers) and a distinct silhouette.

All four should have their own idle, run personality and win/lose reactions while sharing the same core gameplay rig and animation timing. Avoid making the women feel like reskins of the male models.

### 3.5 Wardrobe and modest styling system

Build outfits as modular cosmetic slots rather than one monolithic model:

- Hair/headwear slot: hairstyle, optional hijab, optional dupatta styling, cap/helmet where appropriate.
- Upper-body slot: hoodie, jacket, long-sleeve rash guard, modest surfer top, kurta, shirt, layered outerwear.
- Lower-body slot: relaxed trousers, cargo pants, joggers, shalwar, sports trousers and other non-restrictive silhouettes.
- Footwear slot: trainers, running shoes and themed footwear.
- Accessories slot: tasteful jewellery, bangles, earrings, watch, backpack and small cosmetic props.
- Makeup/face slot: subtle selectable looks; keep age-appropriate styling and avoid sexualised presentation.

Female wardrobe principles:

- Modesty is reflected in cuts, layering and styling, not in a mandatory head covering.
- Hijab and dupatta are optional user-selected cosmetics.
- Western surfer outfits can use long-sleeve rash guards, layered jackets, relaxed fits and sporty trousers.
- Traditional and fusion outfits should be researched for regional accuracy.
- Jewellery and makeup should be tasteful, configurable and visually coherent with each outfit.

Support outfit compatibility tags (for example `requiresHeadwearClearance`, `supportsDupatta`, `upperBodySet`, `regionalSet`) to prevent clipping. Offer a small number of high-quality coherent sets at launch before expanding the wardrobe catalogue.

---

## 4. Pakistani world design

### 4.1 Location-inspired progression

Build the world as themed route packs. Each route pack contains modular track segments, trains, scenery, obstacle sets, signage, props, lighting and audio.

**Suggested initial and future route roadmap:**

1. **Lahore Station Run — launch world:** grand station-inspired platforms, historic architecture, station clock, vendors, footbridges, local signage, passenger trains and busy platform energy.
2. **Punjab Countryside — launch extension or first content update:** green fields, canals, village edges, trees, level crossings, small stations and freight sidings.
3. **Sialkot Railway & City Edge:** industrial/craft identity, workshops, railway-side markets, countryside edges and local architecture references.
4. **Rawalpindi / Islamabad:** urban rail-side textures, hilly horizon, modern road/rail infrastructure and green spaces.
5. **Karachi:** dense urban textures, port-inspired freight yards, coastal light, busy platforms and city energy.
6. **Peshawar:** regional architecture, bazaar-inspired details, dry hills and distinct signage/colour choices.
7. **Sindh countryside:** warm landscape, fields, bridges, village stops and regional decorative details.
8. **Northern-inspired special event:** mountain scenery, dramatic bridges and tunnels as a fictional seasonal adventure. Do not imply that this is an actual connected Pakistan Railways service route if it is not.

Use actual places as inspiration, but fictionalise track geometry and set pieces where required for game flow. Verify visible station features, train types, regional objects and spelling before building a location pack.

As route packs expand, support **seamless mid-run route transitions** (for example, exiting Lahore Station through a tunnel or bridge into the Punjab Countryside at distance milestones) and **dynamic time-of-day lighting** (gradually shifting Morning → Golden Hour → Dusk during long runs on Balanced/High tiers) so extended runs feel like a continuous journey.

### 4.2 Environment asset library

Create reusable assets with LODs and material atlases:

- Track pieces: straight, curve, switches, platform edge, crossing, bridge, tunnel, maintenance siding.
- Railway infrastructure: signals, lights, signs, poles, cables, overhead gantries, benches, bins, clocks, ticket booths and footbridges.
- Trains: passenger locomotive, passenger coaches, freight locomotive, container wagons, maintenance trolley and themed event train.
- Local props: chai stalls, dhabas, food carts, rickshaws, bicycles, shopfronts, crates, water tanks, handcarts, truck-art boards and regional decor.
- Nature: fields, trees, shrubs, canal edges, birds, mountains, dust and seasonal vegetation.
- Background architecture: station facades, warehouses, houses, bazaars and skyline landmarks.

### 4.3 Railway authenticity checklist

- Research real references from multiple views; do not rely on a single generated image.
- Match general proportions, bogies, windows, doors, coaches and locomotive silhouettes.
- Use plausible railway signs, signals and platform markings. Do not depict confusing or unsafe real-world signalling as instructional material.
- Do not use the official Pakistan Railways logo or imply endorsement unless permission is obtained.
- Obtain rights for any third-party photographs, scans, logos, sound recordings or reference packs used in production.
- Ask a railway enthusiast or knowledgeable reviewer to inspect key trains and station props before final art approval.

---

## 5. Core gameplay design

### 5.1 Main loop

1. Player selects a character, outfit and companion.
2. Game loads the selected route theme and starts a run with a comedic **railway pursuer** (for example, a whistle-blowing Station Ticket Checker / *T.T.* or startled platform vendor) giving chase at the start.
3. Character automatically runs forward.
4. Player swipes to switch lanes, jump or slide.
5. Player collects coins, souvenir tokens and power-ups while avoiding obstacles.
6. Speed and obstacle complexity increase gradually.
7. Glancing collisions (clipping a side barrier or low prop) trigger `Stunned`, bringing the pursuer back into frame for a recovery window; a direct collision or a second stumble during that window triggers `Dead` (with an optional limited revive).
8. Results award score, coins, mission progress, postcard discoveries and unlock progress.
9. Player can retry, change cosmetics or return to the home screen.

### 5.2 Controls

- Swipe left/right: move one lane.
- Swipe up: jump.
- Swipe down: slide/roll.
- Optional double-tap: activate a currently equipped board or utility item, subject to usability testing.
- Pause button: pause the run.

Use a custom touch input recogniser with configurable **swipe sensitivity** (exposed in Settings), minimum gesture duration and input buffering. It must avoid interpreting short UI taps as game swipes. Provide a simple tutorial, distinct **audio/visual lane warnings** (train horn + headlight flash before a fast train enters a lane), and an optional left/right button accessibility mode later if testing shows it is needed.

### 5.3 Player movement and camera model

Use a three-lane movement model for the first release. Commit to **stationary player near origin with moving, pooled world segments** (or, if moving the player forward instead, implement floating-origin rebasing so long runs never suffer floating-point jitter).

Movement state machine:

- `Ready`
- `Running`
- `Jumping`
- `Sliding`
- `LaneChanging`
- `Stunned`
- `Reviving`
- `Dead`
- `Paused`

Movement & camera requirements:

- Lane changes should feel immediate but use a short eased transition.
- Buffer one valid input during a short recovery window so responsive swipes are not lost.
- Jump and slide durations must be tunable by character animation and collision profile.
- Collision volumes must match the visible body closely enough to feel fair, distinguishing glancing side-stumbles (`Stunned`) from lethal centre hits (`Dead`).
- Characters may have different animation style, but not hidden gameplay speed advantages.
- Use swept checks or well-tested collider logic at high speed to prevent tunnelling through small obstacles.
- **Camera behaviour:** use one primary gameplay camera with damped vertical follow, forward look-ahead offset, subtle speed-based FOV scaling, and guaranteed clear landing sightlines when exiting elevated routes (*Footbridge Dash*, *Train-Roof Bonus Route*).

### 5.4 Track segment generator

Use a modular segment-based level generator, not an unconstrained random obstacle spawner.

Each `TrackSegment` prefab should declare:

- Segment ID and route theme.
- Length and lane geometry.
- Entry and exit connector metadata.
- Allowed obstacle pattern IDs.
- Coin-line pattern IDs.
- Difficulty rating.
- Optional set-piece tag (station, bridge, tunnel, freight yard, bonus route).
- Spawn anchors for props, obstacles and VFX.

Generation approach:

1. Choose a segment pattern based on current difficulty and route theme.
2. Validate entry/exit connector compatibility.
3. Check that at least one fair traversal path exists.
4. Avoid impossible combinations (for example, simultaneous full-width blockage with no jump/slide solution).
5. Spawn pooled segment and associated objects ahead of the player.
6. Recycle segments after they pass the safe cleanup point.
7. Store a run seed for debugging and replay analysis.

**Tunable starting values:** keep 4–6 segments preloaded ahead and 2–3 behind; use enough distance between decision points for players to react at the current speed. Establish final values through playtesting rather than guesswork.

### 5.5 Obstacle families

- Static barriers and crates.
- Railway signal/maintenance equipment used as clear visual hazards.
- Platform carts and handcarts.
- Station benches, cones and luggage stacks.
- Passenger coaches and freight wagons as large blocking hazards.
- Moving maintenance trolley or crossing object.
- Low overhead bars requiring a slide.
- Gaps or broken platform sections requiring a jump, only where the visual path is unmistakable.

Each obstacle must have a distinct silhouette, readable warning and fair hitbox. Use a difficulty table to control frequency and combinations.

### 5.6 Pakistani-themed gameplay mechanics

Add these as curated sequences, not constant gimmicks:

- **Platform Shortcut:** a short side platform with bonus coins and a clear exit back to the main track.
- **Footbridge Dash:** a ramp or stair-run sequence that moves the player to an elevated route.
- **Freight Yard Challenge:** weave between containers and wagons with wider, more deliberate patterns.
- **Rickshaw Bonus Ride:** a short controlled bonus segment with simplified steering and a separate score multiplier.
- **Truck-Art Coin Trail:** collect patterned tokens along a decorated convoy/set piece.
- **Chai Stall Challenge:** navigate a lively platform stall zone; carts and signs become readable obstacles, not random clutter.
- **Train-Roof Bonus Route:** a stylised, clearly fictional arcade set-piece on secured, non-realistic train surfaces. Keep the camera and track transitions clear; do not model real-world railway safety procedures.

These sequences should be optional rewards or occasional variety, preserving the main three-lane runner loop.

### 5.7 Power-ups

Initial set:

- **Coin Magnet:** attracts nearby coins for a limited time.
- **Score Multiplier:** increases score accumulation.
- **Patang (Kite) Glide / Jetpack:** short aerial coin route lifted by a stylised Basant-inspired kite or glider.
- **Hoverboard:** temporary collision protection, visually themed by region (e.g., Truck-Art board).
- **Chai Rush:** steaming chai cup pickup granting a brief speed + obstacle-bashing burst with steam VFX and clinking cup SFX.
- **Coin Boost:** bonus currency collected during a run.

Provide **coin-only Power-Up Upgrades** (Levels 1–5) to extend power-up durations using earned soft currency only—giving coins a lasting progression sink without introducing pay-to-win. Balance all power-ups by duration and frequency. Cosmetic variants may change appearance only.

### 5.8 Scoring, missions and discovery meta

- Distance score: primary score component.
- Coin collection: secondary reward.
- Near-miss or obstacle-skill bonus: optional, with strict collision clarity.
- **In-track Personal Best marker:** place a trackside railway sign at the player's local best distance (for example, *"Your Best: 1,420m"*) to give tangible mid-run motivation.
- **Local Top 5 ("Pass & Play"):** store the top 5 local runs on-device so friends and family sharing a phone can compete offline.
- **Pakistani Railway Postcard / Souvenir Album:** place rare optional souvenir tokens on riskier high paths (*Footbridge Dash*, *Train Roof*) that unlock illustrated offline postcards and cultural trivia cards (Lahore Junction, truck art, Sialkot crafts, etc.).
- Mission objectives: collect X coins, jump X times, complete a route feature, use a power-up, reach a distance or complete a run without collision.
- Daily/weekly challenges should be locally generated or based on device-local date when offline; clamp resets against the last-saved timestamp so device clock changes cannot exploit daily rewards.

---

## 6. Companion system

### 6.1 Default Persian cat

The Persian cat is the default companion: soft coat, round expressive face, large bright eyes, compact silhouette and an instantly readable green/colourful accessory such as a bandana. Keep fur stylised and optimised rather than simulating every strand.

### 6.2 Ragdoll alternative

A Ragdoll cat is an alternate companion, with a recognisable colour-point coat, blue eyes and a distinct face/body silhouette. Both cats use the same companion controller and animation interface.

### 6.3 Behaviour and animation

- Follow at a safe offset from the player.
- Use a smoothed path or simple companion spline so the cat does not collide with obstacles or obstruct the player's lane.
- Play run, idle, jump reaction, slide reaction, celebration, stumble/recover and menu idle animations.
- Perform helpful, non-blocking **micro-reactions** (for example, perking ears or meowing toward an incoming fast-train lane, or scooping stray adjacent coins during a Magnet power-up).
- Teleport or reposition safely if it falls too far behind or clips through scenery.
- Avoid using the cat as a gameplay hitbox.
- Cosmetics include bandanas, collars, tiny backpacks, seasonal accessories and colour variations.

### 6.4 Companion selection

Add a dedicated Companion screen with preview, selection and cosmetic slots. The cat is equipped by default. Companion changes are cosmetic and do not affect the player's hitbox or movement parameters.

---

## 7. UI, UX and accessibility

### 7.1 Main screens

- Splash / loading.
- Language selection on first launch.
- Home screen with Play, Character, Companion, Wardrobe, **Postcard Album**, Missions, Settings and optional Store.
- Character select with 3D turntable preview.
- Companion select with cat idle animation.
- Wardrobe with category tabs, outfit previews and an offline **Photo / Snapshot Mode** (posing character + cat with Truck-Art or Lahore Station borders to save/share locally).
- Run HUD: score, coins, pause and active power-up state.
- Pause screen: Resume, Restart, Settings, Home.
- Run results: distance, score, coins, mission progress, **Local Top 5** rank, postcard discoveries, reward and replay.
- Settings: language, music, SFX, haptics, **swipe sensitivity**, graphics quality, FPS mode, control options, privacy and credits.

### 7.2 English and Urdu

- All user-facing text must use localisation keys, never hard-coded strings in gameplay scripts.
- Store English and Urdu strings in structured localisation assets.
- Implement true right-to-left layout for Urdu: right-aligned text, correct numeral treatment where appropriate, mirrored navigation order where it improves UX, and correct glyph shaping/ligatures.
- Test Urdu text with actual target devices and screen sizes. Reversing character order is not sufficient.
- Use licensed font assets that fully support Urdu. Prefer clean **Naskh** UI fonts (such as Noto Sans Arabic / Noto Naskh Arabic) for compact HUD elements and buttons, and reserve **Nastaliq** for large display headers with generous vertical padding so tall ascenders/descenders do not clip. Verify font fallback, punctuation and mixed English/Urdu strings.
- Keep language switching available in Settings and persist the selection locally.

### 7.3 Mobile usability

- Large touch targets and clear icons.
- Essential controls remain away from screen edges and Android gesture zones.
- Readable HUD on tall and short aspect ratios.
- Avoid text-heavy tutorials; use visual demonstrations.
- Add vibration/haptic toggle and sound toggles.

---

## 8. Audio and Google-generated music plan

### 8.1 Sound identity

Music should be original and recognisably Pakistani in flavour without reducing the soundtrack to one region. Blend regional instruments and melodic ideas with contemporary electronic, pop, hip-hop and arcade production.

Suggested palette:

- Punjabi-inspired dhol, tumbi and folk percussion.
- Sindhi-inspired rhythmic and melodic textures.
- Pashto-influenced percussion and regional melodic colour.
- Balochi-inspired rhythmic and string textures.
- Light tabla, hand percussion, flute/algoza-style timbres and modern synth bass.

Use these as respectful musical references; commission/review regional elements where authenticity matters. Avoid directly imitating a named living artist or existing copyrighted song.

### 8.2 Music-generation workflow

Generate music during pre-production and content production, then export approved audio assets into Unity. Do not generate music at runtime; the game must remain fully playable offline.

As of **30 December 2026**, Google has announced **Lyria 4** for Google Flow Music (15 December 2026), with audio references, stem editing/replacement and targeted edits; Google describes availability across Flow Music, Google AI Studio, Gemini API and the Gemini app with eligibility/rollout differences. Confirm the exact tool, account access, export capability and commercial-use terms at the time of generation. The blueprint does not assume every account has the same access.

Music production steps:

1. Create a soundtrack brief per route and gameplay state.
2. Generate several original variations using Google's currently available Lyria surface.
3. Review composition, cultural fit, loop points, clean transitions and unwanted artefacts.
4. Use stem editing where available to balance drums, melody, bass and ambience.
5. Edit tracks into seamless loops in an audio editor/DAW if needed.
6. Export mastered `.ogg` files for Unity; keep high-quality WAV masters in the source library.
7. Store generation date, model/tool, prompt, export version and applicable usage terms in an audio asset register.

### 8.3 Required audio assets

- Main menu theme.
- Core gameplay loop.
- Faster gameplay intensity layer.
- Lahore station route theme.
- Punjab countryside theme.
- Sialkot-inspired route theme.
- Future regional route themes.
- Bonus-route stingers.
- Run-end and victory stingers.
- UI clicks, coin pickup, power-up, jump, slide, lane transition, crash, hoverboard, train horn, station ambience, crowd murmur, birds, wind, chai stall ambience and cat vocalisations.

### 8.4 Prompt templates for Lyria

**Main menu theme**

> Create an original, upbeat instrumental theme for a colourful 3D Pakistani railway endless-runner game. Blend contemporary electronic arcade production with Punjabi-inspired dhol and tumbi motifs, bright melodic hooks, warm bass and playful percussion. Energetic, welcoming, adventurous and family-friendly; no imitation of any existing song or artist. Include a memorable opening, a strong main hook and a clean ending suitable for a game menu.

**Lahore gameplay loop**

> Create an original instrumental gameplay loop for a fast, colourful endless-runner set around a lively Lahore-inspired railway station. Fuse modern electronic breakbeats with tasteful Punjabi folk percussion and melodic ornamentation. The groove should feel fast, joyful and forward-moving, with a clear repeating pulse, no recognisable borrowed melody, and a seamless loop point.

**Punjab countryside gameplay loop**

> Create an original instrumental soundtrack for a bright Punjab countryside railway run: rolling electronic rhythm, warm bass, light flute/algoza-inspired melodic colour, folk percussion and uplifting cinematic texture. Keep it playful, rhythmic and suitable for repeated gameplay; no vocals and no imitation of an existing artist.

**Bonus sequence**

> Create a short, high-energy original arcade music sting for a special railway bonus ride. Use punchy dhol-inspired percussion, playful electronic synths, a quick rising transition and a satisfying ending cue. Avoid existing melodies or artist imitation.

### 8.5 Technical audio integration

- Use Unity AudioMixer groups: Music, SFX, Environment, UI and Companion.
- Support music ducking during key stingers.
- Crossfade route music and intensity layers.
- Compress/normalise assets consistently and monitor peak levels on phone speakers.
- Provide separate music and effects volume controls.

---

## 9. Technical architecture

### 9.1 Recommended stack

| Layer | Technology / approach |
|---|---|
| Engine | Unity 6 stable release, pinned to a verified patch version |
| Rendering | Universal Render Pipeline (URP) |
| Gameplay | C# |
| Input | Unity touch APIs or Input System; implement a focused swipe recogniser |
| 3D authoring | Blender; FBX export for rigs and meshes |
| UI | Prefer **uGUI + TextMeshPro** (with a verified RTL/Urdu shaper) over UI Toolkit unless a Phase 0 spike proves full Urdu ligature shaping; avoid mixing UI systems |
| Animation | Mecanim Animator Controller, shared base rig and animation state interfaces |
| Data | ScriptableObjects for authored content; versioned local JSON/binary save for player profile |
| Asset loading | Simple local asset catalogue for v1; plan **Play Asset Delivery (PAD)** or Addressables asset-pack splitting once Route 2+ expand build size |
| Audio | Unity AudioMixer and imported OGG/WAV assets |
| Monetisation | Unity IAP for Google Play purchases; Google Mobile Ads Unity integration for optional rewarded ads |
| Development | Google Antigravity agents for plans, code, tests, reviews and asset pipeline support |
| Version control | Git with Git LFS for large binary assets; branch/commit milestones |

Do not choose a preview/beta Unity editor for the production baseline. At project start, select the current stable Unity 6 release, verify package compatibility, pin exact editor/package versions and commit the project manifest.

### 9.2 High-level architecture

Keep gameplay systems independent and communicate through narrow interfaces/events. Avoid one giant `GameManager` class.

Core modules:

- `AppBootstrap`: initialisation, platform checks and service registration.
- `GameFlowController`: menu, run, pause, results and scene transitions.
- `RunController`: run lifecycle and run seed.
- `PlayerController`: lane position and movement state.
- `SwipeInputController`: gesture detection and input buffering.
- `TrackSegmentManager`: segment selection, spawning, pooling and cleanup.
- `ObstacleDirector`: difficulty curves and safe obstacle pattern selection.
- `CollectibleManager`: coins and pickups.
- `PowerUpSystem`: timed power-up effects.
- `ScoreService`: distance, multiplier and run score.
- `MissionService`: mission selection and progress.
- `CharacterService`: selected playable character and outfit.
- `CompanionService`: selected companion and cosmetics.
- `EconomyService`: coins, unlocks and cosmetic catalogue.
- `SaveService`: local profile and migration.
- `AudioService`: music, SFX, ambience and mixer settings.
- `LocalizationService`: English/Urdu string and RTL layout support.
- `SettingsService`: graphics, language, audio, haptics and monetisation flags.
- `MonetizationService`: optional ads and IAP adapters.
- `DeveloperTools`: debug menu, cheats, run-seed replay and performance overlay (development builds only).

### 9.3 Scene plan

Prefer a small number of scenes with reusable systems:

- `Boot`: bootstrap, load configuration and local profile.
- `MainMenu`: character/companion preview, navigation and cosmetics.
- `Gameplay`: track, player, camera, HUD and run systems.
- `Results`: run summary and rewards (can be a UI state rather than a separate scene).

Route environments should be data-driven prefabs/asset packs rather than one Unity scene per location unless profiling or content complexity requires that.

### 9.4 Data models

Use ScriptableObjects for authored definitions and serialisable runtime data for saves.

Suggested content definitions:

- `CharacterDefinition`: ID, display-name key, rig ID, animator controller, preview prefab, default outfit, unlock condition.
- `OutfitDefinition`: ID, character compatibility, cosmetic slots, prefab/material references, tags, unlock condition, optional store product ID.
- `CompanionDefinition`: ID, species/breed label, prefab, animator controller, cosmetic compatibility.
- `CompanionCosmeticDefinition`: ID, companion compatibility, attachment point and unlock condition.
- `RouteDefinition`: ID, environment pack, segment pool, obstacle pool, music key, ambience key, difficulty curve.
- `ObstacleDefinition`: ID, collider profile, required action, warning time, pattern tags.
- `PowerUpDefinition`: ID, duration, effect type and icon key.
- `MissionDefinition`: ID, objective type, target count, reward and localisation keys.
- `EconomyItemDefinition`: ID, price in soft currency, unlock type and optional platform product ID.

Suggested local save fields:

```json
{
  "saveVersion": 1,
  "language": "en",
  "selectedCharacterId": "character_default",
  "selectedOutfitIds": {},
  "selectedCompanionId": "persian_default",
  "selectedCompanionCosmeticIds": [],
  "softCurrency": 0,
  "unlockedItemIds": [],
  "unlockedPostcardIds": [],
  "powerUpLevels": {},
  "bestDistance": 0,
  "bestScore": 0,
  "localTopRuns": [],
  "lastSavedUtcTimestamp": 0,
  "lifetimeStats": {},
  "missionProgress": {},
  "settings": {
    "musicVolume": 0.8,
    "sfxVolume": 0.9,
    "hapticsEnabled": true,
    "swipeSensitivity": 1.0,
    "qualityPreset": "auto",
    "targetFrameRate": 60
  }
}
```

Implement save versioning and migrations from the first release. Write to a temporary file, flush, then replace the previous save; keep a backup to reduce corruption risk. Add a lightweight HMAC/checksum or obfuscated wrapper to deter casual save tampering, and clamp offline daily mission resets using `lastSavedUtcTimestamp`. Validate data on load and provide a safe default profile on failure.

### 9.5 Service interfaces for future online features

Create interfaces but do not require their implementations in version 1:

- `ILeaderboardService`
- `ICloudSaveService`
- `IPlayerIdentityService`
- `IAnalyticsService`
- `IAdsProvider`
- `IStoreProvider`

Provide local/no-op implementations where online services are not available. The game must gracefully handle network loss and must never block the main game loop while waiting for an online call.

---

## 10. Android performance and build strategy

### 10.1 Device target

Target budget and mid-range Android phones first, while supporting enhanced visual quality on capable devices. Do not make the launch build flagship-only.

Set performance tiers:

- **Low:** stable 30 FPS target, reduced shadows/effects, lower texture quality and fewer background details.
- **Balanced:** target 60 FPS on supported hardware; medium shadows, moderate effects and sensible resolution scale.
- **High:** target 60 FPS where sustained performance is achievable; improved shadows, particles, texture quality and resolution.

Allow Auto mode to select a sensible preset from device capability and observed performance. Do not assume a device can sustain its peak frame rate indefinitely; monitor thermal behaviour.

### 10.2 Mobile optimisation rules

- Use one primary gameplay camera where practical.
- Limit transparent overdraw and full-screen post-processing.
- Use LODs for trains, station buildings and background props.
- Use texture atlases/material reuse for repeated props.
- Pool segments, obstacles, coins, VFX and UI effects.
- Prewarm shaders and load assets asynchronously to reduce hitches.
- Limit real-time shadows and shadow distance on low-tier devices.
- Use baked lighting/light probes for static environments where suitable.
- Profile CPU, GPU, memory, build size and temperature on real devices.
- Use ASTC where supported, with fallback texture formats selected for the target device matrix.
- Use ARM64 and IL2CPP for release builds; verify current Google Play target API and packaging requirements immediately before submission.
- Test background/resume, audio interruption, screen aspect ratios, low memory and thermal throttling.

### 10.3 Initial quality targets

Treat these as acceptance goals to measure, not guaranteed outcomes:

- No recurring gameplay hitch during a normal run on the minimum supported test device.
- Stable 30 FPS on the low tier; 60 FPS on supported balanced/high devices.
- Fast first launch after the initial install, with no mandatory account or network prompt.
- No missing assets, broken Urdu glyphs or unreadable obstacle silhouettes at target resolutions.
- A run can start, end, save results and restart while fully offline.

Maintain a device test matrix with at least one low-end, one common mid-range and one high-end Android device, plus emulator/simulator checks for automated UI and smoke testing.

---

## 11. Offline-first data, progression and monetisation

### 11.1 Offline-first rules

- All core track content, launch characters, baseline outfits, companion assets and music required for the launch experience are installed locally.
- Local profile, currency, missions and settings are saved on device.
- No internet permission should be added unless needed for explicitly enabled services such as ads, purchases or future online features.
- If the network is unavailable, store and ad buttons should explain that the service is unavailable; never block Play.
- Do not make online daily rewards essential to progression. Offline missions can use local dates and reset safely.

### 11.2 Economy

Use one soft currency for regular play and optional cosmetic purchases. Players earn coins from runs, missions and achievements. Cosmetics can be earned through play or acquired through optional store purchases, depending on the owner's configuration and applicable platform rules.

Do not sell speed, collision immunity, score multipliers or stronger gameplay advantages. Paid items should be cosmetic or convenience items that do not undermine fair competition.

### 11.3 Owner configuration and developer mode

Owner requirements:

- Toggle ads globally.
- Toggle rewarded ads independently.
- Toggle cosmetic purchases/store independently.
- Control which cosmetic catalogue items are offered for purchase.
- Enable development unlocks for all characters, outfits, companions and currency.
- Inspect run seed, FPS, memory and debug events.

Implementation:

- Use a central `GameFeatureConfig` with flags such as `adsEnabled`, `rewardedAdsEnabled`, `cosmeticStoreEnabled`, `iapEnabled`, `developerUnlocksEnabled`.
- Default all monetisation switches to **off** in development until test configuration is supplied.
- Put developer tools behind `UNITY_EDITOR` / `DEVELOPMENT_BUILD` and a separate internal build profile. Do not rely on a secret tap sequence as the only security barrier in a public release APK.
- Never embed private API keys, service secrets or payment credentials in the app.
- If production-time owner control is needed, use a signed remote configuration with a safe offline fallback; verify the signature and cache the last valid config. If no backend is being built for v1, use build-time configuration and rebuild to change release behaviour.

### 11.4 Rewarded ads

Optional reward ideas:

- Watch an ad to claim a small bonus coin pack.
- Watch an ad for one optional post-run revive, within a fair per-session limit.
- Watch an ad to double a run's soft-currency reward.

Rules:

- No forced interstitials in the initial release.
- The player chooses to watch; clearly show the reward before the ad.
- Grant the reward only from the verified ad-completion callback.
- Use Google's test ad unit IDs during development and replace them before release.
- Handle unavailable ad inventory and offline state gracefully.

### 11.5 Cosmetic purchases

Use Unity In-App Purchasing for Google Play-native digital purchases, selecting a compatible current package version at project setup. Use store product IDs for bundles/skins and keep local earned unlocks separate from paid entitlements. Restore/reconcile purchases on app launch when online. The core game remains playable without purchase services.

---

## 12. Security, privacy and release readiness

- Do not collect personal information unless a feature needs it and the collection is disclosed.
- No account is required for the initial offline game.
- If analytics is later added, minimise events, avoid sensitive data and provide required consent/ disclosures.
- Do not place private credentials or owner tokens in the client.
- Use test ad IDs in development; configure real IDs only in the release environment.
- Use Google Play's current target API, Data safety, Families/ads and billing requirements as applicable at submission time. Because the cartoon/cat aesthetic may be classified as appealing to children, plan for **Google Play Families Policy** compliance (neutral age-screen if needed, Families-certified ad SDKs and non-personalised ads for younger users) and integrate **Google UMP (User Messaging Platform)** consent where required before enabling ads.
- Create a privacy policy before enabling ads, analytics or purchases where required.
- Keep third-party SDKs minimal and document their data collection.
- Confirm licenses for fonts, music, models, sound effects and any downloaded reference assets.
- Check title, logo, app icon and store listing for trademark conflicts before public release.

---

## 13. Project structure

Suggested Unity project layout:

```text
Assets/
  _Project/
    Art/
      Characters/
      Companions/
      Trains/
      Environments/
      Props/
      UI/
      VFX/
    Audio/
      Music/
      SFX/
      Ambience/
      Mixers/
    Config/
      Characters/
      Outfits/
      Companions/
      Routes/
      Obstacles/
      Missions/
      Economy/
      FeatureFlags/
    Prefabs/
      Player/
      Companions/
      TrackSegments/
      Obstacles/
      Collectibles/
      UI/
    Scenes/
      Boot.unity
      MainMenu.unity
      Gameplay.unity
    Scripts/
      App/
      Core/
      Input/
      Gameplay/
      Track/
      Obstacles/
      Characters/
      Companions/
      Economy/
      Missions/
      Audio/
      Localization/
      Save/
      Monetization/
      UI/
      Developer/
    Tests/
      EditMode/
      PlayMode/
    Localization/
      en/
      ur/
    Documentation/
  ThirdParty/
Packages/
ProjectSettings/
```

Use assembly definitions to separate core gameplay, UI, platform integrations and tests once the project becomes large enough. Keep generated/imported content separate from hand-authored source where possible.

---

## 14. Testing and quality assurance

### 14.1 Gameplay tests

- Lane movement in all directions.
- Jump/slide timing and collision boundaries.
- Input buffering and accidental multi-swipe handling.
- Obstacle pattern validation; every generated pattern must have at least one fair solution.
- Segment pooling and long-run memory stability.
- Increasing speed and difficulty curve.
- Power-up stacking and expiry.
- Cat follow behaviour at lane changes, jumps, slides and segment transitions.
- Pause/resume and app background/resume.

### 14.2 Content tests

- All four characters fit the shared rig and animation set.
- Every outfit fits compatible body rigs and does not clip excessively.
- Optional hijab/dupatta variants render correctly in motion.
- Train/track scale is consistent across segment joins.
- Urdu strings shape correctly and remain within UI bounds.
- Every audio loop has clean transitions and acceptable loudness.

### 14.3 Device tests

- Minimum-tier and common mid-range Android hardware.
- Different aspect ratios and display densities.
- Low battery, thermal throttling and memory pressure.
- App interruption, phone call/audio focus and background/resume.
- Offline mode and network loss.
- Save corruption recovery and upgrade migration.
- Store/ad SDK unavailable, failed load and purchase cancellation paths.

### 14.4 Release gate

Do not publish until:

- No critical or high-severity crash/gameplay issue remains.
- A complete run works offline from launch to results and back to menu.
- Save migration has been tested from at least one previous version.
- All paid purchase flows have been tested through the official test track.
- Ads are disabled or configured with valid production IDs and disclosures.
- No debug menu, test product IDs or internal unlock flags are exposed in the production build.
- Visual, audio, font, model and music licences are documented.

---

## 15. Development roadmap and acceptance criteria

Build a polished vertical slice before expanding the world. Each milestone should end with a working Android build and a reviewable Git commit.

### Phase 0 — Project foundation

**Work:** create Unity project, pin editor/package versions, set up URP, Android build, Git/LFS, folder structure, input prototype, base scene and Antigravity project rules.  
**Deliverable:** blank Android app with working touch input and a documented build process.  
**Exit criteria:** clean build installs and runs on a physical Android device; no untracked generated files or unclear dependencies.

### Phase 1 — Core runner prototype

**Work:** three-lane movement, swipe input, jump, slide, camera, one test track segment, basic obstacle collision, coin collection, score and restart.  
**Deliverable:** a greybox playable runner.  
**Exit criteria:** a player can complete a 3–5 minute test run; controls feel responsive; no impossible obstacle pattern is generated.

### Phase 2 — Vertical slice: Lahore

**Work:** one polished Lahore-inspired environment, one representative train, one character, Persian cat, core audio, HUD, results screen, basic missions and coin economy.  
**Deliverable:** first visually representative Raftar Rush build.  
**Exit criteria:** the game communicates its identity within the first minute; target-device performance is measured; core loop is fun without store/ad systems.

### Phase 3 — Character and companion production

**Work:** finish four launch characters, shared rigs/animations, modular outfit slots, optional hijab/dupatta support, Persian and Ragdoll cats, companion cosmetics and selection screens.  
**Deliverable:** complete launch roster and wardrobe foundation.  
**Exit criteria:** all characters and companions are selectable, animate correctly and can be saved/loaded.

### Phase 4 — World and gameplay expansion

**Work:** Punjab countryside and Sialkot-inspired route packs; more train types; obstacle families; platform shortcut, footbridge dash, freight yard and one bonus sequence; route-specific ambience/music.  
**Deliverable:** a multi-biome playable build.  
**Exit criteria:** route packs can be selected through data/config without duplicating core gameplay code.

### Phase 5 — Full game systems

**Work:** mission catalogue, progression, unlocks, wardrobe catalogue, settings, Urdu localisation, save versioning, tutorial and accessibility polish.  
**Deliverable:** feature-complete offline game.  
**Exit criteria:** all core features function without internet and user progress survives app restarts/upgrades.

### Phase 6 — Optional monetisation and online foundations

**Work:** add owner-configurable rewarded ads and cosmetic IAP behind feature flags; add interfaces for future leaderboards/cloud save without requiring them.  
**Deliverable:** monetisation-ready internal build.  
**Exit criteria:** disabling monetisation removes all ad/store entry points; the game remains fully playable offline; test purchases/ad callbacks work in test environments.

### Phase 7 — Optimisation, QA and release

**Work:** profile low/mid/high devices, tune graphics presets, reduce build size and memory, test store compliance, localise, produce store assets and finalise licence register.  
**Deliverable:** release candidate Android App Bundle.  
**Exit criteria:** release gate in Section 14.4 is passed.

---

## 16. Antigravity development workflow

Google Antigravity should be used as an agentic development environment, not as a substitute for Unity Editor validation or device testing. Use it to plan, implement, review and test bounded tasks. Keep Unity as the source of truth for scenes, assets, imports, build settings and runtime profiling.

### 16.1 Working rules

- Begin each phase with a written implementation plan and explicit acceptance tests.
- Ask the agent to inspect the existing project before changing files.
- Give agents narrow tasks with named files/systems and constraints.
- Avoid multiple agents editing the same gameplay controller or shared configuration files simultaneously.
- Require a summary of changed files, tests run, known limitations and manual Unity steps.
- Review diffs before accepting changes; never blindly accept a large scene or project-settings rewrite.
- Have a human build and run the game in Unity on a physical phone after each milestone.
- Keep instructions, task prompts and architecture decisions in `/Documentation` or project root.

### 16.2 Suggested Antigravity agent roles

1. **Lead engineer:** owns architecture, integration and code review.
2. **Gameplay engineer:** movement, track segments, obstacles, score and missions.
3. **Tools/content engineer:** ScriptableObject workflows, asset validation, localisation and build automation.
4. **QA engineer:** EditMode/PlayMode tests, run-seed tests, bug reproduction and regression notes.
5. **Audio/content assistant:** generates music briefs and asset registers; does not silently overwrite approved audio.

These are logical task roles; they do not need to be separate autonomous agents at all times.

### 16.3 Starter project instructions for Antigravity

```text
You are the lead Unity engineer for Raftar Rush, an original Android-first 3D endless runner.
Read /Documentation/blueprint.md before making changes.
Use the pinned Unity 6 stable editor and URP package versions already in the project.
Use C# and keep systems modular. Do not copy Subway Surfers assets, branding, characters, UI or proprietary level designs.
The visual direction is expressive cartoon characters with detailed Pakistani-inspired environments.
The game must be offline-first. No online service may block the core run loop.
Do not add paid SDKs, external packages or backend services without first explaining why they are needed.
For every task: inspect the project, propose a concise plan, implement only the requested scope, add/update tests, report changed files, list Unity Editor steps, and state what still requires physical-device validation.
Do not change Unity project settings, package versions, scenes or shared configuration unless the task explicitly requires it.
```

### 16.4 Example task prompt — core movement

```text
Implement the three-lane player movement prototype described in Section 5 of the blueprint.
First inspect the existing project and report the scripts/scenes you will touch.
Create a modular PlayerController and SwipeInputController with lane changes, jump, slide, input buffering, pause handling and tunable movement values.
Do not implement monetisation, online services or final art.
Add PlayMode tests or a repeatable test harness for lane boundaries, invalid input, jump/slide state and pause/resume.
After implementation, report exact Unity Editor setup steps and any assumptions.
```

### 16.5 Example task prompt — track generation

```text
Implement the modular TrackSegmentManager described in Section 5.4.
Use reusable segment prefabs, object pooling, seeded generation and obstacle-pattern validation.
Every generated pattern must have at least one fair solution.
Start with greybox segments and placeholder obstacles. Do not create new final art assets.
Add deterministic tests using fixed run seeds and document how to reproduce a failed pattern.
Keep the generator independent from route-specific decoration.
```

### 16.6 Example task prompt — localisation

```text
Implement localisation keys and English/Urdu UI support for the current menu and HUD.
Inspect the current UI framework and choose a compatible RTL text-shaping approach before coding.
Do not simply reverse Urdu strings. Verify shaping, punctuation, mixed English/Urdu content and layout direction.
Add a language switch in Settings and persist it locally.
List the fonts/packages used and their licences. If the current UI stack cannot render Urdu correctly, stop and report the limitation with a proposed solution.
```

---

## 17. Key risks and mitigations

| Risk | Mitigation |
|---|---|
| Scope becomes too large before the game is fun | Build one polished vertical slice before more locations, characters or monetisation. |
| Generated character images are mistaken for rigged 3D assets | Treat images as references; complete modelling, retopology, UV, rig and animation production separately. |
| Visual quality overwhelms low-end devices | Create low/mid/high tiers early; profile on physical phones; use LODs, pooling and mobile-friendly shaders. |
| Urdu text appears disconnected or misaligned | Validate a proper RTL shaping solution and font at the first UI milestone. |
| Railway models or locations are inaccurate | Use multiple references and a knowledgeable review before finalising key assets. |
| Local culture becomes decorative stereotype | Research regions, vary details and review regional references; do not reduce all Pakistan to one visual style. |
| Monetisation harms user experience | Rewarded ads only by choice; cosmetics only; feature flags off by default. |
| Online feature breaks offline play | Use no-op/local implementations and never await online services for the core loop. |
| Music usage rights are unclear | Record tool, date, prompts, account terms and export licence for every track; verify commercial rights before release. |
| IP/trademark conflict | Use original title, logo, characters, UI, level layouts and assets; clear the brand before public release. |

---

## 18. Definition of the first successful playable build

The first meaningful milestone is not a large feature list. It is a polished, repeatable **Lahore vertical slice** with:

- One original playable character.
- One fully modelled Persian cat companion.
- One detailed Lahore-inspired railway environment.
- One original passenger train and a small set of obstacle types.
- Three-lane movement, swipe controls, jump, slide and collision.
- Coin collection, one power-up, score, game over and restart.
- A basic menu and run HUD.
- One original generated music loop plus a small set of sound effects.
- A working Android build that runs offline on a physical phone.
- A measured performance profile on at least one low/mid-range device.

Only after this vertical slice is fun, legible and stable should the project expand into the complete character roster, wardrobes, additional route packs, missions and monetisation.

---

## 19. Official technical references

Use these as starting points and re-check current versions and policies when implementation begins:

- [Unity 6 mobile performance optimisation](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization)
- [Unity mobile rendering optimisation](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-optimize-rendering)
- [Unity Android/mobile settings reference](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/mobile-performance-optimization/mobile-settings-reference)
- [Google Antigravity overview](https://antigravity.google/docs/overview/)
- [Google Antigravity getting-started codelab](https://codelabs.developers.google.com/getting-started-google-antigravity)
- [Google DeepMind: Lyria 4](https://blog.google/innovation-and-ai/models-and-research/google-deepmind/lyria-4/)
- [Google: Introducing Lyria 4 in Flow Music](https://blog.google/innovation-and-ai/models-and-research/google-labs/introducing-lyria-4/)
- [Unity In-App Purchasing documentation](https://docs.unity.com/en-us/iap)
- [Unity IAP supported stores](https://docs.unity.com/en-us/iap/stores-supported)
- [Google Mobile Ads rewarded ads](https://developers.google.com/admob/android/rewarded)
- [Google Play Billing release notes](https://developer.android.com/google/play/billing/release-notes)

---

## 20. Final implementation principle

**Make the first minute excellent.** The first Lahore route, first playable character, first train encounter and first cat animation must communicate the whole identity of Raftar Rush. Build the technology and asset pipeline to support expansion, but ship the first slice only when the movement feels satisfying, the environment is readable, the cat feels alive and the game works reliably offline.

# Camera & Lighting Starter Project: 7 Themes

W6 Practice: Camera & Lighting, Game Development, CADT.

One Unity project with **7 theme scenes**. Each scene has a level, theme props, a playable player and a small goal.
Every scene ships with **only 1 Main Camera and 1 Directional Light**. Students add every other camera and light.

Everything is built from Unity primitives and plain-color materials made by script. No third-party or copyrighted assets.

---

## For the lecturer: build the project (once)

1. Unity Hub › New project › **Universal 3D (URP)** template. Unity **[version]** (2022.3 LTS or Unity 6).
2. Copy the `Assets` folder from this package into the new project (merge with the existing `Assets`).
3. Menu: **Tools › Starter Projects › Build All 7 Themes**. Wait for the "All 7 theme scenes are built" message.
4. Open each scene in `Assets/Scenes` and press Play to check it.
5. Optional: delete the template's `SampleScene` and `TutorialInfo` folder.
6. Commit `Assets`, `Packages`, `ProjectSettings`, `README.md`, `.gitignore`. Do **not** commit `Library`.

You can rebuild any single theme from **Tools › Starter Projects › 0X Theme**.
Rebuilding **overwrites** that scene, so do it before students fork the project.
Layout, props and colors live in `Assets/Editor/StarterBuilder/Theme0X_*.cs`.

---

## For students

1. Fork the repo (or GitHub › Code › Download ZIP). Open it in Unity **[version]**. First import takes 5–10 minutes.
2. After the theme draw, open `Assets/Scenes/0X_YourTheme.unity` and press Play.
3. Work only in **your theme scene** and the **`Assets/Themes/0X_YourTheme`** folder.

### Controls

| Key | Action |
|---|---|
| W / S or Up / Down | Move forward / back |
| A / D or Left / Right | Turn |
| C | Switch camera (after you set up `CamSwitch`) |
| P | Toggle Perspective / Orthographic (after you set up `CamSwitch`) |

### Helper scripts (not attached): `Assets/Shared/Helpers`

| Script | Put it on | Does |
|---|---|---|
| `CamSwitch` | An empty object, drag your cameras into the list | C = next camera, P = perspective/orthographic |
| `DayNight` | Directional Light | Rotates the sun or moon |
| `LightFlicker` | A Point or Spot Light | Fire or broken-lamp flicker |

### Light sockets

Objects named **`…Socket`** (FlameSocket, LampSocket, EmberSocket, StartLightSocket…) mark where a light belongs.
Add a Point or Spot Light as a child of the socket. Materials have **emission off**: turning it on is your job.

---

## The 7 themes

| Scene | Goal | Environment | Ready for your lights and cameras |
|---|---|---|---|
| `01_HauntedTemple` | Find 3 relics, escape through the gate | L-shaped stone temple corridor, ceiling gaps for moonlight, naga statues, apsara carvings | 10 torch FlameSockets, gold relics, 2 moonlight gaps |
| `02_SecurityCamHeist` | Take the golden statue, avoid blinking lasers and the guard, exit east | Museum hall with columns, display cases, tall windows, skylight, exit room | 4 CCTV mounts, guard LampSocket, lasers on **Effects** layer |
| `03_SunriseToSunset` | Collect 5 baskets in 150 s | Rice-field village: paddies, 4 stilt houses, palms, well, dirt roads | 8 street LampSockets, 4 PorchLampSockets, house windows |
| `04_MinimapRacer` | Drive through 3 checkpoints, then the finish line (timed) | City circuit, red/white barriers, central stepped monument, buildings with window strips | Start gantry light sockets, monument LampSockets, open sky for minimap |
| `05_GlowCave` | Collect 5 crystals, rock slab opens, find the exit | Cave mouth in a cliff, tunnels, 3 chambers, underground pool, stalactites | 12 crystal clusters, open ceiling at the mouth |
| `06_BossArena` | Enter the arena (gate shuts, giant rises), collect 3 seal stones | Red sandstone approach + round walled arena with banners | 11 brazier EmberSockets, giant’s eyes, low sunset sun |
| `07_FlatWorldPuzzle` | Line up the drifting bridge in Orthographic view, reach the flag | Floating pastel sky islands, arches, floating rocks, clouds | Main camera ortho size preset to 9. Needs `CamSwitch` (P) |

### Same 9 concepts for every team

1. Projection & FOV
2. Culling Mask
3. Background (Skybox / Solid Color)
4. 2nd Camera (Depth + Viewport)
5. Directional Light
6. Point Light
7. Spot Light
8. Area Light + Emissive
9. Light Mode & Bake

Pace: cameras (1–4) by 0:50, lights (5–9) by 1:20, then bake and save.
Walls, floors and props are already marked **Static**, so baking works.

### Layers

`Player`, `Environment`, `Minimap`, `Effects` are created by the builder.
Level geometry is on **Environment**, the player on **Player**, the heist lasers on **Effects**.
**Minimap** is empty: put your minimap icons there.

---

## Project layout

```
Assets/
  Editor/StarterBuilder/   scene builders (lecturer only)
  Scenes/                  01_HauntedTemple … 07_FlatWorldPuzzle (created by the builder)
  Shared/Scripts/          player, game manager, pickups, doors, hazards
  Shared/Helpers/          CamSwitch, DayNight, LightFlicker (not attached)
  Themes/0X_Name/Materials per-theme materials (created by the builder)
```

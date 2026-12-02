# Camera & Lighting Starter Project: 7 Themes

W6 Practice: Camera & Lighting, Game Development, CADT.

One Unity project with **7 theme scenes**. Each scene has a level, theme props, a playable player and a small goal.
Every scene ships with **only 1 Main Camera and 1 Directional Light**. Students add every other camera and light.

Everything is built from Unity primitives and plain-color materials. No third-party or copyrighted assets.

---

## For the lecturer: set up the project (once)

1. Open the project in Unity **6000.3.8f1** (Unity 6.3 LTS). The project is set up for **URP** (Linear color space, materials use URP/Lit). First import takes 5-10 minutes.
2. Open each scene in `Assets/Scenes` and press Play to check it.
3. Commit `Assets`, `Packages`, `ProjectSettings`, `README.md`, `.gitignore`. Do **not** commit `Library`.

The scenes are ready to use. Layout, props and colors are saved in the scenes, prefabs and materials, so edit them directly in Unity.

---

## For students

1. Fork the repo (or GitHub › Code › Download ZIP). Open it in Unity **6000.3.8f1** (Unity Hub › Add). The project uses **URP**. First import takes 5–10 minutes.
2. After the theme draw, open `Assets/Scenes/0X_YourTheme.unity` and press Play.
3. Work only in **your theme scene** and the **`Assets/Materials/0X_YourTheme`** and **`Assets/Prefabs/0X_YourTheme`** folders.

### Controls

| Key | Action |
|---|---|
| W / S or Up / Down | Move forward / back |
| A / D or Left / Right | Turn |
| C | Switch camera (after you set up `CamSwitch`) |
| P | Toggle Perspective / Orthographic (after you set up `CamSwitch`) |

### Helper scripts (not attached): `Assets/Scripts/Helpers`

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

`Player`, `Environment`, `Minimap`, `Effects` already exist in the project.
Level geometry is on **Environment**, the player on **Player**, the heist lasers on **Effects**.
**Minimap** is empty: put your minimap icons there.

---

## Project layout

```
Assets/
  Scenes/                   01_HauntedTemple ... 07_FlatWorldPuzzle
  Textures/                 put your textures here
  Materials/0X_Name/        per-theme materials
  Models/                   put your .fbx models here
  Prefabs/0X_Name/          per-theme prop prefabs (Torch, Column, Brazier, ...)
  Scripts/Gameplay/         player, game manager, pickups, doors, hazards
  Scripts/Helpers/          CamSwitch, DayNight, LightFlicker (not attached)
  Settings/                 URP asset, renderer and default volume profile
```

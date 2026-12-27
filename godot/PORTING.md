# Porting Guide (`reference/` -> `godot/`)

Ez a dokumentum rögzíti a fokozatos átemelés sorrendjét és a fájl-leképezést a webes referenciából (`reference/`) a natív Godot 4 C# projektbe (`godot/`).

## Multiplatform alapelvek (Windows / Linux / macOS / Android)

1. **Renderelő:** `mobile` (Vulkan) + automatikus `gl_compatibility` (OpenGL 3.3) fallback — kiváló látvány (ACES, Glow, lágy PSSM 2-Splits árnyékok) és 60 FPS a modern/régi NVIDIA/Intel/AMD GPU-kon, iGPU-kon (pl. AMD FirePro W5100 Arch Linuxon `amdgpu`+RADV-val, vagy OpenGL 3.3 fallbackkel) és Android mobilokon egyaránt.
2. **Útvonalak:** Kizárólag `res://` (projekt fájlok) és `user://` (mentések, beállítások, fotók) használata; soha ne legyen hardcode-olt OS útvonal vagy `\` szeparátor.
3. **Tiszta szimulációs réteg:** A `godot/src/Sim/` mappa **nem függhet a Godot Engine-től** (`using Godot;` tilos itt). Így a teljes játéklogika függetlenül tesztelhető (`dotnet test`), és összevethető a `reference/test/*.mjs` tesztekkel.
4. **Külső függőségek:** Minden erőforrás lokálisan a projektben (offline működés, nincs CDN).

## Modul-leképezés és javasolt sorrend

| Fázis | Webes referencia (`reference/`) | Godot 4 C# cél (`godot/`) | Megjegyzés |
| --- | --- | --- | --- |
| 1. Szimuláció | `js/data.js`, `js/map.js`, `js/fleet.js`, `js/sim.js`, `js/share.js` | `src/Sim/` | Tiszta C#, 1:1 logika, unit tesztekkel |
| 2. Lokalizáció | `js/i18n.js`, `js/lang/hu.js`, `js/lang/en.js` | `src/I18n/` | Magyar / angol szövegek |
| 3. 3D világ & makett | `js/world.js`, `js/plots.js`, `js/models.js`, `js/kit.js`, `js/makett/*` | `src/World/`, `shaders/` | Procedurális mesh-ek (`SurfaceTool` / `ArrayMesh` / `MultiMesh`) |
| 4. Élővilág & effektek | `js/life.js`, `js/folk.js`, `js/wild.js`, `js/fx.js`, `js/post.js` | `src/World/`, `shaders/` | Állatok, szomszédok, időjárás, utófeldolgozás |
| 5. Kamera & fotó | `js/camera.js`, `js/photo.js`, `js/thumbs.js` | `src/World/`, `src/Ui/` | Szabad, követő, filmes, séta kamera + fotó mentés (`user://`) |
| 6. Hang & zene | `js/audio.js`, `js/music.js` | `src/Audio/` | `AudioStreamGenerator` vagy előre renderelt OGG/WAV |
| 7. Felület | `js/ui.js`, `js/guide.js`, `js/minimap.js`, `index.html`, `css/style.css` | `src/Ui/`, `scenes/` | Godot `Control` node-ok, HUD, panelek |

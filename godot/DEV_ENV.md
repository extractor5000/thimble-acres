# Fejlesztői környezet és hardver-profil (Arch Linux / Windows)

## Referencia fejlesztői gép (PLAN 1.4 & 1.9)
- **OS:** Arch Linux
- **CPU:** Intel Core i3-4170 (2 mag / 4 szál)
- **RAM:** 12 GB DDR3
- **Tárhely:** HDD
- **GPU:** AMD FirePro W5100 4 GB (GCN 1.1 / Bonaire)

## GPU & Renderelő profilok (PLAN 1.4)
- **Alapértelmezett:** Godot 4 `Mobile` (Vulkan) + automatikus `OpenGL 3.3` fallback (`rendering_device/fallback_to_opengl3=true`).
- **Arch Linux FirePro W5100 Vulkan (`amdgpu` + Mesa RADV):**
  - Kernel paraméterek (GCN 1.1 `amdgpu` engedélyezése `radeon` helyett):
    `radeon.cik_support=0 amdgpu.cik_support=1`
  - Szükséges csomagok: `mesa`, `vulkan-radeon`, `vulkan-icd-loader`
- **OpenGL 3.3 fallback (ha Vulkan nem elérhető):**
  ```bash
  godot-mono --rendering-driver opengl3 --path godot
  ```
- **Textúra-tömörítés:** Desktop `S3TC/BPTC` + Android `ETC2/ASTC` engedélyezve a `project.godot`-ban.
- **Debug overlay:** Játék közben `F3` billentyűvel kapcsolható (FPS, frametime ms, statikus memória, GPU).

## HDD-barát build és IDE tippek (PLAN 1.9)
- A `.vscode/settings.json` kizárja a `.godot/`, `bin/`, `obj/` és `reference/node_modules/` mappákat a fájlfigyelőből és keresésből.
- Inkrementális teszteléshez futtasd közvetlenül a pure C# tesztprojektet (Godot nélkül, < 5 mp):
  ```bash
  ./scripts/check.sh
  ```
- Izolált 3D alrendszer-teszteléshez használd a `godot/scenes/DevSandbox.tscn` jelenetet.

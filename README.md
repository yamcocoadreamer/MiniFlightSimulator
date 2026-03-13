# ✈️ Mini Flight Simulator

A real-time flight simulator built with **Unity 6** and **URP**, 
developed as a portfolio project demonstrating skills relevant 
to aeronautical simulation software development.

![Unity](https://img.shields.io/badge/Unity-6000.x-black?logo=unity)
![URP](https://img.shields.io/badge/Pipeline-URP-blue)
![C#](https://img.shields.io/badge/Language-C%23-purple)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 🎮 Controls

| Input | Action |
|-------|--------|
| `W / S` | Pitch (nose up / down) |
| `A / D` | Roll (bank left / right) |
| `Q / E` | Yaw (rudder) |
| `Left Shift` | Increase throttle |
| `Left Ctrl` | Decrease throttle |
| `Tab` | Cycle camera mode |
| `F3` | Toggle performance monitor |

---

## 🏗️ Architecture
```
Assets/MiniFlightSimulator/
├── Scripts/
│   ├── Aircraft/        # Flight physics, camera system
│   ├── Core/            # GameManager, InputReader, PerformanceMonitor
│   ├── Environment/     # Procedural terrain, chunk streaming
│   ├── Rendering/       # Atmosphere, frustum culling
│   └── UI/              # HUD controller
├── Materials/           # PBR materials
├── Shaders/             # Shader Graph assets
├── Prefabs/             # Reusable prefabs
├── Scenes/              # MainFlight scene
└── Art/                 # Textures, models
```

All scripts use the `MiniFlightSimulator` namespace with 
domain-driven sub-namespaces (`Aircraft`, `Core`, `Environment`...).

---

## ✈️ Flight Model

The aircraft uses a **simplified aerodynamic model** designed 
for real-time simulation:

- **Thrust** with engine spool time (Lerp-based lag)
- **Lift** calculated from airspeed and angle of attack
- **Drag** proportional to velocity squared
- **Stall simulation** — lift degrades beyond critical AoA
- **Control effectiveness** scales with airspeed

---

## 🌍 Procedural Terrain

- Infinite terrain via **dynamic chunk streaming**
- **Octave Perlin Noise** (3 layers) for natural-looking heightmap
- **3-level LOD system**: 64 / 32 / 16 vertices per chunk
- **Object pooling** on chunks — zero runtime allocation
- Chunks loaded/unloaded on chunk boundary crossing

---

## 🎨 Rendering

- **Universal Render Pipeline (URP)** with custom settings
- **Post Processing**: Bloom, ACES Tonemapping, 
  Color Grading, Vignette
- **Atmospheric fog**: density and color interpolated by altitude
- **Height-based terrain shader** (Shader Graph): 
  grass → rock → snow gradient
- **Frustum culling**: MeshRenderer disabled for off-screen chunks

---

## ⚡ Performance

| System | Optimization |
|--------|-------------|
| Terrain | 3-level LOD + chunk pooling |
| Rendering | Frustum culling every 5 frames |
| Memory | Zero GC alloc in hot paths |
| Shadows | Distance 300m, 2 cascades |
| MSAA | 2x |

Real-time monitor (F3): FPS / frame time / memory usage.

---

## 🛠️ Tech Stack

- **Engine**: Unity 6 (6000.x)
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Language**: C# with namespace architecture
- **Shaders**: Shader Graph (URP Lit)
- **Version Control**: Git with Conventional Commits

---

## 📁 Project Structure Decisions

| Decision | Rationale |
|----------|-----------|
| Namespace per domain | Avoids conflicts, mirrors DDD patterns |
| InputReader singleton | Decouples input source from consumers |
| TerrainChunk pooling | Eliminates GC pressure from mesh creation |
| Conventional Commits | Enables changelog generation, team-readable |
| URP over HDRP | Performance/quality balance for real-time sim |

---

## 🚀 Getting Started

**Requirements**: Unity 6 (6000.x) with Universal 3D template
```bash
git clone https://github.com/YOUR_USERNAME/MiniFlightSimulator.git
```

1. Open project in **Unity Hub**
2. Open scene `Assets/MiniFlightSimulator/Scenes/MainFlight`
3. Press **Play**

---

## 📸 Screenshots

Screenshot 1 — Vue d'ensemble terrain
![alt text](image.png)

Screenshot 2 — Vue cockpit
![alt text](image-3.png)

Screenshot 3 — Haute altitude vue d'ensemble et vue cockpit
![alt text](image-1.png)
![alt text](image-2.png)

Screenshot 4 — Vue orbite
![alt text](image-4.png)

Screenshot 5 — Performance Monitor

*see Controls section to explore the simulator.*

---

## 👤 Author

**Marine AIRAULT**  
Unity Developer  
[LinkedIn](https://www.linkedin.com/in/marine-airault/) · [GitHub](#)

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.
```

---
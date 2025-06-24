# Unity Logic Backend for WebGL

This project uses Unity primarily as a **logic engine** for handling 2D grid-based tilemaps, pathfinding, collision detection, and avatar movement. It is designed to be embedded in a **WebGL environment**, with scenes and actions controlled externally via JavaScript.

---

## 📦 Features

- ✅ Lightweight Unity build used as a backend logic layer.
- 🎯 External control via JavaScript (scene loading, movement, triggers).
- 🧠 MoonSharp Lua interpreter support for user scripting.
- 🧱 Dynamic tilemap parsing for start/end/collision logic.
- 🎮 Avatar control & simulation replay system.

---

## 🧩 Technologies Used

- **Unity** (tested in 2021+)
- **WebGL** build target
- **MoonSharp** (Lua interpreter)
- **Custom Scene Loader** with additive loading
- **JavaScript ↔ Unity WebGL Bridge**

---

## 🚀 Getting Started

### 🛠 Requirements

- Unity 2021+ (LTS recommended)
- WebGL build support
- Node.js or any HTTP server (to serve WebGL builds)

---

### 🧪 Run in Editor

To test in the Unity Editor:

1. Open `Assets/Scenes/Base.unity`.
2. Press Play.
3. The default level will be loaded via `GameLogicManager`.

---

### 🌐 Run in WebGL

To run in the browser:

1. Build the project with `WebGL` as the target.
2. Serve the `Build/` folder using a local server:
   ```bash
   npx serve Build/
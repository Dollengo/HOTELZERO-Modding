# Assets and Resources Modding

HOTELZERO features a protected PCK export structure. To allow creators to introduce new visual and acoustic assets without tampering with internal package cryptography, the engine provides `ModAssetLoader`.

---

## 1. Supported Asset Formats

| Asset Type | Supported File Formats | Loader Method |
|---|---|---|
| Textures | `.png`, `.jpg`, `.jpeg`, `.webp` | `ModAssetLoader.LoadTexture(path)` |
| Audio | `.ogg` (Vorbis), `.mp3`, `.wav` | `ModAssetLoader.LoadAudio(path)` |
| 3D Models | `.gltf`, `.glb`, `.fbx` | `ModAssetLoader.Load3DModel(path)`, `ModAssetLoader.LoadFbxModel(path)`, `ModAssetLoader.LoadGltfModel(path)` |

---

## 2. Loading External Textures

```csharp
using Godot;
using HotelZero.Modding;

string filePath = System.IO.Path.Combine(context.ModDirectory, "assets/textures/custom_wall.png");
Texture2D? texture = ModAssetLoader.LoadTexture(filePath);

if (texture != null)
{
    // Apply texture to materials or UI
    material.AlbedoTexture = texture;
}
```

---

## 3. Loading External Audio Streams

```csharp
string audioPath = System.IO.Path.Combine(context.ModDirectory, "assets/audio/spooky_ambient.ogg");
AudioStream? stream = ModAssetLoader.LoadAudio(audioPath);

if (stream != null)
{
    var player = new AudioStreamPlayer();
    player.Stream = stream;
    AddChild(player);
    player.Play();
}
```

---

## 4. Loading External 3D Models (`.glb`, `.gltf`, `.fbx`)

HOTELZERO supports loading industry-standard 3D formats at runtime. GLTF/GLB models are parsed using Godot's built-in `GltfDocument`, and FBX models are parsed natively using `FbxDocument` (built on `ufbx`):

```csharp
// Load GLTF / GLB model
string gltfPath = System.IO.Path.Combine(context.ModDirectory, "assets/models/statue.glb");
Node3D? gltfInstance = ModAssetLoader.LoadGltfModel(gltfPath);

// Load FBX model
string fbxPath = System.IO.Path.Combine(context.ModDirectory, "assets/models/prop.fbx");
Node3D? fbxInstance = ModAssetLoader.LoadFbxModel(fbxPath);

// Or load automatically based on file extension (.glb, .gltf, .fbx):
Node3D? autoModel = ModAssetLoader.Load3DModel(modelPath);

// Through the instance loader via IModContext:
Node3D? contextModel = context.Assets.LoadModel("assets/models/statue.fbx");

if (autoModel != null)
{
    GetParent().AddChild(autoModel);
    autoModel.GlobalPosition = new Vector3(0, 0, -5);
}
```

---

## 5. Security & Isolation
External assets are loaded from memory buffers or file streams within the mod's extracted folder (`user://Mods/Installed/<mod_id>/`). They cannot overwrite internal `res://` assets or access private export keys.

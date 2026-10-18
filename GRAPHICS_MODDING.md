# HOTELZERO Graphics Modding API

HOTELZERO includes a native graphics customization API for mod developers. Through `IModGraphicsService`, mods can inject post-processing profiles, customize lighting, tonemapping, and volumetric fog, and register custom shader or material overrides with automatic, safe lifecycle cleanup.

---

## 1. Overview & Architecture

The graphics API is accessible via `IModGraphicsService` (available through `ModGraphicsService.Instance` or service registration).

### Core Features
- **Post-Processing Profiles**: Define high-level lighting, bloom, tonemapping, and exposure presets using `ModGraphicsProfile`.
- **Shader & Material Overrides**: Safely replace game shaders and materials using resource path intercepts (e.g. `res://Shaders/...`).
- **Dynamic Scene Injection**: Changes can be applied immediately to the active scene without reloading via `RefreshActiveEnvironment(SceneTree)`.
- **Safe Lifecycle Unload**: When a mod is unloaded or disabled, `UnregisterAllForMod(modId)` removes all modifications and restores default rendering settings.

---

## 2. ModGraphicsProfile Reference

A `ModGraphicsProfile` defines optional post-processing and lighting overrides. Any property left `null` will not override the game's default rendering settings.

```csharp
public class ModGraphicsProfile
{
    public string ModId { get; set; }
    public string Name { get; set; }
    public int Priority { get; set; } // Higher priority profiles override lower ones

    // Glow / Bloom
    public bool? GlowEnabled { get; set; }
    public float? GlowIntensity { get; set; }
    public float? GlowBloom { get; set; }
    public float? GlowHdrThreshold { get; set; }

    // Tonemap & Exposure
    public float? TonemapExposure { get; set; }
    public Godot.Environment.ToneMapper? TonemapMode { get; set; } // Linear, Reinhard, Filmic, Aces
    public float? TonemapWhite { get; set; }

    // Color Adjustments
    public bool? AdjustmentEnabled { get; set; }
    public float? AdjustmentBrightness { get; set; }
    public float? AdjustmentContrast { get; set; }
    public float? AdjustmentSaturation { get; set; }
    public Texture2D ColorCorrectionTexture { get; set; }

    // Volumetric Fog & Lighting
    public bool? VolumetricFogEnabled { get; set; }
    public float? VolumetricFogDensity { get; set; }
    public Color? VolumetricFogAlbedo { get; set; }
    public Color? AmbientLightColor { get; set; }
    public float? AmbientLightEnergy { get; set; }
}
```

---

## 3. Registering a Graphics Profile

To register a graphics profile, instantiate `ModGraphicsProfile` during `OnLoad`:

```csharp
using Godot;
using HotelZero.Modding;

public class CinematicLightingMod : IMod
{
    private IModContext _context;
    private const string ModId = "cinematic_lighting";

    public void OnLoad(IModContext context)
    {
        _context = context;

        var profile = new ModGraphicsProfile(ModId, "Cinematic Horror Atmosphere")
        {
            Priority = 10,

            // Cinematic ACES Tonemapping and Exposure
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            TonemapExposure = 1.15f,

            // Subtle Atmospheric Bloom
            GlowEnabled = true,
            GlowBloom = 0.20f,
            GlowIntensity = 0.85f,
            GlowHdrThreshold = 1.0f,

            // Desaturated Cold Color Grading
            AdjustmentEnabled = true,
            AdjustmentBrightness = 1.02f,
            AdjustmentContrast = 1.10f,
            AdjustmentSaturation = 0.82f,

            // Dense Volumetric Fog
            VolumetricFogEnabled = true,
            VolumetricFogDensity = 0.04f,
            VolumetricFogAlbedo = new Color(0.12f, 0.14f, 0.18f)
        };

        var graphicsService = ModGraphicsService.Instance;
        graphicsService.RegisterProfile(profile);

        // If in-game, apply immediately to active scene
        if (Engine.GetMainLoop() is SceneTree tree)
        {
            graphicsService.RefreshActiveEnvironment(tree);
        }

        context.Logger.Info("Cinematic graphics profile registered successfully.");
    }

    public void OnUnload()
    {
        // Cleanly unregister all overrides and restore baseline graphics
        var graphicsService = ModGraphicsService.Instance;
        graphicsService.UnregisterAllForMod(ModId);

        if (Engine.GetMainLoop() is SceneTree tree)
        {
            graphicsService.RefreshActiveEnvironment(tree);
        }

        _context?.Logger.Info("Cinematic graphics profile unloaded.");
    }
}
```

---

## 4. Shader & Material Overrides

Mods can intercept existing game materials and shaders at runtime:

```csharp
// Register a custom window rain shader override
var rainShader = GD.Load<Shader>("res://Mods/MyMod/RainDistortion.gdshader");
ModGraphicsService.Instance.RegisterShaderOverride(
    modId: "my_rain_mod",
    targetResPath: "res://Shaders/RainyWindow.gdshader",
    shader: rainShader
);

// Register a custom metallic door material override
var doorMat = GD.Load<Material>("res://Mods/MyMod/RustyDoor.tres");
ModGraphicsService.Instance.RegisterMaterialOverride(
    modId: "my_texture_mod",
    targetResPath: "res://Materials/HotelDoor.tres",
    material: doorMat
);
```

When the game requests or checks materials, `ModGraphicsService.GetShaderOverride(...)` or `GetMaterialOverride(...)` returns the custom asset if registered.

---

## 5. Base Game Texture & Sprite Overrides

Modders can easily replace base game 2D sprites, HUD icons, and 3D surface textures:

```csharp
// Load replacement texture from mod directory
var customCarpet = context.AssetLoader.LoadTexture("textures/luxury_carpet.png");

// Register override for official base game texture
context.Graphics.RegisterTextureOverride(
    modId: context.Manifest.Id,
    targetResPath: "res://Textures/Corridor_Carpet.png",
    texture: customCarpet
);

// Apply overrides recursively across active 2D and 3D scene nodes
if (Engine.GetMainLoop() is SceneTree tree && tree.Root != null)
{
    context.Graphics.ApplyTextureOverrides(tree.Root);
}
```

---

## 6. Texture Filtering for Canvas and 3D Sprites

Mods can switch texture filtering modes globally or per subtree to achieve retro pixel-art visuals (`Nearest`) or smooth high-definition visuals (`Linear`):

### 6.1 CanvasItem Filtering (UI, 2D Sprites, TextureRect)
```csharp
// Set global 2D / UI filter mode to Nearest for a retro pixel-art aesthetic
context.Graphics.SetGlobalCanvasTextureFilter(CanvasItem.TextureFilterEnum.Nearest);

// Or restore smooth linear filtering
context.Graphics.SetGlobalCanvasTextureFilter(CanvasItem.TextureFilterEnum.Linear);
```

### 6.2 3D Sprites & Mesh Materials Filtering
```csharp
// Set global 3D sprite and mesh material texture filter mode
context.Graphics.SetGlobalSprite3DTextureFilter(BaseMaterial3D.TextureFilterEnum.Nearest);
```

### 6.3 Recursive Subtree Application
Apply filtering directly to active scene nodes, CanvasItems, Sprite3Ds, and MeshInstance3D materials:

```csharp
if (Engine.GetMainLoop() is SceneTree tree && tree.Root != null)
{
    // Apply configured global filters
    context.Graphics.ApplyTextureFilters(tree.Root);

    // Or explicitly specify overrides:
    context.Graphics.ApplyTextureFilters(
        tree.Root,
        canvasFilter: CanvasItem.TextureFilterEnum.Nearest,
        sprite3DFilter: BaseMaterial3D.TextureFilterEnum.Nearest
    );
}
```

---

## 7. Performance Guidelines

1. **Avoid Frequent Allocations**: Register your profiles once during `OnLoad`. Avoid creating new `ModGraphicsProfile` instances in `_Process` or `_PhysicsProcess`.
2. **Volumetric Fog Cost**: Keep `VolumetricFogDensity` moderate. High-density volumetric fog combined with multiple point lights can impact lower-spec GPUs.
3. **Texture References**: When using `ColorCorrectionTexture` (LUTs), ensure the texture is pre-loaded or compressed as `.ctex` / `.png`.
4. **Clean Unloading**: Always call `graphicsService.UnregisterAllForMod(modId)` inside your mod's `OnUnload()` to ensure zero memory leaks and prevent persistent graphical artifacts when players return to the main menu.

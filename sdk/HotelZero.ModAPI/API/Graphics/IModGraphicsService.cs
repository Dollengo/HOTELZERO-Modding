using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Public service interface for graphical customization in mods.
    /// Supports safe shader overrides, material overrides, post-processing, exposure, and bloom.
    /// </summary>
    public interface IModGraphicsService
    {
        /// <summary>
        /// Registers a post-processing and lighting graphics profile for a mod.
        /// </summary>
        void RegisterProfile(ModGraphicsProfile profile);

        /// <summary>
        /// Gets a registered graphics profile by mod ID or profile name.
        /// </summary>
        ModGraphicsProfile GetProfile(string key);

        /// <summary>
        /// Gets the number of currently active graphics profiles.
        /// </summary>
        int ActiveProfilesCount { get; }

        /// <summary>
        /// Unregisters a mod's graphics profile and restores original pipeline settings.
        /// </summary>
        void UnregisterProfile(string modId);

        /// <summary>
        /// Registers a custom shader override for a standard game resource path (e.g. "res://Shaders/RainyWindow.gdshader").
        /// </summary>
        void RegisterShaderOverride(string modId, string targetResPath, Shader shader);

        /// <summary>
        /// Gets an active shader override if registered.
        /// </summary>
        Shader GetShaderOverride(string targetResPath);

        /// <summary>
        /// Registers a custom material override for a standard game resource path.
        /// </summary>
        void RegisterMaterialOverride(string modId, string targetResPath, Material material);

        /// <summary>
        /// Gets an active material override if registered.
        /// </summary>
        Material GetMaterialOverride(string targetResPath);

        /// <summary>
        /// Applies active mod graphics profiles to a Godot Environment instance.
        /// </summary>
        void ApplyToEnvironment(Godot.Environment environment);

        /// <summary>
        /// Finds the active WorldEnvironment in the scene and applies all active mod graphic profiles.
        /// </summary>
        void RefreshActiveEnvironment(SceneTree tree);

        /// <summary>
        /// Registers a custom texture or sprite override for a standard game resource path (e.g. "res://Textures/Poster.png" or "res://Images/HUD/Crosshair.png").
        /// </summary>
        void RegisterTextureOverride(string modId, string targetResPath, Texture2D texture);

        /// <summary>
        /// Gets an active texture override if registered.
        /// </summary>
        Texture2D GetTextureOverride(string targetResPath);

        /// <summary>
        /// Applies active texture and material overrides recursively to all nodes in the given subtree.
        /// </summary>
        void ApplyTextureOverrides(Node rootNode);

        /// <summary>
        /// Sets global texture filtering for CanvasItems (UI, Sprite2D, TextureRect) - e.g. Nearest (retro pixel art) or Linear (smooth).
        /// </summary>
        void SetGlobalCanvasTextureFilter(CanvasItem.TextureFilterEnum? filter);

        /// <summary>
        /// Gets current global canvas texture filter.
        /// </summary>
        CanvasItem.TextureFilterEnum? GetGlobalCanvasTextureFilter();

        /// <summary>
        /// Sets global texture filtering for Sprite3D nodes, animated 3D sprites, and 3D materials.
        /// </summary>
        void SetGlobalSprite3DTextureFilter(BaseMaterial3D.TextureFilterEnum? filter);

        /// <summary>
        /// Gets current global Sprite3D texture filter.
        /// </summary>
        BaseMaterial3D.TextureFilterEnum? GetGlobalSprite3DTextureFilter();

        /// <summary>
        /// Applies texture filtering settings recursively to all CanvasItems, Sprite2Ds, Sprite3Ds, and 3D mesh materials in the given subtree.
        /// </summary>
        void ApplyTextureFilters(Node rootNode, CanvasItem.TextureFilterEnum? canvasFilter = null, BaseMaterial3D.TextureFilterEnum? sprite3DFilter = null);

        /// <summary>
        /// Unregisters all shaders, materials, and profiles for a mod upon unload.
        /// </summary>
        void UnregisterAllForMod(string modId);
    }
}

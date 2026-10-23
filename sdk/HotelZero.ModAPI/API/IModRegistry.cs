using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Central registration point for mods to extend HOTELZERO.
    /// Tracks registrations by ModId so all hooks and overrides are cleanly removed on unload.
    /// </summary>
    public interface IModRegistry
    {
        /// <summary>
        /// Registers a gameplay extension hook.
        /// </summary>
        void RegisterHook(string modId, IGameplayHook hook);

        /// <summary>
        /// Unregisters a specific gameplay hook.
        /// </summary>
        void UnregisterHook(string modId, IGameplayHook hook);

        /// <summary>
        /// Registers a texture override for a game resource path (e.g. "res://Textures/Vignette.png").
        /// </summary>
        void RegisterTextureOverride(string modId, string targetResPath, Texture2D texture);

        /// <summary>
        /// Registers an audio override for a game sound effect or soundtrack.
        /// </summary>
        void RegisterAudioOverride(string modId, string targetResPath, AudioStream audio);

        /// <summary>
        /// Registers a custom enemy scene for spawning.
        /// </summary>
        void RegisterCustomEnemy(string modId, string enemyId, PackedScene enemyScene);

        /// <summary>
        /// Registers a custom item with usage handler.
        /// </summary>
        void RegisterCustomItem(string modId, string itemId, string displayName, Texture2D icon, Action<CharacterBody3D> onUse);

        /// <summary>
        /// Automatically unregisters and cleans up all hooks, overrides, and resources registered by a mod.
        /// </summary>
        void UnregisterAllForMod(string modId);

        /// <summary>
        /// Gets an overridden texture if one is registered by an active mod.
        /// </summary>
        Texture2D GetTextureOverride(string targetResPath);

        /// <summary>
        /// Gets an overridden audio stream if one is registered by an active mod.
        /// </summary>
        AudioStream GetAudioOverride(string targetResPath);

        /// <summary>
        /// Gets all registered hooks of a given type, pre-sorted by priority, with zero allocations.
        /// </summary>
        IReadOnlyList<T> GetHooks<T>() where T : class, IGameplayHook;

        /// <summary>
        /// Returns true if at least one hook of the specified type is registered. O(1) lock-free check.
        /// </summary>
        bool HasHooks<T>() where T : class, IGameplayHook;
    }
}

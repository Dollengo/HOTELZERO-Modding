using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Service for registering and spawning interactable NPC scenes, text panels, dialogue systems, and mission boards.
    /// In HOTELZERO, NPCs are interactable Godot scenes with prompt icons that open text/dialogue panels upon interaction.
    /// </summary>
    public interface IModNpcService
    {
        /// <summary>
        /// Registers an interactable NPC scene definition.
        /// </summary>
        void RegisterNpc(ModNpcDefinition npc);

        /// <summary>
        /// Registers a simple text-panel NPC (an interactable scene that displays dialogue text when clicked/interacted with).
        /// </summary>
        ModNpcDefinition RegisterSimpleTextNpc(string npcId, string displayName, string text, PackedScene visualScene = null, string promptText = "Talk");

        /// <summary>
        /// Unregisters an NPC by ID.
        /// </summary>
        void UnregisterNpc(string npcId);

        /// <summary>
        /// Spawns an interactable NPC scene with prompt trigger/icon into the currently active 3D scene.
        /// </summary>
        Node3D SpawnNpc(string npcId, Vector3 globalPosition, Transform3D? transform = null);

        /// <summary>
        /// Opens the dialogue or text panel for an NPC with the specified player node.
        /// </summary>
        void OpenDialogue(string npcId, Node3D player);

        /// <summary>
        /// Opens an interactive mission board UI panel for the player.
        /// </summary>
        void OpenMissionBoard(ModMissionPanelDefinition board, Node3D player);

        /// <summary>
        /// Closes any active mod dialogue, text, or mission UI panels.
        /// </summary>
        void CloseActiveUiPanels();

        /// <summary>
        /// Retrieves an NPC definition by ID.
        /// </summary>
        ModNpcDefinition GetNpc(string npcId);

        /// <summary>
        /// Returns all registered NPCs.
        /// </summary>
        IEnumerable<ModNpcDefinition> GetAllNpcs();

        /// <summary>
        /// Unregisters all NPCs registered by a mod.
        /// </summary>
        void UnregisterAllForMod(string modId);
    }
}

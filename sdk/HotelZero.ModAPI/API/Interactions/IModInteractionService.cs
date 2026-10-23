using System;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Service for creating and registering interactive objects, terminals, doors, and triggers.
    /// </summary>
    public interface IModInteractionService
    {
        /// <summary>
        /// Registers a custom interactable object into the global interaction manager.
        /// </summary>
        void RegisterInteractable(IModInteractable interactable);

        /// <summary>
        /// Unregisters an interactable object by its unique ID.
        /// </summary>
        void UnregisterInteractable(string interactableId);

        /// <summary>
        /// Utility factory to create and attach an interactive Area3D with prompt and collision shape to any parent node.
        /// </summary>
        Area3D CreateInteractableArea(Node3D parent, string prompt, Action<Node3D> onInteract, float radius = 2.5f);

        /// <summary>
        /// Attaches an official HOTELZERO InteractableIcon billboard and interaction trigger to any 3D node.
        /// Enables creating custom characters, objects, notes, lore terminals, and examine triggers without an NPC API.
        /// </summary>
        Node3D AttachInteractableIcon(Node3D parent, Vector3 localOffset, string prompt = "Interact", Action<Node3D> onInteract = null, float radius = 2.5f);

        /// <summary>
        /// Unregisters all interactables registered by a specific mod.
        /// </summary>
        void UnregisterAllForMod(string modId);
    }

    /// <summary>
    /// Represents an interactable world entity (e.g. NPC, quest board, secret door, terminal).
    /// </summary>
    public interface IModInteractable
    {
        string Id { get; }
        string ModId { get; }
        string PromptText { get; }
        float InteractionDistance { get; }
        float HoldDuration { get; }
        bool IsEnabled { get; }
        Node3D RootNode { get; }
        void OnInteract(Node3D interactor);
    }

    /// <summary>
    /// Lightweight concrete interactable implementation.
    /// </summary>
    public class ModInteractableObject : IModInteractable
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ModId { get; set; } = string.Empty;
        public string PromptText { get; set; } = "Press [E] to Interact";
        public float InteractionDistance { get; set; } = 2.5f;
        public float HoldDuration { get; set; } = 0.0f;
        public bool IsEnabled { get; set; } = true;
        public Node3D RootNode { get; set; }
        public Action<Node3D> OnInteractCallback { get; set; }

        public void OnInteract(Node3D interactor)
        {
            if (IsEnabled)
            {
                OnInteractCallback?.Invoke(interactor);
            }
        }
    }
}

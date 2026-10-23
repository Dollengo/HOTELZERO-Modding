using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Status of a custom mod mission/quest.
    /// </summary>
    public enum MissionStatus
    {
        Available,
        Active,
        Completed,
        Failed,
        TurnedIn
    }

    /// <summary>
    /// Represents a single interactive choice / button in a dialogue panel.
    /// </summary>
    public class ModDialogueChoice
    {
        public string Text { get; set; } = string.Empty;
        public string TargetNodeId { get; set; } = string.Empty;
        public Action<Node3D> OnSelected { get; set; }
        public Func<Node3D, bool> Condition { get; set; }
        public bool ClosesDialogue { get; set; } = false;
    }

    /// <summary>
    /// Represents a single speech node in an NPC dialogue tree.
    /// </summary>
    public class ModDialogueNode
    {
        public string NodeId { get; set; } = "start";
        public string SpeakerName { get; set; } = string.Empty;
        public string MessageText { get; set; } = string.Empty;
        public Texture2D SpeakerAvatar { get; set; }
        public AudioStream VoiceAudio { get; set; }
        public List<ModDialogueChoice> Choices { get; set; } = new();
    }

    /// <summary>
    /// Hierarchical dialogue tree for NPCs.
    /// </summary>
    public class ModDialogueTree
    {
        public string InitialNodeId { get; set; } = "start";
        public Dictionary<string, ModDialogueNode> Nodes { get; set; } = new();

        public ModDialogueNode GetNode(string nodeId)
        {
            if (Nodes.TryGetValue(nodeId, out var node))
            {
                return node;
            }
            return null;
        }

        public void AddNode(ModDialogueNode node)
        {
            if (node != null && !string.IsNullOrEmpty(node.NodeId))
            {
                Nodes[node.NodeId] = node;
            }
        }
    }

    /// <summary>
    /// A single mission item presented on an NPC's quest/mission board.
    /// </summary>
    public class ModMissionItem
    {
        public string MissionId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ObjectiveDescription { get; set; } = string.Empty;
        public int CurrentProgress { get; set; } = 0;
        public int TargetProgress { get; set; } = 1;
        public MissionStatus Status { get; set; } = MissionStatus.Available;
        public Texture2D Icon { get; set; }
        public Action<Node3D> OnAccepted { get; set; }
        public Action<Node3D> OnTurnedIn { get; set; }
        public Func<Node3D, bool> CanAccept { get; set; }
        public Func<Node3D, bool> IsObjectiveMet { get; set; }
    }

    /// <summary>
    /// Interactive mission board panel definition.
    /// </summary>
    public class ModMissionPanelDefinition
    {
        public string PanelId { get; set; } = string.Empty;
        public string HeaderTitle { get; set; } = "Missions & Quests";
        public List<ModMissionItem> Missions { get; set; } = new();
        public Action<Node3D> OnPanelClosed { get; set; }
    }

    /// <summary>
    /// Definition for an interactable NPC in HOTELZERO.
    /// In HOTELZERO, NPCs are lightweight interactable scenes (a 3D model/prop or character scene
    /// with an interactable trigger/icon) that open text panels, dialogue trees, or mission boards
    /// upon player interaction, rather than complex autonomous AI classes.
    /// </summary>
    public class ModNpcDefinition
    {
        public string NpcId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "NPC";
        public string PromptText { get; set; } = "Talk";
        public bool ShowInteractIcon { get; set; } = true;
        public string Faction { get; set; } = "Neutral";
        public Vector3 DefaultPosition { get; set; } = Vector3.Zero;
        public Vector3 DefaultRotation { get; set; } = Vector3.Zero;
        public PackedScene VisualScene { get; set; }
        public string VisualScenePath { get; set; }
        public Texture2D Portrait { get; set; }
        public ModDialogueTree DialogueTree { get; set; }
        public ModMissionPanelDefinition MissionBoard { get; set; }
        public float InteractionRadius { get; set; } = 2.5f;
        public bool HasSpeechBubble { get; set; } = true;
        public Action<Node3D> OnNpcInteracted { get; set; }
    }
}

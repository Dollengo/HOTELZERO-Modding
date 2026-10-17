# Story, Dialogue, and Game Events

HOTELZERO exposes global game lifecycle events via `IGameEventHook`, enabling narrative mods, custom radio broadcasts, and objective triggers.

---

## 1. Subscribing to Game Lifecycle Events

Implement `IGameEventHook` to react to key gameplay transitions:

```csharp
using Godot;
using HotelZero.Modding.API.Hooks;

public class NarrativeEventHook : IGameEventHook
{
    public string ModId { get; }
    public int Priority => 0;

    public NarrativeEventHook(string modId) => ModId = modId;

    public void OnSessionStarted(string sessionId)
    {
        GD.Print($"[StoryMod] New investigation session started: {sessionId}");
        // Trigger opening voice line or narrative subtitle
    }

    public void OnFloorChanged(int newFloor)
    {
        GD.Print($"[StoryMod] Player descended to Floor {newFloor}");
        if (newFloor == 13)
        {
            // Trigger ominous lore whisper or radio static
        }
    }

    public void OnPlayerSpawned(Node3D player)
    {
        // Attach story trackers or diary item
    }

    public void OnPlayerDied(Node3D player, string cause)
    {
        GD.Print($"[StoryMod] Player perished due to: {cause}");
    }

    public void OnSessionEnded(string sessionId, bool completed)
    {
        GD.Print($"[StoryMod] Session ended. Escaped: {completed}");
    }
}
```

---

## 2. Audio Broadcasts and Radio Static
To play custom voice recordings or dialogues:
1. Place audio files in `.ogg` or `.mp3` format inside `assets/audio/`.
2. Load the audio stream at runtime using `ModAssetLoader.LoadAudio()`.
3. Play it via Godot's `AudioStreamPlayer3D` or `AudioStreamPlayer`.

---

## 3. Interactable Scenes (NPCs, Text Panels & Mission Boards)

> [!NOTE]
> In HOTELZERO, **NPCs are lightweight interactable scenes** (a Godot scene containing a character, prop, or terminal visual with an interactable prompt icon), rather than complex AI agent classes. When the player presses **E** near the scene, it opens customizable text panels, branching dialogue trees, or mission boards.

### Simple Text Panel NPC
To quickly create an interactable scene that displays text when clicked:

```csharp
// Register an interactable scene that opens a narrative text panel
var npc = context.Npcs.RegisterSimpleTextNpc(
    npcId: "front_desk_bellhop",
    displayName: "Front Desk Concierge",
    text: "Welcome to HOTELZERO. Please mind the shadows after midnight.",
    visualScene: GD.Load<PackedScene>("res://Scenes/concierge_prop.tscn"),
    promptText: "Talk"
);

// Spawn the interactable scene in the hotel lobby
context.Npcs.SpawnNpc("front_desk_bellhop", new Vector3(0, 0, -5));
```

### Full Dialogue & Quest Board
For branching narratives or quests:
```csharp
var dialogue = new ModDialogueTree { InitialNodeId = "start" };
dialogue.AddNode(new ModDialogueNode
{
    NodeId = "start",
    SpeakerName = "Room 302 Inhabitant",
    MessageText = "Did you find the bronze key down the hall?",
    Choices = new List<ModDialogueChoice>
    {
        new ModDialogueChoice { Text = "Yes, here it is.", OnSelected = (player) => GiveReward(player) },
        new ModDialogueChoice { Text = "Still searching.", ClosesDialogue = true }
    }
});

context.Npcs.RegisterNpc(new ModNpcDefinition
{
    NpcId = "room_302_guest",
    DisplayName = "Mysterious Guest",
    PromptText = "Converse",
    DialogueTree = dialogue,
    InteractionRadius = 2.5f
});
```


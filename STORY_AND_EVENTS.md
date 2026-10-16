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

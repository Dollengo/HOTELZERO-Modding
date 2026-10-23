using System;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 7: AUDIO & TERROR EVENTS API
    // ═════════════════════════════════════════════════════════════════════

    public class HorrorEventDefinition
    {
        public string EventId { get; set; } = string.Empty;
        public string Title { get; set; } = "Terror Stalker Event";
        public AudioStream JumpscareSound { get; set; }
        public float ScreenFlickerDuration { get; set; } = 0.5f;
        public Color AmbientFlashColor { get; set; } = new Color(0.8f, 0.1f, 0.1f);
        public Action OnEventTriggered { get; set; }

        public HorrorEventDefinition() { }

        public HorrorEventDefinition(string eventId, string title)
        {
            EventId = eventId;
            Title = title;
        }
    }

    public interface IModAudioService
    {
        void PlaySpatialSound(AudioStream stream, Vector3 position, float volumeDb = 0f, float maxDistance = 30f, float pitch = 1.0f);
        void PlayAmbientCue(AudioStream stream, float volumeDb = 0f, bool loop = false);
        void StopAmbientCue();
        void TriggerTerrorEvent(HorrorEventDefinition terrorEvent);
    }
}

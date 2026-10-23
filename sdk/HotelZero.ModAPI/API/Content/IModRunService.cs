using System;

namespace HotelZero.Modding
{
    /// <summary>Detached read-only run information. Contains no save keys, identities or mutation API.</summary>
    public sealed class ModRunStatus
    {
        public bool IsActive { get; }
        public bool IsMultiplayer { get; }
        public int Floor { get; }
        public bool IsShopping { get; }
        public bool CanJoin { get; }
        public bool AchievementsDisabled { get; }
        public int SquadCount { get; }
        public ModRunStatus(bool active, bool multiplayer, int floor, bool shopping, bool canJoin, bool achievementsDisabled, int squadCount)
        { IsActive = active; IsMultiplayer = multiplayer; Floor = floor; IsShopping = shopping; CanJoin = canJoin; AchievementsDisabled = achievementsDisabled; SquadCount = squadCount; }
    }

    /// <summary>Observe checkpoints without reading, writing, deleting, exporting or importing core saves.</summary>
    public interface IModRunService
    {
        ModRunStatus Status { get; }
        event Action<ModRunStatus> CheckpointSaved;
    }
}

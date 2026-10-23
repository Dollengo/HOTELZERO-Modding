using System;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  OPTIMIZATION & PERFORMANCE MODS API
    // ═════════════════════════════════════════════════════════════════════

    public class ModOptimizationSettings
    {
        public float MaxDrawDistance { get; set; } = 80.0f;
        public bool DynamicShadowsEnabled { get; set; } = true;
        public float ShadowDistance { get; set; } = 35.0f;
        public float EntityLodDistance { get; set; } = 25.0f;
        public int AiTickThrottleInterval { get; set; } = 1; // 1 = every frame, 2 = alternate frames
        public int MaxSimultaneousDecals { get; set; } = 50;
        public float DecalLifespanSeconds { get; set; } = 15.0f;
    }

    public interface IModOptimizationService
    {
        void ApplySettings(ModOptimizationSettings settings);
        ModOptimizationSettings GetSettings();
        void RegisterAiThrottler(Func<CharacterBody3D, float, bool> shouldTickAiPredicate);
        bool ShouldTickEnemyAi(CharacterBody3D enemy, float distanceToPlayer);
    }
}

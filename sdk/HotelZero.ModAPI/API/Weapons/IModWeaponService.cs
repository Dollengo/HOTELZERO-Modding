using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    public enum ModWeaponType
    {
        Melee,
        Pistol,
        Shotgun,
        Rifle,
        Special
    }

    public class ModWeaponDefinition
    {
        public string WeaponId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Custom Weapon";
        public string Description { get; set; } = string.Empty;
        public ModWeaponType WeaponType { get; set; } = ModWeaponType.Melee;

        public float BaseDamage { get; set; } = 25.0f;
        public float FireRate { get; set; } = 1.0f;
        public float Range { get; set; } = 2.0f;
        public int MagazineCapacity { get; set; } = 6;
        public float ReloadTime { get; set; } = 1.5f;

        /// <summary>
        /// Price in the hotel shop. If 0 or marked IsFree, the integrity system will classify this as a cheat.
        /// </summary>
        public int ShopPrice { get; set; } = 150;
        public bool IsFree { get; set; } = false;

        public PackedScene WeaponModelScene { get; set; }
        public Texture2D WeaponIcon { get; set; }
        public AudioStream FireSound { get; set; }
        public AudioStream ReloadSound { get; set; }

        public Action<Node3D, Node3D> OnHit { get; set; }
        public Action<Node3D> OnFire { get; set; }
        public Action<Node3D> OnReload { get; set; }
    }

    public interface IModWeaponService
    {
        void RegisterWeapon(ModWeaponDefinition weapon);
        void UnregisterWeapon(string weaponId);
        ModWeaponDefinition GetWeapon(string weaponId);
        IEnumerable<ModWeaponDefinition> GetAllWeapons();
        void UnregisterAllForMod(string modId);
    }
}

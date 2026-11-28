using Godot;
using System;
namespace HotelZero.Modding;

/// <summary>A finite physical shelf offer. Configure before entering a shop (SDK 1.4).</summary>
public sealed class ModShopOffer
{
    public string Id {get;set;}="";
    /// <summary>Built-in pickup key, or a custom item registered through this scoped service.</summary>
    public string ItemId {get;set;}="";
    public int Price {get;set;}=100;
    public int Units {get;set;}=1;
    public float SpawnChance {get;set;}=1;
}
/// <summary>A custom item with a shared finite inventory and the game's physical pickup presentation.</summary>
public sealed class ModShopItem
{
    public CustomModItem Definition {get;set;}
    /// <summary>Visual-only scene; runtime scripts/colliders are not used for pickup authority.</summary>
    public PackedScene WorldModel {get;set;}
    /// <summary>Optional presentation after a successful host-validated use, called on the host and matched peers with the scene, origin and direction.</summary>
    public Action<Node3D, Vector3, Vector3> UseEffect { get; set; }
    public Vector3 ModelScale {get;set;}=Vector3.One;
}
public interface IModShopService
{
    bool RegisterItem(ModShopItem item);
    bool RegisterOffer(ModShopOffer offer);
    void UnregisterOffer(string id);
    int GetOwnedCount(CharacterBody3D player,string itemId);
    /// <summary>Host-only consumption; invokes the registered OnUse callback after validating ownership.</summary>
    bool UseOwnedItem(CharacterBody3D player,string itemId);
    /// <summary>Queues host-validated use for the locally owned player, including remote clients.</summary>
    bool RequestUseOwnedItem(CharacterBody3D player,string itemId);
    /// <summary>Host-only physical drop. Custom IDs must belong to this mod.</summary>
    Node3D SpawnDrop(Node3D world,string itemId,Vector3 position);
    /// <summary>Reusable visual-only scene, without gameplay controllers or private implementation.</summary>
    Node3D CreateDropPanel();
    Node3D CreateItemAura();
}

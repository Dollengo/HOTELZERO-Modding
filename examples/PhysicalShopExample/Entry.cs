using Godot;
using HotelZero.Modding;
namespace PhysicalShopExample;
public sealed class Entry : IMod
{
    private IModShopService _shops;
    private IModCommandService _commands;
    public void OnLoad(IModContext context)
    {
        _shops=context.Shops;_commands=context.Commands;
        _commands.RegisterCommand(new ModCommand {Name="use_ration",ModId=context.Manifest.Id,Description="Use one purchased field ration.",Handler=command=>
            _shops.RequestUseOwnedItem(command.Sender,"ration")?CommandResult.Ok("Item use requested."):CommandResult.Error("No owned field ration is available.")});
        var mesh=new MeshInstance3D {Mesh=new BoxMesh {Size=new Vector3(.14f,.08f,.22f),Material=new StandardMaterial3D {AlbedoColor=new Color(.25f,.32f,.2f),Roughness=.8f}}};
        var visual=new Node3D();visual.AddChild(mesh);mesh.Owner=visual;
        var scene=new PackedScene();scene.Pack(visual);visual.Free();
        _shops.RegisterItem(new ModShopItem {
            Definition=new CustomModItem("ration","Field ration") {MaxStack=3,IsConsumable=true,OnUse=player=> {context.Logger.Info("Used one owned field ration.");return true;}},
            WorldModel=scene
        });
        _shops.RegisterOffer(new ModShopOffer {Id="ration-offer",ItemId="ration",Price=160,Units=2,SpawnChance=.65f});
        _shops.RegisterOffer(new ModShopOffer {Id="supplies",ItemId="ammo_crate",Price=180,Units=1,SpawnChance=.5f});
    }
    public void OnUnload(){_commands?.UnregisterCommand("use_ration");_commands=null;_shops?.UnregisterOffer("ration-offer");_shops?.UnregisterOffer("supplies");_shops=null;}
}

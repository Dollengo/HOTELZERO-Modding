using Godot;
using HotelZero.Modding;

namespace confetti_lobby_example;

public sealed class ModEntry : IMod
{
    private const string ItemId = "confetti_grenade";
    private static readonly Color[] Palette =
    {
        new("ff2985"), new("39e5e1"), new("ffe370"), new("9b6fff")
    };

    public void OnLoad(IModContext context)
    {
        var model = CreatePopper();
        var scene = new PackedScene();
        scene.Pack(model);
        model.Free();

        if (!context.Shops.RegisterItem(new ModShopItem
            {
                Definition = new CustomModItem(ItemId, "Confetti Grenade", "A party popper that scatters colorful paper.") {
                    Category = ModItemCategory.TacticalEquipment, IsEquippable = true,
                    MaxStack = 3, IsConsumable = true, DisablesAchievements = true, OnUse = _ => true
                },
                WorldModel = scene,
                UseEffect = PresentConfetti
            }) || !context.Shops.RegisterOffer(new ModShopOffer
            {
                Id = "party_starter", ItemId = ItemId, Units = 2, Price = 75, SpawnChance = 1
            }))
        {
            context.Logger.Warn("Confetti item or shelf offer could not be registered.");
            return;
        }

        context.Commands.RegisterCommand(new ModCommand
        {
            Name = "confetti", ModId = context.Manifest.Id,
            Description = "Toss one owned Confetti Grenade.",
            Handler = command => context.Shops.RequestUseOwnedItem(command.Sender, ItemId)
                ? CommandResult.Ok("Confetti toss requested.")
                : CommandResult.Error("No Confetti Grenade is available.")
        });
        context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Lobby, DecorateLobby, context.Manifest.Id);
    }

    public void OnUnload() { }

    private static Node3D CreatePopper()
    {
        var model = new Node3D();
        AddMesh(model, new CylinderMesh { TopRadius = .055f, BottomRadius = .066f, Height = .17f, RadialSegments = 16 }, Vector3.Zero, Palette[3]);
        AddMesh(model, new CylinderMesh { TopRadius = .057f, BottomRadius = .06f, Height = .045f, RadialSegments = 16 }, new Vector3(0, .025f, 0), Palette[0]);
        AddMesh(model, new SphereMesh { Radius = .035f, Height = .04f, RadialSegments = 12, Rings = 6 }, new Vector3(0, .095f, 0), Palette[2]);
        return model;
    }

    private static void DecorateLobby(Node root)
    {
        var entrance = root.GetNodeOrNull<Node3D>("Entrance");
        if (entrance == null || entrance.HasNode("ConfettiLobbyDecor")) return;
        var decor = new Node3D
        {
            Name = "ConfettiLobbyDecor",
            // Entrance/Wall3 spans X -16..-15. Its playable-side face is X -15;
            // keep the decoration just in front of that face instead of embedding
            // it inside the wall (which made the sign disappear).
            Position = new Vector3(-14.985f, 2.83f, 0),
            RotationDegrees = new Vector3(0, 90, 0)
        };
        entrance.AddChild(decor);
        var sign = new Label3D
        {
            Text = "CONFETTI NIGHT", FontSize = 38, PixelSize = .0035f,
            Modulate = Palette[2], OutlineSize = 5
        };
        decor.AddChild(sign);
        AddMesh(decor, new BoxMesh { Size = new Vector3(2.25f, .32f, .026f) }, new Vector3(0, 0, -.018f), new Color("231835"));
        for (int i = 0; i < 12; i++)
        {
            float x = (i - 5.5f) * .36f;
            AddMesh(decor, new BoxMesh { Size = new Vector3(.26f, .15f, .018f) },
                new Vector3(x, -.42f + .04f * x * x, 0), Palette[i % Palette.Length]);
        }
    }

    private static MeshInstance3D AddMesh(Node3D parent, PrimitiveMesh mesh, Vector3 position, Color color)
    {
        mesh.Material = new StandardMaterial3D { AlbedoColor = color, Roughness = .75f };
        var visual = new MeshInstance3D { Mesh = mesh, Position = position, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        parent.AddChild(visual);
        visual.Owner = parent;
        return visual;
    }

    private static void PresentConfetti(Node3D scene, Vector3 origin, Vector3 direction)
    {
        var effect = new Node3D { Name = "ConfettiBurst" };
        scene.AddChild(effect, true);
        effect.GlobalPosition = origin;
        var popper = CreatePopper();
        effect.AddChild(popper);
        var toss = effect.CreateTween();
        toss.TweenProperty(popper, "position", direction * .85f + Vector3.Up * .2f, .15);
        toss.TweenProperty(popper, "position", direction * 1.65f - Vector3.Up * .28f, .22);
        toss.TweenCallback(Callable.From(() =>
        {
            var colors = new Gradient { Colors = Palette, Offsets = new float[] { 0, .3f, .65f, 1 } };
            var paper = new QuadMesh { Size = new Vector2(.058f, .032f),
                Material = new StandardMaterial3D {
                    VertexColorUseAsAlbedo = true, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles
                }
            };
            var burst = new CpuParticles3D
            {
                Amount = 60, Lifetime = 1.25, OneShot = true, Explosiveness = 1, Emitting = false,
                Position = popper.Position, Mesh = paper, ColorInitialRamp = colors,
                Direction = Vector3.Up, Spread = 82, InitialVelocityMin = 1.2f, InitialVelocityMax = 3.2f,
                Gravity = Vector3.Down * 4.4f, AngularVelocityMin = -300, AngularVelocityMax = 300
            };
            effect.AddChild(burst);
            popper.QueueFree();
            burst.Finished += effect.QueueFree;
            burst.Emitting = true;
        }));
    }
}

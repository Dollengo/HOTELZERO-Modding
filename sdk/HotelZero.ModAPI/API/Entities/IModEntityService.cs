using System;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Service for instantiating and configuring Godot 3D nodes (Sprite3D, Area3D, Skeleton3D, AnimatedSprite3D) safely.
    /// </summary>
    public interface IModEntityService
    {
        /// <summary>
        /// Creates an Area3D trigger with a BoxShape3D collision shape.
        /// </summary>
        Area3D CreateArea3D(Vector3 boxExtents, Action<Node3D> onBodyEntered = null, Action<Node3D> onBodyExited = null);

        /// <summary>
        /// Creates a CollisionShape3D with a BoxShape3D.
        /// </summary>
        CollisionShape3D CreateBoxCollision(Vector3 size);

        /// <summary>
        /// Creates a Sprite3D configured with texture and optional billboard mode.
        /// </summary>
        Sprite3D CreateSprite3D(Texture2D texture, float pixelSize = 0.01f, bool billboard = true);

        /// <summary>
        /// Creates an AnimatedSprite3D configured with SpriteFrames.
        /// </summary>
        AnimatedSprite3D CreateAnimatedSprite3D(SpriteFrames frames, bool billboard = true);

        /// <summary>
        /// Safely instantiates a PackedScene (either from Godot res:// or from the mod package).
        /// </summary>
        Node3D InstantiateScene(PackedScene packedScene);
    }
}

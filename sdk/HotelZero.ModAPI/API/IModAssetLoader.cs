using System;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Safe asset loader for importing external mod assets (textures, audio, GLTF models, text, bytes)
    /// without accessing, decrypting, or exposing protected internal game packages.
    /// </summary>
    public interface IModAssetLoader
    {
        /// <summary>
        /// Loads a 2D Texture from an image file (PNG, JPG, WebP) within the mod directory.
        /// </summary>
        Texture2D LoadTexture(string relativePath);

        /// <summary>
        /// Loads an AudioStream from an audio file (OGG, MP3, WAV) within the mod directory.
        /// </summary>
        AudioStream LoadAudio(string relativePath);

        /// <summary>
        /// Loads a 3D Node/Scene from a 3D model file (GLTF, GLB, FBX) within the mod directory.
        /// </summary>
        Node3D LoadModel(string relativePath);

        /// <summary>
        /// Loads a Font (FontFile) from a font file (TTF, OTF, WOFF, WOFF2) within the mod directory.
        /// </summary>
        Font LoadFont(string relativePath);

        /// <summary>
        /// Reads plain text from a file within the mod directory.
        /// </summary>
        string ReadText(string relativePath);

        /// <summary>
        /// Reads raw binary data from a file within the mod directory.
        /// </summary>
        byte[] ReadBytes(string relativePath);

        /// <summary>
        /// Checks if a file exists relative to the mod directory.
        /// </summary>
        bool FileExists(string relativePath);

        /// <summary>
        /// Loads a Godot PackedScene (.tscn, .scn, .pck) from within the mod directory.
        /// Allows importing UI and 3D scenes designed in the Godot Editor.
        /// </summary>
        PackedScene LoadScene(string relativePath);

        /// <summary>
        /// Loads and instantiates a UI scene (.tscn) as a Control node with all child hierarchies, styles, and logic.
        /// </summary>
        Control LoadUiScene(string relativePath);

        /// <summary>
        /// Loads and instantiates a 3D scene (.tscn) as a Node3D with all physics, meshes, and logic.
        /// </summary>
        Node3D Load3DScene(string relativePath);

        /// <summary>
        /// Loads and instantiates a scene (.tscn) as a strongly-typed Node.
        /// </summary>
        T LoadScene<T>(string relativePath) where T : Node;
    }
}

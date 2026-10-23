using System;

namespace HotelZero.Modding
{
    /// <summary>
    /// Standard entry point interface for mods with custom C# logic.
    /// Loaded in an isolated AssemblyLoadContext to allow clean unloading.
    /// </summary>
    public interface IMod
    {
        /// <summary>
        /// Called when the mod is loaded and activated.
        /// Use the context to register hooks, load assets, and attach listeners.
        /// </summary>
        void OnLoad(IModContext context);

        /// <summary>
        /// Called when the mod is deactivated or unloaded.
        /// Mods MUST release any custom resources, unhook external listeners, and reset states.
        /// </summary>
        void OnUnload();
    }
}

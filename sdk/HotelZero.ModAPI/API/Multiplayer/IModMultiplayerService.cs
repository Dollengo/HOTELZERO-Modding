using System;
using System.Collections.Generic;

namespace HotelZero.Modding
{
    /// <summary>
    /// Service allowing mods to synchronize state, RPCs, NPCs, and missions across multiplayer peers.
    /// </summary>
    public interface IModMultiplayerService
    {
        bool IsMultiplayerActive { get; }
        bool IsServer { get; }
        int LocalPeerId { get; }
        IEnumerable<int> ConnectedPeerIds { get; }

        void RegisterPacketHandler<T>(string channel, Action<int, T> handler);
        void UnregisterPacketHandler(string channel);

        void SendPacketToAll<T>(string channel, T data, bool reliable = true);
        void SendPacketToServer<T>(string channel, T data, bool reliable = true);
        void SendPacketToPeer<T>(int peerId, string channel, T data, bool reliable = true);

        void SyncNpcState(string npcId, Dictionary<string, object> state);
        void SyncMissionProgress(string missionId, int progress, MissionStatus status);

        void UnregisterAllForMod(string modId);
    }
}

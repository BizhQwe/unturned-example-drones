using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using System.Collections.Generic;
using UnityEngine;

namespace ExampleDronesFix
{
    public class Plugin : RocketPlugin<Config>
    {
        public static Plugin Instance { get; private set; }
        public static Config Config { get; private set; }

        private readonly Dictionary<CSteamID, DroneSession> _sessions = new Dictionary<CSteamID, DroneSession>();
        private readonly List<CSteamID> _staleKeys = new List<CSteamID>();

        protected override void Load()
        {
            Instance = this;
            Config = Configuration.Instance;

            InteractableVehicle.OnPassengerAdded_Global += OnPassengerAddedGlobal;
            InteractableVehicle.OnPassengerRemoved_Global += OnPassengerRemovedGlobal;
            U.Events.OnPlayerConnected += OnPlayerConnected;
            U.Events.OnPlayerDisconnected += OnPlayerDisconnected;
        }

        protected override void Unload()
        {
            InteractableVehicle.OnPassengerAdded_Global -= OnPassengerAddedGlobal;
            InteractableVehicle.OnPassengerRemoved_Global -= OnPassengerRemovedGlobal;
            U.Events.OnPlayerConnected -= OnPlayerConnected;
            U.Events.OnPlayerDisconnected -= OnPlayerDisconnected;

            foreach (DroneSession session in _sessions.Values)
            {
                session.Dispose();
            }
            _sessions.Clear();

            Config = null;
            Instance = null;
        }

        private void Update()
        {
            if (_sessions.Count == 0)
            {
                return;
            }

            float now = Time.unscaledTime;
            _staleKeys.Clear();

            foreach (KeyValuePair<CSteamID, DroneSession> kvp in _sessions)
            {
                if (!kvp.Value.IsValid)
                {
                    _staleKeys.Add(kvp.Key);
                    continue;
                }

                kvp.Value.Tick(now);
            }

            for (int i = 0; i < _staleKeys.Count; i++)
            {
                CSteamID id = _staleKeys[i];
                if (_sessions.TryGetValue(id, out DroneSession stale))
                {
                    stale.Dispose();
                    _sessions.Remove(id);
                }
            }
        }

        private void OnPlayerConnected(UnturnedPlayer player)
        {
            if (Config != null && Config.AllPlayerRenderUnlimiter && player?.Player != null)
            {
                player.Player.ServerAllowKnowledgeOfAllClientPositions = true;
            }
        }

        private void OnPlayerDisconnected(UnturnedPlayer player)
        {
            if (player == null)
            {
                return;
            }

            RemoveSession(player.CSteamID);
        }

        private void OnPassengerAddedGlobal(InteractableVehicle vehicle, int seatIndex)
        {
            if (vehicle == null || seatIndex != 0)
            {
                return;
            }

            if (Config?.VehicleIds != null && Config.VehicleIds.Count > 0 && !Config.VehicleIds.Contains(vehicle.id))
            {
                return;
            }

            Player player = vehicle.passengers != null && seatIndex < vehicle.passengers.Length
                ? vehicle.passengers[seatIndex]?.player?.player
                : null;

            if (player == null || player.channel?.owner == null)
            {
                return;
            }

            CSteamID steamId = player.channel.owner.playerID.steamID;
            RemoveSession(steamId);

            _sessions[steamId] = new DroneSession(
                vehicle,
                player,
                Config.BarricadeRefreshIntervalSeconds,
                Config.BarricadeRegionRadius);
        }

        private void OnPassengerRemovedGlobal(InteractableVehicle vehicle, int seatIndex, Player player)
        {
            if (seatIndex != 0 || player?.channel?.owner == null)
            {
                return;
            }

            RemoveSession(player.channel.owner.playerID.steamID);
        }

        private void RemoveSession(CSteamID steamId)
        {
            if (_sessions.TryGetValue(steamId, out DroneSession existing))
            {
                existing.Dispose();
                _sessions.Remove(steamId);
            }
        }
    }
}

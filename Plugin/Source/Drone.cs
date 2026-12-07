using SDG.Unturned;
using System;
using System.Reflection;
using UnityEngine;

namespace ExampleDronesFix
{
    public class DroneSession : IDisposable
    {
        private static readonly MethodInfo SendBarricadeRegionMethod =
            typeof(BarricadeManager).GetMethod(
                "SendRegion",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private readonly InteractableVehicle _vehicle;
        private readonly Player _player;
        private readonly float _refreshInterval;
        private readonly int _regionRadius;
        private float _nextRefreshTime;
        private bool _disposed;

        public bool IsValid => !_disposed && _vehicle != null && _player != null && _player.channel != null && _player.channel.owner != null;

        public DroneSession(InteractableVehicle vehicle, Player player, float refreshIntervalSeconds, int regionRadius)
        {
            _vehicle = vehicle;
            _player = player;
            _refreshInterval = Mathf.Max(0.25f, refreshIntervalSeconds);
            _regionRadius = Mathf.Clamp(regionRadius, 1, 6);
            _nextRefreshTime = Time.unscaledTime;

            SetPlayerRelevance(true);
        }

        public void Tick(float now)
        {
            if (!IsValid || now < _nextRefreshTime)
            {
                return;
            }

            _nextRefreshTime = now + _refreshInterval;
            StreamNearbyBarricades();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            SetPlayerRelevance(false);
        }

        private void StreamNearbyBarricades()
        {
            if (SendBarricadeRegionMethod == null || BarricadeManager.instance == null || BarricadeManager.regions == null)
            {
                return;
            }

            if (!Regions.tryGetCoordinate(_vehicle.transform.position, out byte centerX, out byte centerY))
            {
                return;
            }

            for (int x = centerX - _regionRadius; x <= centerX + _regionRadius; x++)
            {
                if (x < 0 || x >= Regions.WORLD_SIZE)
                {
                    continue;
                }

                for (int y = centerY - _regionRadius; y <= centerY + _regionRadius; y++)
                {
                    if (y < 0 || y >= Regions.WORLD_SIZE)
                    {
                        continue;
                    }

                    byte bx = (byte)x;
                    byte by = (byte)y;
                    if (!Regions.checkSafe(bx, by))
                    {
                        continue;
                    }

                    BarricadeRegion groundRegion = BarricadeManager.regions[bx, by];
                    if (groundRegion == null)
                    {
                        continue;
                    }

                    SendBarricadeRegionMethod.Invoke(BarricadeManager.instance, new object[]
                    {
                        _player.channel.owner,
                        groundRegion,
                        bx,
                        by,
                        NetId.INVALID,
                        0f
                    });
                }
            }
        }

        private void SetPlayerRelevance(bool enabled)
        {
            if (_player == null)
            {
                return;
            }

            if (Plugin.Config != null && !Plugin.Config.AllPlayerRenderUnlimiter)
            {
                _player.ServerAllowKnowledgeOfAllClientPositions = enabled;
            }
        }
    }
}

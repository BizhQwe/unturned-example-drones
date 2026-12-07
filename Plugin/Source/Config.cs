using Rocket.API;
using System.Collections.Generic;

namespace ExampleDronesFix
{
    public class Config : IRocketPluginConfiguration
    {
        public bool AllPlayerRenderUnlimiter = false;
        public float BarricadeRefreshIntervalSeconds = 2.0f;
        public int BarricadeRegionRadius = 3;
        public List<ushort> VehicleIds = new List<ushort>();

        public void LoadDefaults()
        {
            AllPlayerRenderUnlimiter = false;
            BarricadeRefreshIntervalSeconds = 2.0f;
            BarricadeRegionRadius = 3;
            VehicleIds = new List<ushort>
            {
                55000, // KamikazeDrone
                55005  // DropDrone
            };
        }
    }
}

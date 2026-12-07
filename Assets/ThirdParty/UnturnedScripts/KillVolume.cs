using UnityEngine;
using SDG.Unturned;

namespace SDG.Framework.Devkit
{
    // Instantly kills anything inside of the BoxCollider on the base Game Object
    // BoxCollider must have 'isTrigger' set to True
    // Game Object Layer is set to 30 at runtime and cannot be overriden
    public class KillVolume : MonoBehaviour
    {       
        public bool killPlayers;

        public bool killZombies;

        public bool killAnimals;

        public bool killVehicles;

        public EDeathCause deathCause;
    }
}


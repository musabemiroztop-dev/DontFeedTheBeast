using UnityEngine;

namespace DontFeedTheBeast.Food
{
    public sealed class FoodInstance
    {
        internal FoodInstance(FoodDefinition definition, GameObject view, GameObject warning,
            int spawnIndex, double spawnedAt, double warningDuration)
        {
            Definition = definition;
            View = view;
            Warning = warning;
            SpawnIndex = spawnIndex;
            Lifetime = new FoodLifetime(spawnedAt, definition.Lifetime, warningDuration);
        }

        public FoodDefinition Definition { get; }
        public Vector3 Position => View.transform.position;
        public FoodLifetime Lifetime { get; }
        public bool WarningVisible => Warning.activeSelf;

        internal GameObject View { get; }
        internal GameObject Warning { get; }
        internal int SpawnIndex { get; }
    }
}

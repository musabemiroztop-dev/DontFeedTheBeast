using UnityEngine;

namespace DontFeedTheBeast.Food
{
    [CreateAssetMenu(menuName = "Don't Feed the Beast/Food Definition")]
    public sealed class FoodDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int points;
        [SerializeField, Min(0f)] private float weightGain;
        [SerializeField, Min(0f)] private float hungerRelief;
        [SerializeField] private float energyDelta;
        [SerializeField, Min(1f)] private float lifetime;
        [SerializeField] private FoodRarity rarity;
        [SerializeField] private GameObject model;

        public string Id => id;
        public string DisplayName => displayName;
        public int Points => points;
        public float WeightGain => weightGain;
        public float HungerRelief => hungerRelief;
        public float EnergyDelta => energyDelta;
        public float Lifetime => lifetime;
        public FoodRarity Rarity => rarity;
        public GameObject Model => model;
    }
}

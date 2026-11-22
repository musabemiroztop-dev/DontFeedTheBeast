using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [CreateAssetMenu(menuName = "Don't Feed The Beast/Player Stats Balance")]
    public sealed class PlayerStatsBalance : ScriptableObject
    {
        [SerializeField] private PlayerResourceRates rates = PlayerResourceRates.Default;

        internal PlayerResourceRates Rates => rates;

        private void OnValidate()
        {
            rates = rates.Validated();
        }
    }
}

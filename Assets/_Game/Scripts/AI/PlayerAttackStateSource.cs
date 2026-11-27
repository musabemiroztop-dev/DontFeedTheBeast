using System;
using DontFeedTheBeast.Core;
using DontFeedTheBeast.Player;
using UnityEngine;

namespace DontFeedTheBeast.AI
{
    public sealed class PlayerAttackStateSource
    {
        private const float MovingSpeedSquared = 0.01f;
        private readonly PlayerStats stats;
        private readonly CharacterController movement;
        private readonly GameClock clock;
        private readonly DodgeReactionHistory reactions;

        public PlayerAttackStateSource(PlayerStats stats, CharacterController movement,
            GameClock clock, DodgeReactionHistory reactions)
        {
            this.stats = stats != null ? stats : throw new ArgumentNullException(nameof(stats));
            this.movement = movement != null ? movement : throw new ArgumentNullException(nameof(movement));
            this.clock = clock != null ? clock : throw new ArgumentNullException(nameof(clock));
            this.reactions = reactions ?? throw new ArgumentNullException(nameof(reactions));
        }

        public bool TryRead(Vector3 attackOrigin, out int state, bool isInFeastRitual = false)
        {
            state = default;
            if (clock.IsPaused || clock.IsIntroducing || Time.timeScale <= 0f || !stats.Current.IsAlive)
                return false;

            Vector3 offset = movement.transform.position - attackOrigin;
            Vector3 velocity = movement.velocity;
            offset.y = 0f;
            velocity.y = 0f;
            PlayerActionBand action = isInFeastRitual ? PlayerActionBand.FeastRitual :
                velocity.sqrMagnitude > MovingSpeedSquared ? PlayerActionBand.Moving : PlayerActionBand.Stationary;
            state = StateEncoder.Encode(offset.magnitude, action, stats.Current.WeightKg, reactions.Band);
            return true;
        }
    }
}

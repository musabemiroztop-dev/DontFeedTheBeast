using DontFeedTheBeast.Audio;
using DontFeedTheBeast.Food;
using UnityEngine;

namespace DontFeedTheBeast.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(ChefWeightVisual))]
    public sealed class ChefPlayerAnimation : MonoBehaviour
    {
        public const string Sprint = "Sprint";
        public const string Dodge = "Dodge";
        public const string ShoulderBash = "ShoulderBash";
        public const string BellySlam = "BellySlam";
        public const string Shockwave = "Shockwave";
        public const string Hit = "Hit";
        public const string Death = "Death";
        public const string Eat = "Eat";

        private static readonly int IdleState = State("Idle");
        private static readonly int WalkParameter = Animator.StringToHash("Walk");
        private static readonly int SprintParameter = Animator.StringToHash(Sprint);
        private static readonly int DodgeState = State(Dodge);
        private static readonly int ShoulderState = State(ShoulderBash);
        private static readonly int BellyState = State(BellySlam);
        private static readonly int ShockwaveState = State(Shockwave);
        private static readonly int HitState = State(Hit);
        private static readonly int DeathState = State(Death);
        private static readonly int EatState = State(Eat);

        [SerializeField] private PlayerStats player;
        [SerializeField] private FoodSpawnDirector food;

        private ChefWeightVisual visual;
        private Animator animator;
        private PlayerAbilities abilities;
        private PlayerDodge dodge;
        private AnimatorUpdateMode originalUpdateMode;
        private int previousHealth;
        private int activeAction;
        private int actionPriority;
        private int actionFrame;
        private bool deathStarted;
        private bool subscribed;

        private static int State(string name) => Animator.StringToHash("Base Layer." + name);

        private void Awake()
        {
            animator = GetComponent<Animator>();
            visual = GetComponent<ChefWeightVisual>();
            originalUpdateMode = animator.updateMode;
        }

        // Scene mounting may supply the authoritative food director explicitly.
        // A preview prefab can also exist without any gameplay components.
        public void Bind(PlayerStats source, FoodSpawnDirector spawnDirector)
        {
            Unsubscribe();
            player = source;
            food = spawnDirector;
            if (isActiveAndEnabled)
                Subscribe();
        }

        private void OnEnable()
        {
            if (!player)
                player = GetComponentInParent<PlayerStats>();
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
            animator.updateMode = originalUpdateMode;
            deathStarted = false;
            activeAction = actionPriority = 0;
        }

        private void Subscribe()
        {
            if (!player || subscribed)
                return;

            abilities = player.GetComponent<PlayerAbilities>();
            dodge = player.GetComponent<PlayerDodge>();
            previousHealth = player.Current.Health;
            visual.SetWeight((float)player.Current.WeightKg);
            player.ResourcesChanged += ApplyResources;
            player.Died += PlayDeath;
            player.RunReset += ResetPose;
            if (abilities)
                abilities.AttackUsed += PlayAttack;
            if (dodge)
                dodge.DodgeStarted += PlayDodge;
            if (food)
                food.FoodCollected += PlayEat;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed)
                return;

            if (player)
            {
                player.ResourcesChanged -= ApplyResources;
                player.Died -= PlayDeath;
                player.RunReset -= ResetPose;
            }
            if (abilities)
                abilities.AttackUsed -= PlayAttack;
            if (dodge)
                dodge.DodgeStarted -= PlayDodge;
            if (food)
                food.FoodCollected -= PlayEat;
            subscribed = false;
        }

        private void LateUpdate()
        {
            if (!subscribed || !player || !animator.isInitialized)
                return;

            PlayerActivity activity = player.LastActivity;
            bool running = !deathStarted && activity == PlayerActivity.Sprinting;
            bool walking = !deathStarted && (running || activity == PlayerActivity.Walking);
            animator.SetBool(WalkParameter, walking);
            animator.SetBool(SprintParameter, running);
        }

        private void ApplyResources(PlayerResourceSnapshot snapshot)
        {
            float kilograms = (float)snapshot.WeightKg;
            if (visual.WeightKg != kilograms)
                visual.SetWeight(kilograms);
            if (snapshot.IsAlive && snapshot.Health < previousHealth)
            {
                AudioDirector.Play(SoundCue.ChefHit);
                Play(HitState, 2, .04f);
            }
            previousHealth = snapshot.Health;
        }

        private void PlayAttack(PlayerAttack attack, Vector3 origin, Vector3 direction, float range)
        {
            // AttackUsed is emitted after the authoritative instant hit. Frame zero
            // is the strike pose and the remaining keys show follow-through.
            int state = attack switch
            {
                PlayerAttack.ShoulderBash => ShoulderState,
                PlayerAttack.BellySlam => BellyState,
                PlayerAttack.Shockwave => ShockwaveState,
                _ => 0
            };
            if (state != 0)
            {
                AudioDirector.Play(attack switch
                {
                    PlayerAttack.ShoulderBash => SoundCue.ShoulderBash,
                    PlayerAttack.BellySlam => SoundCue.BellySlam,
                    _ => SoundCue.Shockwave
                });
                Play(state, 3, 0f);
            }
        }

        private void PlayDodge(double simulationTime, Vector3 direction)
        {
            AudioDirector.Play(SoundCue.Dodge);
            Play(DodgeState, 4, 0f);
        }

        private void PlayEat()
        {
            AudioDirector.Play(SoundCue.Eat);
            Play(EatState, 1, .06f);
        }

        private void PlayDeath()
        {
            deathStarted = true;
            AudioDirector.Play(SoundCue.ChefDeath);
            // Results pause freezes simulation in the death frame. This terminal
            // visual alone can finish beneath the overlay.
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            Play(DeathState, 5, 0f);
        }

        private void Play(int state, int priority, float fade)
        {
            if (!animator.isInitialized || !animator.HasState(0, state))
                return;

            bool previousStillActive = activeAction != 0 && (actionFrame == Time.frameCount ||
                animator.GetCurrentAnimatorStateInfo(0).fullPathHash == activeAction ||
                animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).fullPathHash == activeAction);
            if (previousStillActive && priority < actionPriority)
                return;

            activeAction = state;
            actionPriority = priority;
            actionFrame = Time.frameCount;
            animator.speed = 1f;
            if (fade == 0f)
                animator.Play(state, 0, 0f);
            else
                animator.CrossFadeInFixedTime(state, fade, 0);
        }

        private void ResetPose()
        {
            deathStarted = false;
            activeAction = actionPriority = 0;
            previousHealth = player.Current.Health;
            animator.updateMode = originalUpdateMode;
            animator.speed = 1f;
            animator.SetBool(WalkParameter, false);
            animator.SetBool(SprintParameter, false);
            if (animator.isInitialized)
                animator.Play(IdleState, 0, 0f);
        }
    }
}

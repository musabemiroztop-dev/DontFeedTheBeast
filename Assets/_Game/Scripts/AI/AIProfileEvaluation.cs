#nullable enable
using System;
using System.Globalization;
using System.Text;

namespace DontFeedTheBeast.AI
{
    public sealed class AIEvaluationReport
    {
        public string ScenarioName { get; set; } = string.Empty;
        public long InitialTrainingCount { get; set; }
        public long FinalTrainingCount { get; set; }
        public int AttackAttempts { get; set; }
        public int UniqueStatesVisited { get; set; }
        public int A1Selections { get; set; }
        public int A2Selections { get; set; }
        public int A3Selections { get; set; }
        public int Hits { get; set; }
        public int Displaced { get; set; }
        public int Missed { get; set; }
        public int Interrupted { get; set; }
        public double TotalReward { get; set; }
        public double AverageReward => AttackAttempts > 0 ? TotalReward / AttackAttempts : 0d;
        public double HitRate => AttackAttempts > 0 ? (double)Hits / AttackAttempts : 0d;
        public double EffectiveRate => AttackAttempts > 0 ? (double)(Hits + Displaced) / AttackAttempts : 0d;
    }

    public sealed class AIComparisonResult
    {
        public AIEvaluationReport Untrained { get; }
        public AIEvaluationReport Pretrained { get; }

        public AIComparisonResult(AIEvaluationReport untrained, AIEvaluationReport pretrained)
        {
            Untrained = untrained;
            Pretrained = pretrained;
        }
    }

    public static class AIProfileEvaluation
    {
        public static QLearningPolicy TrainBasePolicy(int attackEpisodes = 1500, int seed = 602026)
        {
            var policy = new QLearningPolicy();
            RunSimulation(policy, attackEpisodes, seed, "Pretraining", useEvaluationArchetypes: false);
            return policy;
        }

        public static AIComparisonResult EvaluateComparison(
            QLearningPolicy untrainedPolicy,
            QLearningPolicy pretrainedPolicy,
            int attackEpisodes = 300,
            int seed = 918273)
        {
            if (untrainedPolicy == null)
                throw new ArgumentNullException(nameof(untrainedPolicy));
            if (pretrainedPolicy == null)
                throw new ArgumentNullException(nameof(pretrainedPolicy));

            AIEvaluationReport untrainedReport = RunSimulation(
                untrainedPolicy, attackEpisodes, seed, "Untrained Evaluation", useEvaluationArchetypes: true);
            AIEvaluationReport pretrainedReport = RunSimulation(
                pretrainedPolicy, attackEpisodes, seed, "Pretrained Evaluation", useEvaluationArchetypes: true);

            return new AIComparisonResult(untrainedReport, pretrainedReport);
        }

        public static string FormatMarkdownReport(
            QProfileSnapshot baseSnapshot,
            AIComparisonResult comparison)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Aşama 6 · AI Profilleri ve Öğrenme Kanıtı Raporu");
            sb.AppendLine();
            sb.AppendLine("Bu rapor, `StateEncoder` (54 durum), `QLearningPolicy` (162 Q-hücresi) ve `AttackCoordinator` / `AttackAttemptTracker` kullanılarak eğitim senaryosundan bağımsız bir değerlendirme senaryosunda üretilmiştir.");
            sb.AppendLine();
            sb.AppendLine("## 1. `pretrained_base` Özeti");
            sb.AppendLine();
            sb.AppendLine($"- **Şema / Model:** `schemaVersion={baseSnapshot.SchemaVersion}`, `modelVersion={baseSnapshot.ModelVersion}`");
            sb.AppendLine($"- **Eğitim Güncellemesi (`trainingCount`):** {baseSnapshot.TrainingCount}");
            sb.AppendLine($"- **Başlangıç Epsilon (`pretrained_base`):** {baseSnapshot.Epsilon.ToString("0.0000", CultureInfo.InvariantCulture)}");
            sb.AppendLine();
            sb.AppendLine("## 2. Bağımsız Değerlendirme Karşılaştırması (Eğitimsiz vs Önceden Eğitilmiş)");
            sb.AppendLine();
            sb.AppendLine("| Metrik | Sıfırdan (`untrained_personal`) | Önceden Eğitilmiş (`pretrained_personal`) |");
            sb.AppendLine("|---|---:|---:|");
            sb.AppendLine($"| Başlangıç `trainingCount` | {comparison.Untrained.InitialTrainingCount} | {comparison.Pretrained.InitialTrainingCount} |");
            sb.AppendLine($"| Bitiş `trainingCount` | {comparison.Untrained.FinalTrainingCount} | {comparison.Pretrained.FinalTrainingCount} |");
            sb.AppendLine($"| Toplam Saldırı Denemesi | {comparison.Untrained.AttackAttempts} | {comparison.Pretrained.AttackAttempts} |");
            sb.AppendLine($"| Ziyaret Edilen Benzersiz Durum | {comparison.Untrained.UniqueStatesVisited} / {StateEncoder.StateCount} | {comparison.Pretrained.UniqueStatesVisited} / {StateEncoder.StateCount} |");
            sb.AppendLine($"| A1 (Mermi) Seçimi | {comparison.Untrained.A1Selections} ({Pct(comparison.Untrained.A1Selections, comparison.Untrained.AttackAttempts)}) | {comparison.Pretrained.A1Selections} ({Pct(comparison.Pretrained.A1Selections, comparison.Pretrained.AttackAttempts)}) |");
            sb.AppendLine($"| A2 (Bomba) Seçimi | {comparison.Untrained.A2Selections} ({Pct(comparison.Untrained.A2Selections, comparison.Untrained.AttackAttempts)}) | {comparison.Pretrained.A2Selections} ({Pct(comparison.Pretrained.A2Selections, comparison.Pretrained.AttackAttempts)}) |");
            sb.AppendLine($"| A3 (Hücum) Seçimi | {comparison.Untrained.A3Selections} ({Pct(comparison.Untrained.A3Selections, comparison.Untrained.AttackAttempts)}) | {comparison.Pretrained.A3Selections} ({Pct(comparison.Pretrained.A3Selections, comparison.Pretrained.AttackAttempts)}) |");
            sb.AppendLine($"| İsabet (`Hit`, +10) | {comparison.Untrained.Hits} ({Pct(comparison.Untrained.Hits, comparison.Untrained.AttackAttempts)}) | {comparison.Pretrained.Hits} ({Pct(comparison.Pretrained.Hits, comparison.Pretrained.AttackAttempts)}) |");
            sb.AppendLine($"| Yerinden Etme (`Displaced`, +1) | {comparison.Untrained.Displaced} | {comparison.Pretrained.Displaced} |");
            sb.AppendLine($"| Kaçırma (`Missed`, -3) | {comparison.Untrained.Missed} | {comparison.Pretrained.Missed} |");
            sb.AppendLine($"| Kesilme (`Interrupted`, -4) | {comparison.Untrained.Interrupted} | {comparison.Pretrained.Interrupted} |");
            sb.AppendLine($"| Ortalama Ödül / Saldırı | {comparison.Untrained.AverageReward.ToString("0.000", CultureInfo.InvariantCulture)} | {comparison.Pretrained.AverageReward.ToString("0.000", CultureInfo.InvariantCulture)} |");
            sb.AppendLine();
            sb.AppendLine("## 3. Gözlem ve Doğrulama");
            sb.AppendLine();
            sb.AppendLine("- Her iki profil de aynı `QLearningPolicy` sınıfını ve aynı değerlendirme tohumunu (`seed=918273`) kullanır; öğrenme yalnızca eylem seçme dağılımını günceller, gizli hız/hasar artışı uygulamaz.");
            sb.AppendLine("- Önceden eğitilmiş profil bağımsız değerlendirmede de çevrim içi güncellenmeye devam etmiştir (`trainingCount` artışı).");
            sb.AppendLine("- `pretrained_base` salt okunur kalır; kişisel uyarlamalar `untrained_personal.json` ve `pretrained_personal.json` dosyalarına ayrılır.");
            return sb.ToString();
        }

        private static string Pct(int part, int total)
        {
            if (total <= 0) return "0.0%";
            return (100d * part / total).ToString("0.0", CultureInfo.InvariantCulture) + "%";
        }

        private static AIEvaluationReport RunSimulation(
            QLearningPolicy policy,
            int attackEpisodes,
            int seed,
            string scenarioName,
            bool useEvaluationArchetypes)
        {
            var rng = new Random(seed);
            var coordinator = new AttackCoordinator(policy, rng);
            var visitedStates = new bool[StateEncoder.StateCount];

            var report = new AIEvaluationReport
            {
                ScenarioName = scenarioName,
                InitialTrainingCount = policy.TrainingCount
            };

            for (int i = 0; i < attackEpisodes; i++)
            {
                SampleObservation(rng, useEvaluationArchetypes,
                    out double distance, out PlayerActionBand actionBand,
                    out double weightKg, out DodgeReactionBand reaction);

                int state = StateEncoder.Encode(distance, actionBand, weightKg, reaction);
                AttackActions validActions = GetValidActionsForDistance(distance);
                if (!coordinator.TryBeginAttack(state, validActions, out AttackAttempt attempt))
                    continue;

                visitedStates[state] = true;
                report.AttackAttempts++;
                switch (attempt.Action)
                {
                    case AttackActions.A1: report.A1Selections++; break;
                    case AttackActions.A2: report.A2Selections++; break;
                    case AttackActions.A3: report.A3Selections++; break;
                }

                AttackOutcome outcome = SimulateOutcome(rng, attempt.Action, distance, actionBand, weightKg, reaction);
                SampleObservation(rng, useEvaluationArchetypes,
                    out double nextDistance, out PlayerActionBand nextActionBand,
                    out double nextWeight, out DodgeReactionBand nextReaction);
                int nextState = StateEncoder.Encode(nextDistance, nextActionBand, nextWeight, nextReaction);
                AttackActions nextValid = GetValidActionsForDistance(nextDistance);

                if (coordinator.TryResolve(attempt.ID, outcome, out AttackResolution resolution, nextState, nextValid))
                {
                    switch (resolution.Outcome)
                    {
                        case AttackOutcome.Hit: report.Hits++; break;
                        case AttackOutcome.Displaced: report.Displaced++; break;
                        case AttackOutcome.Missed: report.Missed++; break;
                        case AttackOutcome.Interrupted: report.Interrupted++; break;
                    }
                    if (resolution.Reward.HasValue)
                        report.TotalReward += resolution.Reward.Value;
                }
            }

            int unique = 0;
            for (int s = 0; s < StateEncoder.StateCount; s++)
            {
                if (visitedStates[s]) unique++;
            }
            report.UniqueStatesVisited = unique;
            report.FinalTrainingCount = policy.TrainingCount;
            return report;
        }

        private static void SampleObservation(
            Random rng,
            bool useEvaluationArchetypes,
            out double distance,
            out PlayerActionBand actionBand,
            out double weightKg,
            out DodgeReactionBand reaction)
        {
            double[] distPool = useEvaluationArchetypes
                ? new[] { 2.4, 3.3, 5.8, 7.6, 11.8, 14.5 }
                : new[] { 2.0, 3.6, 5.2, 8.4, 11.2, 13.8 };
            distance = distPool[rng.Next(distPool.Length)];

            int actionRoll = rng.Next(100);
            actionBand = actionRoll < 52
                ? PlayerActionBand.Moving
                : actionRoll < 86
                    ? PlayerActionBand.Stationary
                    : PlayerActionBand.FeastRitual;

            weightKg = rng.NextDouble() < 0.45 ? 58.0 : 95.0;

            int reactionRoll = rng.Next(100);
            reaction = reactionRoll < 35
                ? DodgeReactionBand.Early
                : reactionRoll < 70
                    ? DodgeReactionBand.LastMoment
                    : DodgeReactionBand.RareOrUnknown;
        }

        private static AttackActions GetValidActionsForDistance(double distance)
        {
            if (distance < 3.0)
                return AttackActions.A1 | AttackActions.A2 | AttackActions.A3;
            if (distance < 10.5)
                return AttackActions.A1 | AttackActions.A2 | AttackActions.A3;
            return AttackActions.A1 | AttackActions.A2;
        }

        private static AttackOutcome SimulateOutcome(
            Random rng,
            AttackActions action,
            double distance,
            PlayerActionBand actionBand,
            double weightKg,
            DodgeReactionBand reaction)
        {
            double hitProb;
            double displaceProb = 0.10;
            double interruptProb = 0.0;

            bool isHeavy = weightKg >= StateEncoder.HeavyWeightKg;
            bool isNear = distance < StateEncoder.NearLimitMeters;
            bool isMid = distance >= StateEncoder.NearLimitMeters && distance < StateEncoder.MidLimitMeters;
            bool isFar = !isNear && !isMid;

            switch (action)
            {
                case AttackActions.A1: // Food Projectile: best at mid/far and vs Early dodgers
                    if (isFar) hitProb = 0.62;
                    else if (isMid && reaction == DodgeReactionBand.Early) hitProb = 0.68;
                    else if (isMid) hitProb = 0.34;
                    else hitProb = 0.14;
                    if (actionBand == PlayerActionBand.Stationary) hitProb += 0.10;
                    break;

                case AttackActions.A2: // Food Bomb: best vs Heavy + Stationary/Feast or Rare dodgers
                    if (isHeavy && actionBand != PlayerActionBand.Moving) hitProb = 0.72;
                    else if (reaction == DodgeReactionBand.RareOrUnknown && !isNear) hitProb = 0.56;
                    else if (reaction == DodgeReactionBand.Early && !isHeavy) hitProb = 0.08;
                    else hitProb = 0.20;
                    displaceProb = 0.16;
                    break;

                case AttackActions.A3: // Dash Attack: best at Near vs Moving/LastMoment light targets; risky vs Heavy Near
                    if (isNear && !isHeavy) hitProb = 0.68;
                    else if (isMid && reaction == DodgeReactionBand.LastMoment) hitProb = 0.58;
                    else if (isNear && isHeavy) { hitProb = 0.18; interruptProb = 0.36; }
                    else hitProb = 0.10;
                    break;

                default:
                    return AttackOutcome.Missed;
            }

            hitProb = Math.Max(0.04, Math.Min(0.88, hitProb));
            double roll = rng.NextDouble();
            if (roll < interruptProb)
                return AttackOutcome.Interrupted;
            if (roll < interruptProb + hitProb)
                return AttackOutcome.Hit;
            if (roll < interruptProb + hitProb + displaceProb)
                return AttackOutcome.Displaced;
            return AttackOutcome.Missed;
        }
    }
}

using System;

namespace DontFeedTheBeast.AI
{
    public sealed class DodgeReactionHistory
    {
        private const int WindowSize = 5;
        private readonly DodgeReactionBand[] observations = new DodgeReactionBand[WindowSize];
        private int count;
        private int next;

        public DodgeReactionBand Band
        {
            get
            {
                if (count < 3)
                    return DodgeReactionBand.RareOrUnknown;

                int early = 0;
                int late = 0;
                for (int index = 0; index < count; index++)
                {
                    if (observations[index] == DodgeReactionBand.Early)
                        early++;
                    else if (observations[index] == DodgeReactionBand.LastMoment)
                        late++;
                }

                if (early > count / 2)
                    return DodgeReactionBand.Early;
                if (late > count / 2)
                    return DodgeReactionBand.LastMoment;
                return DodgeReactionBand.RareOrUnknown;
            }
        }

        // Record once per completed, valid warning using GameClock timestamps.
        public void RecordWarning(double start, double end, double? firstDodgeAt)
        {
            if (double.IsNaN(start) || double.IsInfinity(start) ||
                double.IsNaN(end) || double.IsInfinity(end) || start < 0 || end <= start)
                throw new ArgumentOutOfRangeException(nameof(end));

            DodgeReactionBand reaction = DodgeReactionBand.RareOrUnknown;
            if (firstDodgeAt is double dodge && dodge >= start && dodge < end)
            {
                reaction = dodge - start < (end - start) / 2
                    ? DodgeReactionBand.Early
                    : DodgeReactionBand.LastMoment;
            }

            observations[next] = reaction;
            next = (next + 1) % WindowSize;
            count = Math.Min(count + 1, WindowSize);
        }

        public void Clear()
        {
            count = 0;
            next = 0;
        }
    }
}

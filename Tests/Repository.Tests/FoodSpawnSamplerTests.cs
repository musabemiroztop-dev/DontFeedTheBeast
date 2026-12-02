using DontFeedTheBeast.Food;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public sealed class FoodSpawnSamplerTests
{
    [Test]
    public void SeededReplacementsFavorCommonAndKeepEveryRarityAvailable()
    {
        FoodRarity[] catalog =
        {
            FoodRarity.Common, FoodRarity.Common,
            FoodRarity.Uncommon, FoodRarity.Uncommon, FoodRarity.Uncommon,
            FoodRarity.Rare, FoodRarity.Rare
        };
        FoodRarity[] SampleRarities(int seed)
        {
            var random = new Random(seed);
            return Enumerable.Range(0, 2000)
                .Select(_ => FoodSpawnSampler.PickByRarity(random, catalog, item => item))
                .ToArray();
        }

        FoodRarity[] samples = SampleRarities(5226);
        Assert.That(SampleRarities(5226), Is.EqualTo(samples));
        Assert.That(SampleRarities(5227), Is.Not.EqualTo(samples));

        int common = samples.Count(item => item == FoodRarity.Common);
        int uncommon = samples.Count(item => item == FoodRarity.Uncommon);
        int rare = samples.Count(item => item == FoodRarity.Rare);
        Assert.That(common, Is.GreaterThan(uncommon));
        Assert.That(uncommon, Is.GreaterThan(rare));
        Assert.That(rare, Is.GreaterThan(100));
    }

    [Test]
    public void EqualSeedsRepeatAndDifferentSeedsVary()
    {
        var first = Sample(851);
        Assert.That(Sample(851), Is.EqualTo(first));
        Assert.That(Sample(852), Is.Not.EqualTo(first));
        Assert.That(first.Distinct().Count(), Is.EqualTo(first.Length));
        Assert.That(first.Any(p => p.X != MathF.Truncate(p.X) && p.Z != MathF.Truncate(p.Z)), Is.True);
    }

    [Test]
    public void SamplesReachTheWholeRectangleWithAModerateCentralBias()
    {
        var points = Sample(29, 1200);
        Assert.That(points.All(p => p.X is >= -19 and <= 19 && p.Z is >= -16 and <= 16), Is.True);

        foreach (int xSign in new[] { -1, 1 })
        foreach (int zSign in new[] { -1, 1 })
        {
            Assert.That(points.Any(p => p.X * xSign > 15f && p.Z * zSign > 12f),
                Is.True, $"Outer quadrant ({xSign}, {zSign})");
        }

        int central = points.Count(p => Math.Abs(p.X) < 9.5f && Math.Abs(p.Z) < 8f);
        Assert.That(central, Is.GreaterThan(340).And.LessThan(650));
    }

    [Test]
    public void FailedSearchIsBoundedAndSuccessStopsAtFirstClearSample()
    {
        int attempts = 0;
        bool Reject((float X, float Z) point)
        {
            attempts++;
            return false;
        }

        var random = new Random(81);
        Assert.That(FoodSpawnSampler.TryFind(random, -19, 19, -16, 16, Reject, out _), Is.False);
        Assert.That(attempts, Is.EqualTo(FoodSpawnSampler.MaximumAttempts));

        (float X, float Z) accepted = default;
        attempts = 0;
        bool AcceptThird((float X, float Z) point)
        {
            accepted = point;
            return ++attempts == 3;
        }

        Assert.That(FoodSpawnSampler.TryFind(random, -19, 19, -16, 16, AcceptThird, out var result), Is.True);
        Assert.That(result, Is.EqualTo(accepted));
        Assert.That(attempts, Is.EqualTo(3));
    }

    private static (float X, float Z)[] Sample(int seed, int count = 64)
    {
        var random = new Random(seed);
        var result = new (float X, float Z)[count];
        for (int i = 0; i < count; i++)
            Assert.That(FoodSpawnSampler.TryFind(random, -19, 19, -16, 16, _ => true, out result[i]), Is.True);
        return result;
    }
}

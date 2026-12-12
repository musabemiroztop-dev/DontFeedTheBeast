using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Tests
{
    public sealed class Stage8DMusicAssetTests
    {
        [Test]
        public void FestivalLoopImportsAsSampleAccuratePcm()
        {
            const string path = "Assets/_Game/Audio/Resources/Stage8D/FestivalArena.wav";
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            Assert.That(importer, Is.Not.Null);
            Assert.That(importer.defaultSampleSettings.compressionFormat, Is.EqualTo(AudioCompressionFormat.PCM));
            Assert.That(importer.defaultSampleSettings.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad));
            var loop = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            Assert.That(loop.channels, Is.EqualTo(2));
            Assert.That(loop.frequency, Is.EqualTo(24000));
            Assert.That(loop.samples, Is.EqualTo(1536000));
            var first = new float[2];
            var last = new float[2];
            Assert.That(loop.GetData(first, 0), Is.True);
            Assert.That(loop.GetData(last, loop.samples - 1), Is.True);
            for (int channel = 0; channel < loop.channels; channel++)
                Assert.That(Mathf.Abs(first[channel] - last[channel]), Is.LessThan(.005f));
        }
    }
}

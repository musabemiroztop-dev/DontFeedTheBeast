using System.Collections;
using NUnit.Framework;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace DontFeedTheBeast.Tests
{
    public sealed class RenderPipelineTests
    {
        [UnityTest]
        public IEnumerator QualitySettingsUseUniversalPipelineInPlayMode()
        {
            yield return null;

            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            Assert.That(pipeline, Is.Not.Null);
            Assert.That(pipeline.GetType().FullName,
                Is.EqualTo("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset"));
        }
    }
}

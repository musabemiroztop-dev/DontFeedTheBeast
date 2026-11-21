using NUnit.Framework;
using UnityEditor;
using UnityEngine.Rendering;

namespace DontFeedTheBeast.Tests
{
    public sealed class ProjectSettingsTests
    {
        [Test]
        public void SharedAssetsAreSerializedAsText()
        {
            Assert.That(EditorSettings.serializationMode, Is.EqualTo(SerializationMode.ForceText));
        }

        [Test]
        public void DefaultRenderPipelineIsUniversal()
        {
            RenderPipelineAsset pipeline = GraphicsSettings.defaultRenderPipeline;
            Assert.That(pipeline, Is.Not.Null);
            Assert.That(pipeline.GetType().FullName,
                Is.EqualTo("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset"));
        }
    }
}

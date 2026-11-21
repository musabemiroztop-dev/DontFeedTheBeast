using System.Reflection;
using System.Text.Json;
using NUnit.Framework;

namespace DontFeedTheBeast.Repository.Tests;

public class UnityProjectTests
{
    private static readonly string RepositoryRoot = typeof(UnityProjectTests).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "RepositoryRoot").Value!;

    [Test]
    public void EditorVersionUsesUnity63Lts()
    {
        string settings = File.ReadAllText(Path.Combine(RepositoryRoot, "ProjectSettings", "ProjectVersion.txt"));
        Assert.That(settings, Does.Match(@"(?m)^m_EditorVersion: 6000\.3\.\d+f\d+\r?$"));
    }

    [Test]
    public void ManifestDeclaresUrpAndUnityTestFramework()
    {
        string manifest = File.ReadAllText(Path.Combine(RepositoryRoot, "Packages", "manifest.json"));
        using JsonDocument document = JsonDocument.Parse(manifest);
        JsonElement dependencies = document.RootElement.GetProperty("dependencies");

        Assert.Multiple(() =>
        {
            Assert.That(dependencies.TryGetProperty("com.unity.render-pipelines.universal", out _), Is.True);
            Assert.That(dependencies.TryGetProperty("com.unity.test-framework", out _), Is.True);
        });
    }
}

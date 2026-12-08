#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DontFeedTheBeast.Tests
{
    /// <summary>Records sampled skinned poses after Animator and visual IK evaluation.</summary>
    internal sealed class ChefPoseCapture : IDisposable
    {
        private static readonly string[] MeshNames =
        {
            "Chef Uniform", "Chef Trousers & Boots", "Chef Sleeves & Hands"
        };

        private readonly Transform root;
        private readonly SkinnedMeshRenderer[] renderers;
        private readonly Transform[][] legs;
        private readonly BinaryWriter writer;
        private readonly Mesh baked = new();
        private readonly List<Vector3> vertices = new();

        internal ChefPoseCapture(string path, GameObject chef)
        {
            root = chef.transform;
            var skins = chef.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            renderers = Array.ConvertAll(MeshNames, name => skins.Single(skin => skin.name == name));
            var nodes = chef.GetComponentsInChildren<Transform>(true);
            legs = Array.ConvertAll(new[] { ".L", ".R" }, side =>
                Array.ConvertAll(new[] { "Thigh", "Shin", "Foot" },
                    bone => nodes.Single(node => node.name == bone + side)));

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            writer = new BinaryWriter(File.Create(path));
            writer.Write("C5FPOSE1");
            writer.Write(renderers.Length);
            foreach (var skin in renderers)
            {
                writer.Write(skin.name);
                using var data = MeshUtility.AcquireReadOnlyMeshData(skin.sharedMesh);
                using var positions = new NativeArray<Vector3>(data[0].vertexCount, Allocator.Temp);
                data[0].GetVertices(positions);
                vertices.Clear();
                foreach (Vector3 vertex in positions)
                    vertices.Add(vertex);
                writer.Write(vertices.Count);
                WriteVertices(skin);
            }
        }

        internal void Record(string label, float kilograms, double seconds, float floorWorldY)
        {
            writer.Write(label);
            writer.Write(kilograms);
            writer.Write(seconds);
            writer.Write(Time.frameCount);
            var floor = new Vector3(root.position.x, floorWorldY, root.position.z);
            writer.Write(root.InverseTransformPoint(floor).y);

            foreach (var leg in legs)
            {
                Vector3 hip = leg[0].position;
                Vector3 knee = leg[1].position;
                Vector3 ankle = leg[2].position;
                writer.Write(Vector3.Angle(hip - knee, ankle - knee));
                writer.Write(Vector3.Distance(hip, knee));
                writer.Write(Vector3.Distance(knee, ankle));
            }

            foreach (var skin in renderers)
            {
                skin.BakeMesh(baked);
                baked.GetVertices(vertices);
                WriteVertices(skin);
            }
        }

        private void WriteVertices(SkinnedMeshRenderer skin)
        {
            Matrix4x4 toRoot = root.worldToLocalMatrix * skin.localToWorldMatrix;
            foreach (Vector3 vertex in vertices)
            {
                Vector3 local = toRoot.MultiplyPoint3x4(vertex);
                writer.Write(local.x);
                writer.Write(local.y);
                writer.Write(local.z);
            }
        }

        public void Dispose()
        {
            writer.Dispose();
            Object.Destroy(baked);
        }
    }
}
#endif

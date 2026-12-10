using UnityEditor;
using UnityEngine;

namespace DontFeedTheBeast.Editor
{
    internal sealed class ChefAnimationPostprocessor : AssetPostprocessor
    {
        private const string ChefModel = "Assets/_Game/Art/Characters/Chef/Chef.fbx";

        private void OnPostprocessAnimation(GameObject root, AnimationClip clip)
        {
            if (assetPath != ChefModel)
                return;

            foreach (var binding in AnimationUtility.GetCurveBindings(clip))
            {
                if (binding.type == typeof(SkinnedMeshRenderer) &&
                    (binding.propertyName == "blendShape.WeightGain" ||
                     binding.propertyName == "blendShape.WeightLoss" ||
                     binding.propertyName == "blendShape.WeightSway" ||
                     binding.propertyName == "blendShape.WeightBulk"))
                {
                    // The weight visual owns these channels independently of the active clip.
                    AnimationUtility.SetEditorCurve(clip, binding, null);
                }
            }
        }
    }
}

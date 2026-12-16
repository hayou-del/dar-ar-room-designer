using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DarAR.Editor
{
    public sealed class ConfigureFloorProbe : IPreprocessBuildWithReport
    {
        private const string Root = "Assets/_DarAR";
        public int callbackOrder => 0;

        [InitializeOnLoadMethod]
        private static void QueueSetup() => EditorApplication.delayCall += Configure;

        [MenuItem("Dar AR/Configure iOS project")]
        public static void Configure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EnsureFolder(Root, "Art");
            EnsureFolder(Root, "Resources");
            EnsureFolder(Root + "/Resources", "DarAR");

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Root + "/Art/DarRenderer.asset");
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, Root + "/Art/DarRenderer.asset");
            }
            EnsureArBackground(renderer);

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Root + "/Art/DarURP.asset");
            if (pipeline == null)
            {
                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                var data = new SerializedObject(pipeline);
                var renderers = data.FindProperty("m_RendererDataList");
                if (renderers == null) throw new InvalidOperationException("URP renderer list unavailable.");
                renderers.arraySize = 1;
                renderers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                data.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(pipeline, Root + "/Art/DarURP.asset");
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            const string materialPath = Root + "/Resources/DarAR/ReferenceGold.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new InvalidOperationException("URP Lit shader unavailable.");
                var material = new Material(shader);
                material.SetColor("_BaseColor", new Color(0.79f, 0.635f, 0.29f));
                AssetDatabase.CreateAsset(material, materialPath);
            }

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.hayoudel.darar");
            PlayerSettings.iOS.cameraUsageDescription = "Dar AR uses the camera to detect room surfaces.";
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS)
            {
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new[] { GraphicsDeviceType.Metal });
            }
            AssetDatabase.SaveAssets();
        }

        private static void EnsureArBackground(UniversalRendererData renderer)
        {
            foreach (var feature in renderer.rendererFeatures)
                if (feature != null && feature.GetType().Name == "ARBackgroundRendererFeature") return;

            foreach (Type type in TypeCache.GetTypesDerivedFrom<ScriptableRendererFeature>())
            {
                if (type.Name != "ARBackgroundRendererFeature") continue;
                var feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(type);
                feature.name = "AR Background Renderer Feature";
                AssetDatabase.AddObjectToAsset(feature, renderer);
                renderer.rendererFeatures.Add(feature);
                var data = new SerializedObject(renderer);
                var featureMap = data.FindProperty("m_RendererFeatureMap");
                if (featureMap != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long localId))
                {
                    int index = renderer.rendererFeatures.Count - 1;
                    featureMap.arraySize = index + 1;
                    featureMap.GetArrayElementAtIndex(index).longValue = localId;
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorUtility.SetDirty(renderer);
                return;
            }

            throw new InvalidOperationException("AR Foundation AR Background Renderer Feature is unavailable.");
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform == BuildTarget.iOS) Configure();
        }
    }
}

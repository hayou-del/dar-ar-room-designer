using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace DarAR.Editor
{
    public static class MakeFloorProbe
    {
        private const string ScenePath = "Assets/_DarAR/Scenes/FloorProbe.unity";
        private const string MaterialPath = "Assets/_DarAR/Art/ReferenceGold.mat";

        [MenuItem("Dar AR/Create iPhone Floor Test")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }

            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                EditorUtility.DisplayDialog("Dar AR", "Open a Universal 3D project before creating this scene.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder("Assets/_DarAR/Scenes")) AssetDatabase.CreateFolder("Assets/_DarAR", "Scenes");
            if (!AssetDatabase.IsValidFolder("Assets/_DarAR/Art")) AssetDatabase.CreateFolder("Assets/_DarAR", "Art");
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                material.SetColor("_BaseColor", new Color(0.79f, 0.635f, 0.29f));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var session = new GameObject("AR Session");
            session.AddComponent<ARSession>();
            session.AddComponent<ARInputManager>();

            var root = new GameObject("XR Origin");
            var origin = root.AddComponent<XROrigin>();
            var planes = root.AddComponent<ARPlaneManager>();
            planes.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            var raycasts = root.AddComponent<ARRaycastManager>();

            var offset = new GameObject("Camera Offset");
            offset.transform.SetParent(root.transform, false);
            var cameraObject = new GameObject("AR Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(offset.transform, false);
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<ARCameraManager>();
            cameraObject.AddComponent<ARCameraBackground>();
            var driver = cameraObject.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(new InputAction("AR Position",
                InputActionType.Value, "<XRHMD>/centerEyePosition"));
            driver.rotationInput = new InputActionProperty(new InputAction("AR Rotation",
                InputActionType.Value, "<XRHMD>/centerEyeRotation"));
            driver.trackingStateInput = new InputActionProperty(new InputAction("AR Tracking",
                InputActionType.Value, "<XRHMD>/trackingState"));
            origin.CameraFloorOffsetObject = offset;
            origin.Camera = camera;

            var probe = new GameObject("Dar AR Floor Test").AddComponent<FloorProbe>();
            probe.arCamera = camera;
            probe.planes = planes;
            probe.raycasts = raycasts;
            probe.rulerMaterial = material;
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            PlayerSettings.productName = "Dar AR";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.hayoudel.darar");
            PlayerSettings.iOS.cameraUsageDescription = "Dar AR uses the camera to detect room surfaces for furniture placement.";
            PlayerSettings.iOS.targetOSVersionString = "16.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new[] { GraphicsDeviceType.Metal });
            AssetDatabase.SaveAssets();
        }
    }
}

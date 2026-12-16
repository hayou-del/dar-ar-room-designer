using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace DarAR
{
    public sealed class FloorProbe : MonoBehaviour
    {
        public Camera arCamera;
        public ARRaycastManager raycasts;
        public ARPlaneManager planes;
        public Material rulerMaterial;

        private readonly List<ARRaycastHit> hits = new();
        private Transform ruler;
        private bool hasFloor;
        private Pose floorPose;
        private string message = "";
        private GUIStyle heading, label, button;

        private void Update()
        {
            hasFloor = false;
            if (ARSession.state != ARSessionState.SessionTracking) return;
            if (!raycasts.Raycast(arCamera.pixelRect.center, hits, TrackableType.PlaneWithinPolygon)) return;

            foreach (var hit in hits)
            {
                var plane = planes.GetPlane(hit.trackableId);
                if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp) continue;
                floorPose = hit.pose;
                hasFloor = true;
                break;
            }
        }

        private void Place()
        {
            if (!hasFloor) return;
            if (ruler == null)
            {
                ruler = new GameObject("Dar AR · 1 m").transform;
                Block(ruler, new Vector3(0, 0.015f, 0), new Vector3(1f, 0.03f, 0.035f));
                for (int i = 0; i <= 10; i++)
                {
                    float length = i % 5 == 0 ? 0.14f : 0.075f;
                    Block(ruler, new Vector3(-0.5f + i * 0.1f, 0.022f, 0),
                        new Vector3(0.009f, 0.025f, length));
                }
            }

            Vector3 forward = Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up);
            Quaternion rotation = forward.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(forward, Vector3.up) : Quaternion.identity;
            ruler.SetPositionAndRotation(floorPose.position, rotation);
            message = "Placed · 1 metre across, marks every 10 cm";
        }

        private void Block(Transform parent, Vector3 position, Vector3 size)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = size;
            block.GetComponent<MeshRenderer>().sharedMaterial = rulerMaterial;
            Destroy(block.GetComponent<Collider>());
        }

        private void OnGUI()
        {
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
                label = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
                button = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold };
            }

            var safe = Screen.safeArea;
            float scale = Mathf.Max(0.1f, Mathf.Min(safe.width / 390f, safe.height / 620f));
            var previous = GUI.matrix;
            var previousColor = GUI.color;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float x = safe.x / scale + 12;
            float y = (Screen.height - safe.yMax) / scale + 9;
            float width = safe.width / scale - 24;
            float bottom = y + safe.height / scale - 18;
            GUI.color = new Color(0.086f, 0.227f, 0.42f, 0.98f);
            GUI.DrawTexture(new Rect(x, y, width, 99), Texture2D.whiteTexture);
            GUI.color = new Color(0.945f, 0.902f, 0.812f);
            GUI.Label(new Rect(x + 12, y + 8, width - 24, 35), "Dar AR", heading);
            string status = ARSession.state == ARSessionState.Unsupported ? "ARKit unavailable on this device."
                : hasFloor ? "Surface detected · place the reference at the crosshair."
                : "Move slowly and aim at a well-lit floor. Avoid tables.";
            GUI.Label(new Rect(x + 12, y + 46, width - 24, 45), status, label);

            float cx = Screen.width / (2 * scale), cy = Screen.height / (2 * scale);
            GUI.color = hasFloor ? new Color(0.79f, 0.64f, 0.29f) : Color.white;
            GUI.DrawTexture(new Rect(cx - 12, cy - 1, 24, 2), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(cx - 1, cy - 12, 2, 24), Texture2D.whiteTexture);
            GUI.color = Color.white;
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && hasFloor;
            if (GUI.Button(new Rect(x, bottom - 54, width, 54), "Place 1 m reference", button)) Place();
            GUI.enabled = wasEnabled;
            if (!string.IsNullOrEmpty(message))
            {
                GUI.color = new Color(0.086f, 0.227f, 0.42f);
                GUI.DrawTexture(new Rect(x, bottom - 88, width, 30), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(x + 9, bottom - 85, width - 18, 24), message, label);
            }
            GUI.matrix = previous;
            GUI.color = previousColor;
        }
    }
}

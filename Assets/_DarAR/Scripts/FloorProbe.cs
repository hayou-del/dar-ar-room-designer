using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace DarAR
{
    public sealed class FloorProbe : MonoBehaviour
    {
        [Serializable] private sealed class Item
        {
            public int id, fabric;
            public Vector3 position;
            public Quaternion orientation;
            public float angle, scale = 1;
        }

        [Serializable] private sealed class Design
        {
            public List<Item> items = new();
        }

        private readonly List<ARRaycastHit> hits = new();
        private readonly List<GameObject> models = new();
        private readonly Stack<string> undo = new();
        private Design design = new();
        private Camera view;
        private ARRaycastManager raycasts;
        private ARPlaneManager planes;
        private ARSession session;
        private Transform origin;
        private Pose surface;
        private bool ready, preview, evening, screenshot, relocalize;
        private int catalog, selected = -1, page, style;
        private Vector2 scroll;
        private string status = "";
        private Material gold;
        private Light lamp;
        private Vector3 cameraPosition;
        private Quaternion cameraRotation;
        private CameraClearFlags cameraClear;
        private Color cameraColor;
        private GameObject previewRoom;
        private readonly List<Material> materials = new();
        private GUIStyle title, body, action;
        private string SavePath => Path.Combine(Application.persistentDataPath, "dar-design.json");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartDesigner()
        {
            if (SceneManager.GetActiveScene().name != "FloorProbe") return;
            new GameObject("Dar AR Room Designer").AddComponent<FloorProbe>();
        }

        private void Awake()
        {
            view = Camera.main;
            raycasts = FindFirstObjectByType<ARRaycastManager>();
            planes = FindFirstObjectByType<ARPlaneManager>();
            session = FindFirstObjectByType<ARSession>();
            gold = Resources.Load<Material>("DarAR/ReferenceGold");
            origin = new GameObject("Room layout origin").transform;
            lamp = FindFirstObjectByType<Light>();
            if (planes) planes.requestedDetectionMode = PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;
        }

        private void Update()
        {
            ready = false;
            if (preview) return;
            if (Application.isEditor && page == 1 && !ARSession.state.Equals(ARSessionState.SessionTracking))
            {
                float side = (design.items.Count % 3 - 1) * 1.15f;
                float depth = (design.items.Count / 3) * 1.15f;
                surface = new Pose(new Vector3(side, DarCatalog.Items[CurrentId].Wall ? 1f : 0f, depth), Quaternion.identity);
                ready = true;
                return;
            }
            if (!raycasts || !planes || !view || ARSession.state != ARSessionState.SessionTracking) return;
            if (!raycasts.Raycast(view.pixelRect.center, hits, TrackableType.PlaneWithinPolygon)) return;
            bool wall = !relocalize && DarCatalog.Items[CurrentId].Wall;
            foreach (var hit in hits)
            {
                var plane = planes.GetPlane(hit.trackableId);
                if (!plane || plane.alignment != (wall ? PlaneAlignment.Vertical : PlaneAlignment.HorizontalUp)) continue;
                Vector3 forward = wall ? plane.transform.up : Vector3.ProjectOnPlane(view.transform.forward, Vector3.up);
                if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
                surface = new Pose(hit.pose.position, Quaternion.LookRotation(forward.normalized, Vector3.up));
                ready = true;
                return;
            }
        }

        private int CurrentId => selected < 0 ? catalog : design.items[selected].id;
        private void Remember() => undo.Push(JsonUtility.ToJson(design));

        private void Apply(Item item, int index)
        {
            var candidate = BoundsFor(item);
            for (int i = 0; i < design.items.Count; i++)
            {
                if (i == index) continue;
                var other = BoundsFor(design.items[i]);
                if (candidate.Intersects(other))
                {
                    status = "Espace occupé. Essaie un autre emplacement.";
                    return;
                }
            }
            Remember();
            if (index < 0)
            {
                selected = design.items.Count;
                design.items.Add(item);
            }
            else design.items[index] = item;
            Refresh();
            status = "";
        }

        private static Bounds BoundsFor(Item item)
        {
            Vector3 size = DarCatalog.Items[item.id].Size * item.scale;
            var r = item.orientation * Quaternion.Euler(0, item.angle, 0);
            Vector3 x = r * Vector3.right * size.x;
            Vector3 z = r * Vector3.forward * size.z;
            return new Bounds(item.position + Vector3.up * size.y / 2,
                new Vector3(Mathf.Abs(x.x) + Mathf.Abs(z.x), size.y, Mathf.Abs(x.z) + Mathf.Abs(z.z)) * .995f);
        }

        private void Place()
        {
            if (!ready) return;
            if (relocalize)
            {
                origin.SetPositionAndRotation(surface.position, surface.rotation);
                relocalize = false;
                Refresh();
                status = "Projet replacé.";
                return;
            }
            if (design.items.Count == 0)
            {
                var forward = Vector3.ProjectOnPlane(view.transform.forward, Vector3.up);
                var floor = surface.position;
                if (DarCatalog.Items[CurrentId].Wall) floor.y = view.transform.position.y - 1.5f;
                origin.SetPositionAndRotation(floor,
                    forward.sqrMagnitude > .001f ? Quaternion.LookRotation(forward) : Quaternion.identity);
            }
            Item item = selected < 0 ? new Item { id = catalog, fabric = style } : CopySelected();
            item.position = origin.InverseTransformPoint(surface.position);
            item.orientation = Quaternion.Inverse(origin.rotation) * surface.rotation;
            Apply(item, selected);
        }

        private Item CopySelected() => JsonUtility.FromJson<Item>(JsonUtility.ToJson(design.items[selected]));

        private void Refresh()
        {
            foreach (var model in models) Destroy(model);
            models.Clear();
            if (relocalize) return;
            foreach (var item in design.items)
            {
                var model = DarModels.Build(DarCatalog.Items[item.id], item.fabric, origin, MaterialFor);
                model.transform.localPosition = item.position;
                model.transform.localRotation = item.orientation * Quaternion.Euler(0, item.angle, 0);
                model.transform.localScale = Vector3.one * item.scale;
                models.Add(model);
            }
        }

        private Material MaterialFor(int id)
        {
            while (materials.Count <= id) materials.Add(null);
            if (materials[id] != null) return materials[id];
            var material = new Material(gold);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", id == 4 ? .65f : .25f);
            material.SetFloat("_Metallic", id == 4 ? .65f : 0);
            material.mainTexture = DarModels.Pattern(id);
            materials[id] = material;
            return material;
        }

        private void Save()
        {
            try { File.WriteAllText(SavePath, JsonUtility.ToJson(design)); status = "Projet enregistré sur cet appareil."; }
            catch (IOException) { status = "Impossible d’enregistrer le projet."; }
        }

        private void Load()
        {
            try
            {
                var saved = JsonUtility.FromJson<Design>(File.ReadAllText(SavePath));
                if (saved?.items == null) { status = "Projet illisible."; return; }
                Remember();
                design = saved;
                selected = -1;
                relocalize = design.items.Count > 0;
                Refresh();
                page = 1;
            }
            catch (IOException) { status = "Aucun projet enregistré."; }
            catch (ArgumentException) { status = "Projet illisible."; }
        }

        private void ToggleVisit()
        {
            if (!view) return;
            preview = !preview;
            var background = view.GetComponent<ARCameraBackground>();
            var manager = view.GetComponent<ARCameraManager>();
            var tracking = view.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>();
            if (preview)
            {
                cameraPosition = view.transform.position;
                cameraRotation = view.transform.rotation;
                cameraClear = view.clearFlags;
                cameraColor = view.backgroundColor;
            }
            if (background) background.enabled = !preview;
            if (tracking) tracking.enabled = !preview;
            if (manager) manager.enabled = !preview;
            if (planes) planes.enabled = !preview;
            if (raycasts) raycasts.enabled = !preview;
            if (session) session.enabled = !preview;
            view.clearFlags = preview ? CameraClearFlags.SolidColor : cameraClear;
            view.backgroundColor = preview ? new Color(.18f, .13f, .1f) : cameraColor;
            if (preview)
            {
                view.transform.SetPositionAndRotation(origin.TransformPoint(new Vector3(0, 1.5f, -3)), origin.rotation);
                previewRoom = new GameObject("Visit room");
                previewRoom.transform.SetPositionAndRotation(origin.position, origin.rotation);
                DarModels.Part(previewRoom.transform, PrimitiveType.Cube, new Vector3(0, -.08f, 0), new Vector3(9,.15f,9), MaterialFor(5));
                DarModels.Part(previewRoom.transform, PrimitiveType.Cube, new Vector3(0,1.5f,4.5f), new Vector3(9,3,.12f), MaterialFor(6));
                DarModels.Part(previewRoom.transform, PrimitiveType.Cube, new Vector3(-4.5f,1.5f,0), new Vector3(.12f,3,9), MaterialFor(0));
            }
            else
            {
                Destroy(previewRoom);
                view.transform.SetPositionAndRotation(cameraPosition, cameraRotation);
                evening = false;
                Lighting();
            }
        }

        private void Lighting()
        {
            if (!lamp) return;
            lamp.color = evening ? new Color(1f, .64f, .38f) : Color.white;
            lamp.intensity = evening ? .5f : 1.35f;
        }

        private System.Collections.IEnumerator Capture()
        {
            screenshot = true;
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot("DarAR-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png");
            yield return null;
            screenshot = false;
            status = "Capture enregistrée dans les fichiers de l’application.";
        }

        private void OnGUI()
        {
            if (screenshot) return;
            title ??= new GUIStyle(GUI.skin.label) { fontSize = 29, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(.95f, .89f, .77f) } };
            body ??= new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            action ??= new GUIStyle(GUI.skin.button) { fontSize = 16, fixedHeight = 42, wordWrap = true };
            var safe = Screen.safeArea;
            float factor = Mathf.Max(.1f, Mathf.Min(safe.width / 390f, safe.height / 700f));
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(factor, factor, 1));
            float x = safe.x / factor + 12, y = (Screen.height - safe.yMax) / factor + 10;
            float w = safe.width / factor - 24, h = safe.height / factor - 20;
            Panel(new Rect(x,y,w,84), new Color(.086f,.227f,.42f,.98f));
            GUI.Label(new Rect(x+14,y+5,w-28,42), "DAR AR    دار", title);
            int budget = 0;
            foreach (var item in design.items) budget += DarCatalog.Items[item.id].Price;
            GUI.Label(new Rect(x+14,y+46,w-28,31), $"{design.items.Count} objets   ·   {budget:N0} MAD indicatifs", body);
            if (page == 1 && !preview)
            {
                float cx = Screen.width / (factor * 2), cy = Screen.height / (factor * 2);
                var marker = ready ? new Color(.79f,.64f,.29f) : Color.white;
                Panel(new Rect(cx-11,cy-1,22,2),marker);
                Panel(new Rect(cx-1,cy-11,2,22),marker);
            }

            float area = page == 1 ? 290 : h - 96;
            var controls = new Rect(x,y+h-area,w,area);
            Panel(controls, new Color(.07f,.15f,.23f,.96f));
            controls.x += 10; controls.width -= 20; controls.y += 6; controls.height -= 12;
            GUILayout.BeginArea(controls);
            if (page == 0)
            {
                GUILayout.Label("Aménage ton salon marocain", title);
                GUILayout.Label("Balaye le sol avec la caméra. Vise une surface, puis place ton premier meuble. Le budget utilise des exemples de prix.", body);
                if (Button("Ouvrir le catalogue")) page = 2;
                if (Button("Recharger le projet enregistré")) Load();
            }
            else if (page == 2)
            {
                GUILayout.BeginHorizontal();
                if (Button("Retour")) page = 0;
                if (Button("Pièce")) page = 1;
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                for (int i = 0; i < 3; i++)
                    if (Button(new[] { "Fassi", "Chefchaouen", "Marrakchi" }[i])) style = i;
                GUILayout.EndHorizontal();
                GUILayout.Label("Finition · " + new[] { "Fassi", "Chefchaouen", "Marrakchi" }[style], body);
                scroll = GUILayout.BeginScrollView(scroll);
                string category = "";
                for (int i = 0; i < DarCatalog.Items.Length; i++)
                {
                    var entry = DarCatalog.Items[i];
                    if (category != entry.Category)
                    {
                        category = entry.Category;
                        GUILayout.Label(category, body);
                    }
                    if (Button(entry.Fr + " · " + entry.Price + " MAD"))
                    {
                        catalog = i; selected = -1; page = 3;
                    }
                }
                GUILayout.EndScrollView();
            }
            else if (page == 3)
            {
                var entry = DarCatalog.Items[catalog];
                GUILayout.Label(entry.Fr, title);
                GUILayout.Label($"{entry.En}   /   {entry.Ar}\n{entry.Size.x:F2} × {entry.Size.y:F2} × {entry.Size.z:F2} m\n{entry.Note}", body);
                if (Button("Placer dans ma pièce")) page = 1;
                if (Button("Catalogue")) page = 2;
            }
            else if (preview)
            {
                GUILayout.Label("Visite 3D", title);
                Row("Tourner", () => view.transform.Rotate(0, -25, 0, Space.World),
                    "Avancer", () => view.transform.position += view.transform.forward * .3f,
                    "Tourner", () => view.transform.Rotate(0, 25, 0, Space.World));
                Row(evening ? "Jour" : "Soir", () => { evening = !evening; Lighting(); },
                    "Retour AR", ToggleVisit, "Photo", () => StartCoroutine(Capture()));
            }
            else
            {
                var entry = DarCatalog.Items[CurrentId];
                string instruction = relocalize ? "Vise le sol pour replacer le projet."
                    : ready ? "Surface prête · " + entry.Fr : entry.Wall ? "Vise un mur dégagé." : "Balaye lentement le sol.";
                GUILayout.Label(instruction, body);
                Row("Catalogue", () => page = 2, relocalize ? "Replacer" : selected < 0 ? "Placer" : "Déplacer", Place, "Objet suivant", SelectNext);
                if (selected >= 0)
                {
                    Row("Pivoter", () => Edit(i => i.angle += 15), "Agrandir", () => Edit(i => i.scale = Mathf.Min(2, i.scale + .1f)),
                        "Réduire", () => Edit(i => i.scale = Mathf.Max(.5f, i.scale - .1f)));
                    Row("Tissu", () => Edit(i => i.fabric = (i.fabric + 1) % 3),
                        "Dupliquer", Duplicate, "Supprimer", Delete);
                }
                Row("Annuler", Undo, "Sauver", Save, "Photo", () => StartCoroutine(Capture()));
                Row("Accueil", () => page = 0, "Visite 3D", () => { if (!relocalize) ToggleVisit(); }, "Recharger", Load);
            }
            if (!string.IsNullOrEmpty(status)) GUILayout.Label(status, body);
            GUILayout.EndArea();
            GUI.matrix = matrix;
        }

        private bool Button(string caption) => GUILayout.Button(caption, action);
        private void Row(string a, Action first, string b, Action second, string c, Action third)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(a, action, GUILayout.Width(104))) first();
            if (GUILayout.Button(b, action, GUILayout.Width(104))) second();
            if (GUILayout.Button(c, action, GUILayout.Width(104))) third();
            GUILayout.EndHorizontal();
        }

        private static void Panel(Rect rect, Color color)
        {
            var saved = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = saved;
        }

        private void SelectNext()
        {
            if (design.items.Count > 0 && !relocalize) selected = (selected + 1) % design.items.Count;
        }

        private void Edit(Action<Item> edit)
        {
            if (selected < 0) return;
            var item = CopySelected();
            edit(item);
            Apply(item, selected);
        }

        private void Duplicate()
        {
            if (selected < 0) return;
            var copy = CopySelected();
            var sign = BoundsFor(copy).size.x + .04f;
            copy.position += Vector3.right * sign;
            Apply(copy, -1);
        }

        private void Delete()
        {
            if (selected < 0) return;
            Remember();
            design.items.RemoveAt(selected);
            selected = -1;
            Refresh();
        }

        private void Undo()
        {
            if (undo.Count == 0) return;
            design = JsonUtility.FromJson<Design>(undo.Pop());
            selected = -1;
            Refresh();
        }
    }
}

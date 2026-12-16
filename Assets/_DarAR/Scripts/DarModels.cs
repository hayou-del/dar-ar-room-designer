using System;
using UnityEngine;

namespace DarAR
{
    internal static class DarModels
    {
        internal static Transform Part(Transform parent, PrimitiveType mesh, Vector3 position, Vector3 size, Material material)
        {
            var part = GameObject.CreatePrimitive(mesh);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            part.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.Destroy(part.GetComponent<Collider>());
            return part.transform;
        }

        internal static GameObject Build(DarCatalog.Entry entry, int fabric, Transform parent, Func<int,Material> material)
        {
            var root = new GameObject(entry.Fr);
            root.transform.SetParent(parent, false);
            var mesh = new GameObject("Mesh").transform;
            mesh.SetParent(root.transform, false);
            mesh.localScale = entry.Size;
            void P(PrimitiveType type, float x, float y, float z, float w, float h, float d, int mat)
                => Part(mesh, type, new Vector3(x,y,z), new Vector3(w,h,d), material(mat));
            void B(float x,float y,float z,float w,float h,float d,int mat) => P(PrimitiveType.Cube,x,y,z,w,h,d,mat);
            void C(float x,float y,float z,float w,float h,float d,int mat) => P(PrimitiveType.Cylinder,x,y,z,w,h/2,d,mat);
            void S(float x,float y,float z,float w,float h,float d,int mat) => P(PrimitiveType.Sphere,x,y,z,w,h,d,mat);
            switch (entry.Shape)
            {
                case "sofa":
                    B(0,.17f,0,1,.25f,.96f,5);
                    B(0,.44f,.37f,1,.68f,.17f,5);
                    for (int i = -1; i <= 1; i++)
                    {
                        B(i*.325f,.39f,-.05f,.318f,.19f,.79f,fabric);
                        S(i*.32f,.66f,.24f,.33f,.58f,.29f,fabric);
                        B(i*.32f,.09f,-.48f,.05f,.03f,.02f,4);
                    }
                    break;
                case "pouf":
                case "cushion":
                    S(0,.5f,0,1,.98f,1,fabric);
                    C(0,.5f,0,.98f,.04f,.98f,4);
                    break;
                case "table":
                    C(0,.93f,0,1,.12f,1,5);
                    C(0,.88f,0,.97f,.05f,.97f,4);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4;
                        C(Mathf.Cos(a)*.32f,.45f,Mathf.Sin(a)*.32f,.075f,.85f,.075f,5);
                    }
                    C(0,.08f,0,.8f,.07f,.8f,5);
                    break;
                case "rug":
                    B(0,.5f,0,1,1,1,entry.Fr.Contains("rabati") ? 3 : 6);
                    break;
                case "panel":
                    B(0,.5f,0,1,1,.72f,5);
                    B(0,.5f,.38f,.94f,.94f,.24f,entry.Fr.Contains("Plâtre") ? 6 :
                        entry.Fr.Contains("Miroir") ? 7 : fabric);
                    break;
                case "lantern":
                    C(0,.08f,0,1,.12f,1,4);
                    C(0,.82f,0,1,.12f,1,4);
                    S(0,.85f,0,.85f,.29f,.85f,4);
                    S(0,.45f,0,.43f,.47f,.43f,2);
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4;
                        B(Mathf.Cos(a)*.42f,.45f,Mathf.Sin(a)*.42f,.055f,.72f,.055f,4);
                    }
                    break;
                case "vase":
                    S(0,.4f,0,1,.78f,1,2);
                    C(0,.8f,0,.52f,.27f,.52f,2);
                    C(0,.96f,0,.57f,.07f,.57f,4);
                    break;
                case "teapot":
                    S(0,.42f,0,.66f,.68f,.9f,4);
                    C(0,.72f,0,.39f,.11f,.52f,4);
                    S(0,.88f,0,.14f,.21f,.16f,4);
                    Part(mesh, PrimitiveType.Cylinder,new Vector3(.34f,.58f,0),new Vector3(.13f,.26f,.17f),material(4)).localRotation =
                        Quaternion.Euler(0,0,-33);
                    B(-.39f,.48f,0,.08f,.37f,.09f,4);
                    B(-.32f,.66f,0,.2f,.07f,.09f,4);
                    B(-.32f,.31f,0,.2f,.07f,.09f,4);
                    break;
                case "glasses":
                    for (int i = -1; i <= 1; i++)
                    {
                        C(i*.31f,.48f,0,.24f,.95f,.62f,7);
                        C(i*.31f,.85f,0,.248f,.08f,.64f,4);
                    }
                    break;
                case "tray":
                    C(0,.4f,0,1,.8f,1,4);
                    C(0,.87f,0,.84f,.12f,.84f,fabric);
                    break;
                case "arch":
                    B(-.43f,.34f,0,.14f,.68f,1,5);
                    B(.43f,.34f,0,.14f,.68f,1,5);
                    for (int i = 0; i <= 16; i++)
                    {
                        float a = i * Mathf.PI / 16;
                        B(Mathf.Cos(a)*.43f,.66f+Mathf.Sin(a)*.29f,0,.14f,.075f,1,5);
                    }
                    break;
                case "screen":
                    B(-.46f,.5f,0,.08f,1,1,5);
                    B(.46f,.5f,0,.08f,1,1,5);
                    for (int i = -4; i <= 4; i++) B(i*.095f,.5f,0,.026f,1,.5f,5);
                    for (int i = 0; i <= 10; i++) B(0,.05f+i*.09f,0,1,.028f,.67f,5);
                    break;
                case "fountain":
                    C(0,.14f,0,1,.28f,1,fabric);
                    C(0,.29f,0,.84f,.06f,.84f,7);
                    C(0,.56f,0,.15f,.52f,.15f,6);
                    C(0,.85f,0,.58f,.11f,.58f,fabric);
                    S(0,.94f,0,.11f,.12f,.11f,7);
                    break;
                case "plant":
                    C(0,.17f,0,.63f,.34f,.63f,2);
                    C(0,.35f,0,.72f,.08f,.72f,2);
                    C(0,.59f,0,.065f,.49f,.065f,5);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i * Mathf.PI * 2 / 7;
                        var leaf = Part(mesh,PrimitiveType.Sphere,
                            new Vector3(Mathf.Sin(a)*.24f,.57f+i*.049f,Mathf.Cos(a)*.24f),
                            new Vector3(.19f,.09f,.49f),material(8));
                        leaf.localRotation = Quaternion.Euler(-25,a*Mathf.Rad2Deg,0);
                    }
                    break;
            }
            return root;
        }

        internal static Texture2D Pattern(int id)
        {
            Color[] baseColors = { Hex(0x163A6B), Hex(0x376593), Hex(0xB5532F), Hex(0x8E2420),
                Hex(0xC9A24A), Hex(0x6B3F22), Hex(0xF1E6CF), Hex(0x8AA6AA), Hex(0x1F6B55) };
            var texture = new Texture2D(128,128,TextureFormat.RGBA32,true);
            var pixels = new Color[128*128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float u = (x%32-15.5f)/16, v = (y%32-15.5f)/16;
                float diamond = Mathf.Abs(u)+Mathf.Abs(v);
                float square = Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));
                Color paint = baseColors[id];
                if (id <= 2 && Mathf.Abs(Mathf.Min(square,diamond*.72f)-.5f)<.095f) paint = baseColors[6];
                if (id <= 2 && diamond<.24f) paint = baseColors[4];
                if ((id == 3 || id == 6) && Mathf.Abs(diamond-.92f)<.07f) paint = id == 3 ? baseColors[6] : baseColors[5];
                float grain = id == 5 ? Mathf.PerlinNoise(x*.035f,y*.25f) : Mathf.PerlinNoise(x*.54f,y*.57f);
                pixels[y*128+x] = paint * (.86f+grain*.22f);
                pixels[y*128+x].a = 1;
            }
            texture.SetPixels(pixels);
            texture.Apply(true,true);
            return texture;
        }

        private static Color Hex(int color) => new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);
    }
}

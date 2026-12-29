using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FireRescue
{
    public sealed class FirstLevelFurniture : MonoBehaviour
    {
        readonly Dictionary<string, (Mesh mesh, Material[] materials)> models = new();
        readonly List<Object> owned = new();
        Transform level;

        void Awake()
        {
            level = transform.root;
            if (!level.Find("Team Furniture 1124")) return;
            const string team = "Team Furniture 1124/";
            const string house = "User House 1027/";
            MoveFrontDoor(level.Find(house + "wall"), level.Find(house + "door.001"));
            Replace("Bed", team + "DoubleBed 1208", 90);
            // Face the two drawer banks toward the chair, leaving the other desk props in place.
            Replace("Desk", team + "ComputerDesk 1208", 180);
            Replace("Keyboard", team + "Keyboard 1208");
            Replace("Computer", house + "Computer placeholder/Computer 1208", 180);
            Replace("Book", house + "Requested book/Visual", 90);
            Replace("Bookshelf", house + "Bedroom bookcase/Visual", 90);
            Replace("Shower", team + "Shower/Shower 1208");
            Replace("Sink", team + "BathSink/BathSink 1208", 180);
            Replace("Washer", team + "Washer/Model", 180);
            Replace("Toilet", "Toilet Water Source/Visual/Model");
            Replace("Kitchen", house + "kitchen counter/Visual", 90);
            Replace("Fridge", house + "Refrigerator electrical fire");
            Replace("Bin", house + "trash can/Visual", 0, house + "trash can lid/Visual");
            var desk = level.Find(team + "ComputerDesk 1208");
            var keyboard = level.Find(team + "Keyboard 1208");
            var computer = level.Find(house + "Computer placeholder");
            var origin = desk.position;
            var destination = new Vector3(4.92f, origin.y, 5.38f);
            var turn = Quaternion.Euler(0, -90, 0);
            foreach (var part in new[] { desk, keyboard, computer })
            {
                part.position = destination + turn * (part.position - origin);
                part.rotation = turn * part.rotation;
            }
            // Sit on the left edge of the desktop, outside the monitor and keyboard.
            var deskTop = desk.Find("Desk");
            if (deskTop)
            {
                var top = deskTop.GetComponent<Renderer>().bounds;
                Create("Tower", new Bounds(new Vector3(top.min.x + .20f, top.max.y + .24f, top.center.z),
                    new Vector3(.292f, .48f, .488f)), 90, desk);
            }
            var table = level.Find(team + "RoundSideTable");
            table.position = new Vector3(2.40f, table.position.y, -4.32f);
            Place("Wine", 2.45f, .77f, 1.92f, 1.65f, .34f, 90);
            Place("TV", 2.24f, -5.02f, 1.96f, 1.45f, .49f, -90);
            Place("Shoes", 5.86f, -2.36f, .36f, .85f, 1.36f, 180);
            Place("Chair", 3.61f, -4.54f, .77f, .89f, 1.02f, 180);
            Place("Office", 5.62f, 4.14f, .64f, .96f, .57f, 56);
            Place("Rose", 1.77f, 2.76f, .78f, 1.74f, .78f, 180, false);
            Place("Plant", .47f, -4.98f, .63f, 1.27f, .63f);
            Place("Plant", 5.73f, -4.98f, .63f, 1.27f, .63f);
            Place("Bin", -1.17f, .36f, .47f, .72f, .47f);
            Place("Bin", -1.73f, .36f, .47f, .72f, .47f);
            Garden();
            DressMan();
        }

        void MoveFrontDoor(Transform wall, Transform door)
        {
            // The imported door mesh and handle share the house origin, not the door pivot.
            var panel = door.GetComponent<BoxCollider>();
            var target = new Vector3(4.50f, panel.center.y, -5.87f);
            var turn = Quaternion.Euler(0, 90, 0);
            var solid = wall.GetComponent<MeshCollider>();
            var art = wall.GetComponentInChildren<MeshFilter>();
            var opening = new Bounds(target, new Vector3(panel.size.z, panel.size.y, .2f));
            solid.sharedMesh = FrontEntranceMesh(solid.sharedMesh, opening, panel.center);
            art.sharedMesh = FrontEntranceMesh(art.sharedMesh, opening, panel.center);
            door.SetLocalPositionAndRotation(target - turn * panel.center, turn);
            Physics.SyncTransforms();
        }

        Mesh FrontEntranceMesh(Mesh source, Bounds opening, Vector3 oldDoor)
        {
            // Both the bevelled wall and its simpler physics mesh use house coordinates.
            // Cut only the straight south span. Each cut edge also contributes to the jamb.
            var vertices = new List<Vector3>(source.vertices);
            var indices = source.triangles;
            var faces = new List<int>(indices.Length + 144);
            var triangle = new int[3];
            var polygon = new int[4];
            for (int i = 0; i < indices.Length; i += 3)
            {
                int a = indices[i], b = indices[i+1], c = indices[i+2];
                var v = vertices[a]; var w = vertices[b]; var u = vertices[c];
                if (v.z > -5.7f || w.z > -5.7f || u.z > -5.7f ||
                    Mathf.Max(v.x, Mathf.Max(w.x, u.x)) <= opening.min.x ||
                    Mathf.Min(v.x, Mathf.Min(w.x, u.x)) >= opening.max.x)
                {
                    Face(a,b,c);
                    continue;
                }
                triangle[0] = a; triangle[1] = b; triangle[2] = c;
                Clip(opening.min.x, true);
                Clip(opening.max.x, false);
            }

            // Close the east doorway in the same mesh so spray and hose queries see it too.
            float half = opening.extents.x;
            var inner = new Vector3(oldDoor.x - .097f, source.bounds.min.y, oldDoor.z - half);
            var outer = inner + new Vector3(.2f, 0, 0);
            var up = Vector3.up * source.bounds.size.y;
            var span = Vector3.forward * (2 * half);
            Quad(inner, span, up);
            Quad(outer, up, span);
            Quad(inner + up, span, outer - inner);
            Quad(inner, outer - inner, span);
            var mesh = new Mesh { name = source.name + " - South entrance" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(faces, 0);
            mesh.RecalculateNormals();
            owned.Add(mesh);
            return mesh;

            void Clip(float x, bool left)
            {
                int count = 0, enter = -1, exit = -1;
                for (int j = 0; j < 3; j++)
                {
                    int from = triangle[j], to = triangle[(j + 1) % 3];
                    Vector3 p = vertices[from], q = vertices[to];
                    bool keep = left ? p.x <= x : p.x >= x;
                    if (keep) polygon[count++] = from;
                    if (keep == (left ? q.x <= x : q.x >= x)) continue;
                    int edge = vertices.Count;
                    vertices.Add(Vector3.Lerp(p, q, (x - p.x) / (q.x - p.x)));
                    polygon[count++] = edge;
                    if (keep) exit = edge; else enter = edge;
                }
                for (int j = 2; j < count; j++) Face(polygon[0],polygon[j-1],polygon[j]);
                if (enter < 0) return;
                int cap = vertices.Count;
                vertices.Add(new Vector3(x, opening.center.y, opening.center.z));
                vertices.Add(vertices[enter]); vertices.Add(vertices[exit]);
                Face(cap, cap+1, cap+2);
            }
            void Quad(Vector3 start, Vector3 a, Vector3 b)
            {
                int i = vertices.Count;
                vertices.Add(start); vertices.Add(start+a); vertices.Add(start+a+b); vertices.Add(start+b);
                Face(i,i+1,i+2); Face(i,i+2,i+3);
            }
            void Face(int a, int b, int c)
            {
                faces.Add(a); faces.Add(b); faces.Add(c);
            }
        }

        void Garden()
        {
            // Match the floor panels to the wall centre lines so grass cannot show through seams.
            FitFloor("Bathroom floor", -1.29f, .93f, .78f, 4.89f);
            FitFloor("Living floor", -2.58f, 6.2f, -5.78f, .84f);
            FitFloor("Bedroom floor", .91f, 6.21f, .81f, 5.9f);
            FitFloor("Kitchen floor", -6.23f, -2.23f, -5.78f, -.82f);
            FinishFloor("Living floor", new Color(.87f, .79f, .67f), true);
            FinishFloor("Bedroom floor", new Color(.82f, .73f, .62f), true);
            FinishFloor("Bathroom floor", new Color(.73f, .86f, .87f), false);
            FinishFloor("Kitchen floor", new Color(.88f, .85f, .77f), false);
            FinishFloor("Storage floor", new Color(.78f, .81f, .78f), false);
            var ground = level.Find("Ground").GetComponent<MeshRenderer>();
            var lawn = new Material(Shader.Find("Standard"));
            owned.Add(lawn);
            var turf = new Texture2D(128, 128, TextureFormat.RGB24, true);
            owned.Add(turf);
            for (int row = 0; row < turf.height; row++)
            for (int col = 0; col < turf.width; col++)
            {
                float shade = Mathf.PerlinNoise(col / 24f, row / 24f) * .75f +
                    Mathf.PerlinNoise(col / 4f, row / 4f) * .25f;
                turf.SetPixel(col, row, Color.Lerp(new Color(.39f,.63f,.32f), new Color(.72f,.85f,.47f), shade));
            }
            turf.Apply(true, true);
            lawn.mainTexture = turf;
            lawn.mainTextureScale = Vector2.one * 4;
            lawn.SetFloat("_Glossiness", 0);
            ground.sharedMaterial = lawn;
            GardenPath();
            var random = new System.Random(1215);
            for (int i = 0; i < 96; i++)
            {
                float x = (float)random.NextDouble() * 21 - 10.5f;
                float z = (float)random.NextDouble() * 12 - 6;
                if (Mathf.Abs(x) < 6.68f && (x > -2.65f || z < .1f || (x < -4 && z > 3))) continue;
                if (x < -3 && x > -5.8f && Mathf.Abs(x + 3.02f + .84f * z) < .62f) continue;
                float size = .23f + (float)random.NextDouble() * .32f;
                Place("Grass", x, z, size, size * .7f, size, random.Next(360), false);
            }
            Place("Mower", -6.27f, 1.58f, .72f, .86f, 1.12f, 24, false);
            for (int side = -1; side <= 1; side += 2)
            {
                Place("Fence", side * 8.42f, 0, .13f, .81f, 12, 0, false);
                Place("Fence", side * 8.42f, 5.94f, .13f, .81f, 3.5f, 90, false);
                Place("Fence", side * 8.42f, -5.94f, .13f, .81f, 3.5f, 90, false);
                for (int i = 0; i < 6; i++)
                {
                    float z = -5 + i * 1.93f + side * .36f;
                    float size = 1.25f + .31f * Mathf.Sin(i * 8 + side);
                    Place("Bush", side * (9.12f + .24f * Mathf.Sin(i)), z, size, size, size, 37 * i, false);
                    Place("Bush", side * 8.67f, z + .69f, .83f, .77f, .84f, 15 * i, false);
                    Place("Grass", side * (7.22f + .34f * Mathf.Cos(i)), z + .6f, .58f, .48f, .54f, 33 * i, false);
                }
            }
        }

        void FinishFloor(string name, Color baseColor, bool wood)
        {
            var floor = level.Find(name);
            var material = new Material(Shader.Find("Standard"));
            var pattern = new Texture2D(256, 256, TextureFormat.RGB24, true);
            owned.Add(material);
            owned.Add(pattern);
            for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                int row = y / (wood ? 32 : 64);
                int column = (x + (wood ? row * 53 : 0)) % 256;
                bool joint = wood ? y % 32 == 0 || column % 128 == 0 : x % 64 < 2 || y % 64 < 2;
                float variation = wood
                    ? .045f * Mathf.Sin(row * 31 + column / 128 * 17) + .035f * Mathf.PerlinNoise(x / 67f, y / 2f)
                    : ((x / 64 + row) % 2) * .027f;
                Color color = baseColor * (joint ? .81f : 1 + variation);
                color.a = 1;
                pattern.SetPixel(x, y, color);
            }
            pattern.Apply(true, true);
            material.mainTexture = pattern;
            material.mainTextureScale = new Vector2(floor.localScale.x, floor.localScale.z) / (wood ? 3.2f : 2.6f);
            material.SetFloat("_Glossiness", .08f);
            floor.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        void GardenPath()
        {
            // Low stepping stones join the two doors without adding hose or player obstacles.
            var stone = new Material(Shader.Find("Standard")) { color = new Color(.81f,.79f,.69f) };
            stone.SetFloat("_Glossiness", .1f);
            owned.Add(stone);
            var path = new[] {
                new Vector2(-3.47f,-.42f), new Vector2(-3.51f,.20f), new Vector2(-3.69f,.81f),
                new Vector2(-4.10f,1.36f), new Vector2(-4.63f,1.86f), new Vector2(-5.08f,2.39f),
                new Vector2(-5.39f,2.98f)
            };
            foreach (var point in path)
            {
                var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.name = "Garden stepping stone";
                var collider = slab.GetComponent<Collider>();
                collider.enabled = false;
                Destroy(collider);
                slab.transform.SetParent(level, false);
                slab.transform.localPosition = new Vector3(point.x, .096f, point.y);
                slab.transform.localScale = new Vector3(.65f, .02f, .38f);
                float curve = Mathf.Clamp01(1 - Mathf.Abs(point.y - 1.82f) / 1.8f);
                slab.transform.localRotation = Quaternion.Euler(0, -45 * curve, 0);
                slab.GetComponent<MeshRenderer>().sharedMaterial = stone;
            }
        }

        void FitFloor(string name, float left, float right, float bottom, float top)
        {
            var panel = level.Find(name);
            panel.localPosition = new Vector3((left + right) / 2, panel.localPosition.y, (bottom + top) / 2);
            panel.localScale = new Vector3(right - left, panel.localScale.y, top - bottom);
        }

        void Replace(string name, string path, float yaw = 0, string extra = null)
        {
            var anchor = level.Find(path);
            if (!anchor) return;
            var old = new List<MeshRenderer>(anchor.GetComponentsInChildren<MeshRenderer>());
            if (extra != null && level.Find(extra) is Transform other)
                old.AddRange(other.GetComponentsInChildren<MeshRenderer>());
            old.RemoveAll(r => !r.enabled || r.transform.parent.name == "Classified fire art");
            if (old.Count == 0) return;
            Bounds bounds = old[0].bounds;
            foreach (var renderer in old) bounds.Encapsulate(renderer.bounds);
            if (!Create(name, bounds, yaw, anchor)) return;
            foreach (var renderer in old) renderer.enabled = false;
        }

        void Place(string name, float x, float z, float width, float height, float depth, float yaw = 0, bool solid = true)
        {
            var bounds = new Bounds(new Vector3(x, .1f + height / 2, z), new Vector3(width, height, depth));
            var model = Create(name, bounds, yaw, level);
            if (model && solid) model.AddComponent<BoxCollider>();
        }

        internal bool FitStatue(Transform visual)
        {
            var old = visual.GetComponentInChildren<MeshRenderer>();
            if (!old || !Load("Statue")) return false;
            // Preserve the renderer tracked by the interaction outline and the original hose port.
            var source = visual.parent;
            var model = models["Statue"];
            var t = old.transform;
            if (t != visual && t.parent != visual) t.SetParent(visual, false);
            visual.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            visual.localScale = Vector3.one;
            old.GetComponent<MeshFilter>().sharedMesh = model.mesh;
            old.sharedMaterials = model.materials;
            t.localRotation = Quaternion.identity;
            var bounds = model.mesh.bounds;
            t.localScale = Vector3.one * (1.38f / bounds.size.y);
            t.localPosition = new Vector3(0, .69f, 0) - bounds.center * t.localScale.x;
            var outline = source.GetComponent<InteractionOutlineTarget>();
            if (outline) outline.Rebuild();
            return true;
        }

        GameObject Create(string name, Bounds target, float yaw, Transform parent)
        {
            if (!Load(name)) return null;
            var (mesh, materials) = models[name];
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = materials;
            Vector3 size = target.size;
            if (Mathf.Abs(yaw) == 90) size = new Vector3(size.z, size.y, size.x);
            var source = mesh.bounds.size;
            go.transform.localScale = new Vector3(size.x / source.x, size.y / source.y, size.z / source.z);
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            // The mower's handle was exported below the wheels. Flip around its local long axis.
            if (name == "Mower") go.transform.Rotate(0, 0, 180, Space.Self);
            go.transform.position = target.center - go.transform.TransformVector(mesh.bounds.center);
            go.transform.SetParent(parent, true);
            return go;
        }

        void DressMan()
        {
            var man = level.Find("Book rescue/Man");
            if (!man || !Load("Man")) return;
            var skins = man.GetComponentsInChildren<SkinnedMeshRenderer>();
            var jacket = System.Array.Find(skins, r => r.name == "Jacket");
            if (!jacket) return;
            var (mesh, materials) = models["Man"];
            mesh.bindposes = jacket.sharedMesh.bindposes;
            jacket.sharedMesh = mesh;
            jacket.sharedMaterials = materials;
            jacket.localBounds = mesh.bounds;
            jacket.updateWhenOffscreen = true;
            foreach (var skin in skins)
                if (skin.name.StartsWith("Hair_") || skin.name == "Trousers") skin.enabled = false;
        }

        bool Load(string name)
        {
            if (models.ContainsKey(name)) return true;
            try
            {
                using var reader = new BinaryReader(File.OpenRead(Path.Combine(Application.streamingAssetsPath, "Furniture", name + ".bytes")));
                var materials = new Material[reader.ReadInt32()];
                var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                owned.Add(mesh);
                var vertices = new List<Vector3>();
                var normals = new List<Vector3>();
                var uv = new List<Vector2>();
                var weights = new List<BoneWeight>();
                var faces = new int[materials.Length][];
                for (int i = 0; i < materials.Length; i++)
                {
                    var color = new Color(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                    // Both sides of the glass dome blend over the flower in the fixed view.
                    if (name == "Rose" && color.a < 1) color.a *= .3f;
                    var shader = Shader.Find(color.a < 1 ? "Sprites/Default" : "Standard");
                    var material = new Material(shader) { color = color.gamma };
                    owned.Add(material);
                    if (color.a == 1) material.SetFloat("_Glossiness", .22f);
                    int length = reader.ReadInt32();
                    if (length > 0)
                    {
                        var texture = new Texture2D(2, 2);
                        owned.Add(texture);
                        if (!texture.LoadImage(reader.ReadBytes(length), true)) throw new InvalidDataException(name);
                        material.mainTexture = texture;
                    }
                    materials[i] = material;
                    faces[i] = new int[reader.ReadInt32()];
                    for (int j = 0; j < faces[i].Length; j++)
                    {
                        faces[i][j] = vertices.Count;
                        if (name == "Man")
                            weights.Add(new BoneWeight {
                                boneIndex0 = reader.ReadByte(), boneIndex1 = reader.ReadByte(),
                                boneIndex2 = reader.ReadByte(), boneIndex3 = reader.ReadByte(),
                                weight0 = reader.ReadSingle(), weight1 = reader.ReadSingle(),
                                weight2 = reader.ReadSingle(), weight3 = reader.ReadSingle()
                            });
                        vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                        normals.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                        uv.Add(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
                    }
                }
                mesh.SetVertices(vertices);
                mesh.SetNormals(normals);
                mesh.SetUVs(0, uv);
                if (weights.Count > 0) mesh.boneWeights = weights.ToArray();
                mesh.subMeshCount = faces.Length;
                for (int i = 0; i < faces.Length; i++) mesh.SetTriangles(faces[i], i);
                models.Add(name, (mesh, materials));
                return true;
            }
            catch (System.Exception error)
            {
                Debug.LogWarning(name + ": " + error.Message);
                return false;
            }
        }

        void OnDestroy()
        {
            foreach (var asset in owned) Destroy(asset);
        }
    }
}

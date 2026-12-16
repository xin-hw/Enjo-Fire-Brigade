using System.Collections.Generic;
using UnityEngine;

namespace FireRescue
{
    // Stationary furniture uses its gameplay collider for both heat exposure and spray contacts.
    internal sealed class FurnitureIgnition
    {
        const float SamplePeriod = .20f;
        const float Reach = .84f;
        const float StartIntensity = .26f, FullIntensity = .70f;
        readonly List<Piece> pieces = new();
        readonly List<ObjectFire> sources = new();
        int primarySources;
        readonly Piece officeChair;
        readonly FireField floor;
        readonly Transform root;
        readonly WorldOutlineView outlines;
        readonly RaycastHit[] hits = new RaycastHit[16];
        float accumulator;
        bool linked;
        readonly BookRescueSequence story;

        sealed class Piece
        {
            public string Id;
            public Collider Body;
            public Bounds Bounds;
            public readonly List<Vector2Int> Cells = new();
            public ObjectFire Fire;
            public float Heat;
            public Vector3 HotSide;
            public FireKind Kind;
            public ClassifiedFireView View;
            public float Age;
            public bool Burst;
            public bool Study => Id is "ComputerDesk 1208" or "DoubleBed 1208" or "Office" or "Bedroom bookcase";
            public float HeatToCatch => Id switch
            {
                "Plant" or "Bin" or "trash can" => 1.75f,
                "Chair" or "DoubleBed 1208" or "Office" => 2.6f,
                "TV" or "Washer" => 4.1f,
                "kitchen counter" => 5.4f,
                _ => FireField.TileGrowthSeconds
            };
            public float GrowthSeconds => Id switch
            {
                "Bin" or "trash can" => 1.1f,
                "Plant" => 1.65f,
                "TV" => 2.8f,
                "Bedroom bookcase" or "Shoes" or "Wine" => 4.4f,
                _ => FireField.TileGrowthSeconds
            };
        }

        internal int Ignitions { get; private set; }
        internal int BurningCount
        {
            get
            {
                int count = 0;
                foreach (var piece in pieces)
                    if (piece.Fire && piece.Fire.IsBurning) count++;
                return count;
            }
        }
        internal int TvBursts { get; private set; }
        internal bool BookcaseBurning => pieces.Exists(p => p.Id == "Bedroom bookcase" && p.Fire && p.Fire.IsBurning);
        internal bool IsStudyFire(ObjectFire fire) => pieces.Exists(p => p.Study && p.Fire == fire);
        internal int Count => pieces.Count;
        internal bool HasStudyFire
        {
            get
            {
                foreach (var piece in pieces)
                    if (piece.Study && piece.Fire && piece.Fire.IsBurning) return true;
                return false;
            }
        }

        internal FurnitureIgnition(BookRescueSequence level)
        {
            story = level;
            root = story.transform.root;
            floor = story.Floor;
            outlines = Camera.main ? Camera.main.GetComponent<WorldOutlineView>() : null;
            Physics.SyncTransforms();
            foreach (var body in root.GetComponentsInChildren<Collider>())
            {
                if (!body.enabled || body.isTrigger || body.GetComponentInParent<ElementReceiver>()) continue;
                string id = body.name == "Furniture collision" ? body.transform.parent.name : body.name;
                if (id is not ("RoundSideTable" or "DoubleBed 1208" or "ComputerDesk 1208" or "Bedroom bookcase"
                    or "Chair" or "Office" or "Wine" or "TV" or "Shoes" or "Plant" or "Bin" or "trash can"
                    or "kitchen counter" or "Washer")) continue;
                var piece = new Piece { Id = id, Body = body, Bounds = body.bounds };
                if (id == "Office") officeChair = piece;
                pieces.Add(piece);
                Bounds b = piece.Bounds;
                int x0 = Mathf.Max(0, Mathf.FloorToInt((b.min.x - Reach - floor.Origin.x) / floor.CellSize));
                int z0 = Mathf.Max(0, Mathf.FloorToInt((b.min.z - Reach - floor.Origin.z) / floor.CellSize));
                for (int z = z0; z < floor.Height && floor.CellCenter(x0, z).z < b.max.z + Reach; z++)
                for (int x = x0; x < floor.Width && floor.CellCenter(x, z).x < b.max.x + Reach; x++)
                {
                    Vector3 point = floor.CellCenter(x, z);
                    if (b.SqrDistance(point) < Reach * Reach && Clear(point, piece, null))
                        piece.Cells.Add(new Vector2Int(x, z));
                }
            }
        }

        bool Clear(Vector3 point, Piece target, Collider source)
        {
            Vector3 end = target.Bounds.ClosestPoint(point);
            // A concave kitchen counter has a walkable opening inside its bounding box.
            if (target.Body is MeshCollider && !FindSurface(target, point, out _)) return false;
            point.y = end.y = floor.Origin.y + .32f;
            Vector3 ray = end - point;
            if (ray.sqrMagnitude < .0001f) return true;
            int count = Physics.RaycastNonAlloc(point, ray.normalized, hits, ray.magnitude, 1 << 8, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
                if (hits[i].collider != source && hits[i].collider != target.Body) return false;
            return true;
        }

        static bool FindSurface(Piece piece, Vector3 source, out Vector3 position)
        {
            Bounds b = piece.Bounds;
            Vector3 edge = b.ClosestPoint(source);
            Vector3 probe = Vector3.MoveTowards(edge, b.center, .09f);
            probe.y = b.max.y + .1f;
            if (piece.Body.Raycast(new Ray(probe, Vector3.down), out var hit, b.size.y + .2f))
            {
                position = hit.point;
                return true;
            }
            position = default;
            return false;
        }

        internal void Tick(float dt)
        {
            accumulator += dt;
            if (accumulator < SamplePeriod) return;
            accumulator -= SamplePeriod;
            if (!linked)
            {
                linked = true;
                sources.Add(story.SofaFire);
                sources.Add(story.ComputerFire);
                sources.Add(story.FridgeFire);
                if (story.ComputerSpread) sources.AddRange(story.ComputerSpread.Fires);
                primarySources = sources.Count;
            }
            foreach (var piece in pieces)
            {
                // Cached bounds describe the chair after it rolls back, not under the seated man.
                if (piece == officeChair && (story.AwaitingEntry ||
                    story.CurrentStage == BookRescueSequence.Stage.StandingUp)) continue;
                if (piece.Fire)
                {
                    if (piece.Fire.IsBurning) Burn(piece);
                    else piece.Fire.enabled = false;
                    continue;
                }
                float strongest = 0;
                foreach (var cell in piece.Cells)
                {
                    var state = floor.GetCell(cell.x, cell.y);
                    if (state.IsBurning)
                        Expose(piece, floor.CellCenter(cell.x, cell.y), state.Intensity, FireKind.Ordinary, ref strongest);
                }
                for (int i = 0; i < sources.Count; i++)
                {
                    ObjectFire source = sources[i];
                    if (!source || !source.IsBurning) continue;
                    var body = source.GetComponent<Collider>();
                    Vector3 point = body ? body.bounds.ClosestPoint(piece.Bounds.center) : source.transform.position;
                    float reach = i < primarySources ? Reach : .26f;
                    if (piece.Bounds.SqrDistance(point) <= reach * reach && Clear(point, piece, body))
                        Expose(piece, point, source.Intensity, source.Kind, ref strongest);
                }
                piece.Heat = Mathf.Max(0, piece.Heat + SamplePeriod * (strongest > 0 ? strongest : -.75f));
                if (piece.Heat >= piece.HeatToCatch) Ignite(piece);
            }
        }

        void Burn(Piece piece)
        {
            piece.Age += SamplePeriod;
            piece.Fire.GrowWhileBurning((FullIntensity - StartIntensity) * SamplePeriod / piece.GrowthSeconds, FullIntensity);
            piece.View.SurfaceSpread = Mathf.InverseLerp(StartIntensity, FullIntensity, piece.Fire.Intensity);
            if (piece.Id == "TV" && !piece.Burst && piece.Fire.Intensity >= FullIntensity)
            {
                piece.Burst = true;
                TvBursts++;
                piece.Fire.Ignite(1.08f);
                piece.View.BurstSparks();
            }
            if ((piece.Id is "Bin" or "trash can" && piece.Age > 6f) ||
                (piece.Id == "Plant" && piece.Age > 9f))
                piece.Fire.StartUnlit();
        }

        static void Expose(Piece piece, Vector3 point, float intensity, FireKind kind, ref float strongest)
        {
            float strength = Mathf.Clamp01(intensity) * (1 - piece.Bounds.SqrDistance(point) / (Reach * Reach));
            if (strength <= strongest) return;
            strongest = strength;
            piece.HotSide = point;
            piece.Kind = piece.Id is "TV" or "Washer" || (piece.Study && kind == FireKind.Electrical)
                ? FireKind.Electrical : FireKind.Ordinary;
        }

        void Ignite(Piece piece)
        {
            var fire = piece.Body.gameObject.AddComponent<ObjectFire>();
            fire.Configure(piece.Kind, StartIntensity);
            if (piece.Kind == FireKind.Electrical) fire.AllowPowder();
            piece.Fire = fire;
            sources.Add(fire);
            Ignitions++;
            Bounds b = piece.Bounds;
            Vector3 surface = Vector3.Lerp(b.ClosestPoint(piece.HotSide), b.center, .65f);
            surface.y = b.max.y - .03f;
            if (piece.Body is MeshCollider && FindSurface(piece, piece.HotSide, out var hit)) surface = hit;
            var along = b.size.x > b.size.z ? Vector3.right : Vector3.forward;
            float span = Mathf.Max(b.extents.x,b.extents.z);
            if (Vector3.Dot(piece.HotSide - b.center,along) > 0) along = -along;
            Vector3[] front = null;
            switch (piece.Id)
            {
                case "Chair":
                case "Office":
                    surface.y = b.center.y;
                    front = new[] { Vector3.up * (b.extents.y * .76f) };
                    break;
                case "Bedroom bookcase":
                case "Wine":
                case "Shoes":
                    surface.y = b.min.y + .23f * b.size.y;
                    if (piece.Id == "Shoes") surface.x = b.min.x;
                    else surface.z = b.min.z;
                    front = new[] { Vector3.up * (.32f * b.size.y), Vector3.up * (.64f * b.size.y) };
                    break;
                case "DoubleBed 1208":
                case "RoundSideTable":
                    surface = new Vector3(b.center.x,surface.y,b.center.z) - along * (.60f*span);
                    front = new[] { along * (.57f*span), along * (1.13f*span) };
                    break;
                case "ComputerDesk 1208":
                    surface.x = b.min.x + b.size.x * .16f;
                    surface.z = b.min.z + b.size.z * .22f;
                    break;
                case "TV":
                    surface = new Vector3(b.center.x,b.max.y,b.max.z);
                    front = new[] { Vector3.right * .46f, Vector3.left * .46f };
                    break;
                case "Washer":
                    surface.z = b.min.z;
                    surface.y = b.center.y;
                    front = new[] { Vector3.up * b.extents.y };
                    break;
            }
            var art = new GameObject("Furniture fire");
            art.SetActive(false);
            art.transform.SetParent(root, false);
            art.transform.position = surface;
            piece.View = art.AddComponent<ClassifiedFireView>();
            piece.View.Initialize(fire, new[] { Vector3.zero }, piece.Id == "TV" ? 1.7f : 1.38f);
            art.SetActive(true);
            if (front != null) piece.View.AddSurfaceFront(front);
            if (outlines) outlines.AddEffect(art.transform);
        }
    }
}

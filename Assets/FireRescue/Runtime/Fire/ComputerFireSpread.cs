using System;
using System.Collections.Generic;
using UnityEngine;

namespace FireRescue
{
    // Each appliance has a finite footprint of independent spray receivers.
    public sealed class ComputerFireSpread : MonoBehaviour
    {
        // The mask describes fuel, not an ignition sequence. One step per wave, no diagonals.
        static readonly Vector2Int[] Directions = { Vector2Int.down, Vector2Int.left, Vector2Int.right };
        const float ComputerFull = 2.8f;
        const float PatchFull = .40f;
        readonly Dictionary<Vector2Int, int> sites = new();
        readonly Queue<int> connected = new();
        FireField floor;
        Vector2Int[] grid;
        bool[] reached, spent;
        bool refrigerator;
        float interval;
        [SerializeField] ObjectFire computer;
        [SerializeField] CharacterController player;
        [SerializeField] WorldOutlineView outlines;
        [SerializeField] Vector3[] spreadPoints = Array.Empty<Vector3>();
        ObjectFire[] fires = Array.Empty<ObjectFire>();
        BoxCollider[] contacts = Array.Empty<BoxCollider>();
        int ignitedCount;
        float spreadAge;


        internal IReadOnlyList<ObjectFire> Fires => fires;
        internal int IgnitedCount => ignitedCount;
        internal bool IsBurning
        {
            get
            {
                if (computer.IsBurning) return true;
                foreach (var fire in fires)
                    if (fire.IsBurning) return true;
                return false;
            }
        }

        internal ComputerFireSpread CreateKitchenBranch(ObjectFire fridge, FireField field)
        {
            var branch = gameObject.AddComponent<ComputerFireSpread>();
            branch.refrigerator = true;
            branch.computer = fridge;
            branch.player = player;
            branch.outlines = outlines;
            branch.floor = field;
            branch.Build();
            return branch;
        }

        void Start()
        {
            if (refrigerator || spreadPoints.Length == 0) return;
            floor = GetComponent<BookRescueSequence>()?.Floor;
            Build();
        }

        void Build()
        {
            Vector3 origin;
            float dx, dz;
            var cells = new List<Vector2Int>();
            if (refrigerator)
            {
                origin = transform.InverseTransformPoint(computer.transform.position) + new Vector3(.57f, 0, -.46f);
                origin.y = .105f;
                dx = dz = .48f;
                interval = 3.6f;
                for (int row = 0; row < 3; row++)
                for (int col = 0; col < 2; col++)
                    cells.Add(new Vector2Int(col, -row));
            }
            else
            {
                // One feed under the PC, then two rows along the desk towards the bookcase.
                // The chair occupies the east end of the first row. Keep the south aisle clear.
                dx = dz = .60f;
                origin = transform.InverseTransformPoint(computer.transform.position);
                origin.y = spreadPoints[0].y;
                origin += new Vector3(-.24f, 0, -.62f);
                cells.Add(Vector2Int.zero);
                for (int row = 1; row <= 2; row++)
                {
                    for (int column = 0; column >= -2; column--)
                        cells.Add(new Vector2Int(column, -row));
                    if (row == 2) cells.Add(new Vector2Int(1, -row));
                }
            }
            grid = cells.ToArray();
            reached = new bool[grid.Length];
            spent = new bool[grid.Length];
            spreadPoints = new Vector3[grid.Length];
            for (int i = 0; i < grid.Length; i++)
            {
                sites.Add(grid[i], i);
                spreadPoints[i] = origin + new Vector3(grid[i].x * dx, 0, grid[i].y * dz);
            }
            fires = new ObjectFire[spreadPoints.Length];
            contacts = new BoxCollider[spreadPoints.Length];
            for (int i = 0; i < spreadPoints.Length; i++)
            {
                var patch = new GameObject(refrigerator ? "Fridge electrical fire" : "Study electrical fire");
                patch.SetActive(false);
                patch.transform.SetParent(transform, false);
                patch.transform.localPosition = spreadPoints[i];
                var contact = patch.AddComponent<BoxCollider>();
                contact.size = new Vector3(.50f, .62f, .46f);
                contact.center = Vector3.up * (contact.size.y * .5f);
                contact.enabled = false;
                contacts[i] = contact;
                var fire = patch.AddComponent<ObjectFire>();
                fire.Configure(computer.Kind, 0f);
                if (refrigerator) fire.AllowPowder();
                fires[i] = fire;

                patch.AddComponent<ClassifiedFireView>().Initialize(fire, new[] { Vector3.up * .02f }, 2.75f);
                patch.SetActive(true);
                if (outlines) outlines.AddEffect(patch.transform);
            }
        }

        internal void Ignite() => computer.Ignite(.65f);

        void SpreadWave()
        {
            if (grid == null || ignitedCount == fires.Length) return;
            Array.Clear(reached, 0, reached.Length);
            reached[0] = true;
            connected.Enqueue(0);
            while (connected.Count > 0)
            {
                int index = connected.Dequeue();
                var patch = fires[index];
                Vector3 point = patch.transform.position;
                if (!spent[index])
                {
                    if (floor && floor.TryGetCell(point, out var cell))
                    {
                        var state = floor.GetCell(cell.x, cell.y);
                        if (refrigerator && state.Powder > .08f) continue;
                    }
                    patch.Ignite(PatchFull * FireField.TileIgnition);
                    spent[index] = true;
                    ignitedCount++;
                    continue;
                }
                if (!patch.IsBurning || (!refrigerator && patch.Intensity < PatchFull)) continue;
                foreach (var direction in Directions)
                {
                    if (!sites.TryGetValue(grid[index] + direction, out int dest) || reached[dest]) continue;
                    if (floor && !floor.CanTransferHeat(point, fires[dest].transform.position)) continue;
                    reached[dest] = true;
                    connected.Enqueue(dest);
                }
            }
        }

        internal void Tick(float dt)
        {
            if (fires.Length == 0) return;
            if (computer.IsBurning && refrigerator)
            {
                spreadAge += dt;
                if (spreadAge >= interval)
                {
                    spreadAge -= interval;
                    SpreadWave();
                }
            }

            if (!refrigerator)
            {
                float step = dt / FireField.TileGrowthSeconds;
                // Once the circuit flashes over, keep the previous recovery rate during suppression.
                computer.GrowWhileBurning(ignitedCount == 0 ? (ComputerFull - .65f) * step : .28f * dt, ComputerFull);
                foreach (var patch in fires)
                    patch.GrowWhileBurning(PatchFull * (1f - FireField.TileIgnition) * step, PatchFull);
                if (computer.Intensity >= ComputerFull) SpreadWave();
            }
            for (int i = 0; i < fires.Length; i++)
            {
                if (refrigerator) fires[i].GrowWhileBurning(.13f * dt, PatchFull);
                if (contacts[i].enabled != fires[i].IsBurning)
                {
                    contacts[i].enabled = fires[i].IsBurning;
                    if (contacts[i].enabled && player) Physics.IgnoreCollision(player, contacts[i], true);
                }
            }
        }
    }
}

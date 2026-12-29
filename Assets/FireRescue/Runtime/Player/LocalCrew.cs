using UnityEngine;

namespace FireRescue
{
    internal static class LocalCrew
    {
        internal static LocalPlayerInput[] Players { get; private set; } = System.Array.Empty<LocalPlayerInput>();
        internal static void Prepare(Transform level)
        {
            Players = System.Array.Empty<LocalPlayerInput>();
            if (LocalPads.Count==0) return;
            var original=level.GetComponentInChildren<LocalPlayerInput>();
            if (!original) return;
            Players=new LocalPlayerInput[LocalPads.Count];
            Players[0]=original;
            original.Slot=0;
            // Clone the authored hierarchy before runtime meshes, joints and skin rigs are built.
            var staging=new GameObject("Crew staging");
            staging.SetActive(false);
            for(int i=1;i<Players.Length;i++)
            {
                var copy=Object.Instantiate(original,staging.transform,false);
                copy.name="Player "+(i+1);
                copy.Slot=i;
                Players[i]=copy;
                copy.transform.SetParent(original.transform.parent,false);
            }
            Object.Destroy(staging);
        }

        internal static void Place(Vector3 entry)
        {
            for(int i=0;i<Players.Length;i++)
            {
                var actor=Players[i];
                var cc=actor.GetComponent<CharacterController>();
                cc.enabled=false;
                actor.transform.SetPositionAndRotation(entry + Vector3.right*((i-(Players.Length-1)*.5f)*.89f), Quaternion.identity);
                cc.enabled=true;
                var hands=actor.GetComponent<PlayerCarryInteraction>();
                actor.GetComponent<HoseConnection>().Hands=hands;
                if (i==0) continue;
                var spray=actor.GetComponent<SprayEmitter>();
                spray.UseDropletBundle=true;
                var mist=new GameObject("Powder "+(i+1));
                mist.SetActive(false);
                mist.AddComponent<PowderSprayView>().Initialize(spray,Camera.main);
                mist.SetActive(true);
                var gas=new GameObject("Gas "+(i+1));
                gas.AddComponent<CarbonDioxideFlowView>().Initialize(spray,Camera.main);
            }
        }
    }
}

using UnityEngine;

namespace FireRescue
{
    public sealed class PlayerCarryInteraction : MonoBehaviour
    {
        const int FixedObstacles = 1 << 8;
        [SerializeField] Transform carryAnchor;
        [SerializeField] CarryItem[] items;
        [SerializeField] NpcItemRequest recipient;
        [SerializeField] FirefighterTools tools;
        [SerializeField] FirstReviewMission mission;
        [SerializeField] float reach = 1.55f;
        [SerializeField, Min(0f)] float pickupReach;
        public CarryItem HeldItem { get; private set; }
        public bool IsCarrying => HeldItem;
        internal FluidSource HeldSupply => HeldItem ? HeldItem.Supply : null;
        internal void TrackBottle(CarryItem bottle)
        {
            if (items!=null && System.Array.IndexOf(items,bottle)>=0) return;
            System.Array.Resize(ref items,(items?.Length??0)+1);
            items[items.Length-1]=bottle;
        }
        internal bool TakeBottle(CarryItem bottle)
        {
            if (!bottle || !bottle.Supply || HeldItem || !isActiveAndEnabled ||
                (mission && !mission.AllowsInput) || !bottle.Take(carryAnchor)) return false;
            HeldItem = bottle;
            NearbyItem = NearbyUnsafeItem = null;
            if (tools) tools.Stow();
            var connection = GetComponent<HoseConnection>();
            if (connection && connection.IsConnected) connection.Disconnect();
            if (items == null || System.Array.IndexOf(items, bottle) < 0)
            {
                // Keep this prop legible between the player's gloves at the fixed gameplay zoom.
                bottle.transform.localScale *= 1.38f;
                System.Array.Resize(ref items, (items?.Length ?? 0) + 1);
                items[items.Length - 1] = bottle;
            }
            return true;
        }
        public CarryItem NearbyItem { get; private set; }
        public CarryItem NearbyUnsafeItem {get;private set;}
        public bool CanDeliver => HeldItem && recipient && !recipient.IsFulfilled && recipient.CanAcceptHeldItem(HeldItem) &&
            Reachable(recipient.transform.position + Vector3.up);
        public void Initialize(Transform anchor, CarryItem[] available, NpcItemRequest target, FirefighterTools toolOwner, FirstReviewMission owner)
        { carryAnchor=anchor; items=available; recipient=target; tools=toolOwner; mission=owner; }
        public void RefreshNearby()
        {
            NearbyItem=null;NearbyUnsafeItem=null; if (items==null || (HeldItem && (!mission || !mission.BookRescue))) return;
            float radius = pickupReach > 0f ? pickupReach : reach;
            float best = float.PositiveInfinity;
            int priority = 0;
            foreach(var item in items)
            {
                if (!item || !item.isActiveAndEnabled || item.IsHeld || item.IsDelivered) continue;
                Vector3 d=item.transform.position-transform.position; d.y=0;
                float range = item.ItemId == "book" ? Mathf.Max(radius, 2.55f) : radius;
                if (d.sqrMagnitude >= range * range) continue;
                // After dropping cola beside the shelf, the next E should take the requested book.
                bool safe = item.IsSafeToTake;
                int rank = !safe ? 0 : item.Supply ? 1 : 2;
                if (rank < priority || (rank == priority && d.sqrMagnitude >= best) ||
                    !HasClearReach(item.transform.position)) continue;
                priority = rank;
                best=d.sqrMagnitude;
                if(safe){NearbyItem=item;NearbyUnsafeItem=null;}
                else{NearbyUnsafeItem=item;NearbyItem=null;}
            }
        }
        public bool Interact()
        {
            if (!isActiveAndEnabled || (mission && !mission.AllowsInput)) return false;
            if (HeldItem && CanDeliver && recipient.TryAccept(HeldItem)){HeldItem=null; return true;}
            RefreshNearby();
            var next = NearbyItem;
            if (HeldItem && (!mission || !mission.BookRescue)) return DropHeld();
            if (!next || !carryAnchor) return false;
            // Keep the chosen target while putting down the current item.
            if (HeldItem && !DropHeld()) return false;
            if (next.Supply) return TakeBottle(next);
            if (!next.Take(carryAnchor)) return false;
            HeldItem=next;NearbyItem=null;if(tools)tools.Stow();return true;
        }
        internal bool DropHeld()
        {
            if (!HeldItem || !isActiveAndEnabled || (mission && !mission.AllowsInput)) return false;
            if (HeldSupply)
            {
                Vector3 feet = transform.position;
                Vector3 point = feet + transform.forward * .53f;
                if (Physics.SphereCast(feet + Vector3.up * .24f, .11f, transform.forward, out _, .56f,
                        FixedObstacles | 1, QueryTriggerInteraction.Ignore))
                    point = feet;
                HeldItem.Drop(point + Vector3.up * .025f);
                HeldItem = null;
                if (tools) tools.Stop();
                return true;
            }
            Vector3 p=transform.position+transform.forward*.6f;
            if(Physics.SphereCast(transform.position+Vector3.up*.3f,.14f,transform.forward,out _,.6f,FixedObstacles,QueryTriggerInteraction.Ignore))
                p=transform.position;
            if(!Physics.Raycast(p+Vector3.up*2,Vector3.down,out var hit,4,1<<0,QueryTriggerInteraction.Ignore)) return false;
            HeldItem.Drop(hit.point+Vector3.up*.14f);HeldItem=null;return true;
        }
        public void DropOnDeath()
        {
            if(!HeldItem)return;
            HeldItem.Drop(transform.position+Vector3.up*.14f);HeldItem=null;
        }
        bool Reachable(Vector3 target)
        {
            Vector3 delta=target-transform.position;delta.y=0;
            return delta.sqrMagnitude <= reach * reach && HasClearReach(target);
        }

        bool HasClearReach(Vector3 target) => !Physics.Linecast(transform.position + Vector3.up * 1.15f,
            target, FixedObstacles, QueryTriggerInteraction.Ignore);
    }
}

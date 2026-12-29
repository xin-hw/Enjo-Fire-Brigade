using UnityEngine;

namespace FireRescue
{
    public sealed class BookRescueSequence : MonoBehaviour
    {
        public enum Stage { Seated, StandingUp, WalkingToFridge, TakingSoda, Drinking, Sharing, AwaitingBook, WaitingAtDesk }
        public const string Joke = "我懷疑妳是一本書耶\n不然怎麼越看越想睡？";
        internal const string BookTitle = "《如何正常跟人說話》";
        internal const float ImpactAt = 16.6f;
        internal const float IntroDuration = ImpactAt + 3.05f;
        internal const float IgnitionAt = ImpactAt + .21f;
        ComputerImpact impact;
        bool sparked;
        const float OfferDuration = .45f;
        const float HintAt = 8.5f;
        float fridgeMessageAge;
        const float ReplyDuration = 9.5f;
        const float ToastAt = 10f;
        const float SharingEnd = ToastAt + 9f;
        const float StandDuration = .55f;
        // First level only. Extra time to aim at the resident without changing extinguishing power.
        const float PowderReserve = 32f;
        const float ToiletRefillRate = 2.4f;
        float splashAge = float.PositiveInfinity, replyAge = float.PositiveInfinity;
        int waterReplies;
        bool Replying => replyAge < ReplyDuration && manFire.IsBurning;
        internal bool InIntro => CurrentStage == Stage.Seated;
        internal float IntroAge => stageAge;
        internal float ImpactFlash => InIntro && stageAge>=ImpactAt ? Mathf.Exp(-13*(stageAge-ImpactAt)) : 0;
        internal string Line => Replying ? (waterReplies == 1
            ? "妳越潑我冷水，\n我這身油越燒越旺\n要對人家負責喔～"
            : "還噴呀？\n這麼愛看人家\n為妳燃燒喔？") : CurrentStage switch
        {
            Stage.StandingUp or Stage.WalkingToFridge when MessageAge < 10f => "小姐，妳看起來好 hot\n需要一杯冰汽水嗎？",
            Stage.Drinking when fridgeMessageAge < HintAt => "汽水我拿無糖的，\n有妳就夠甜了",
            Stage.Drinking when fridgeMessageAge < HintAt + 14f => "想喝嗎？\n先幫人家\n把身上的火滅了\n汽水就給妳\n至於心裡那把火……\n妳就別管了♡",
            Stage.Sharing when stageAge < ToastAt => "不是吧小姐，\n你這麼主動喔？\n這麼快就想跟我\n白頭偕老了",
            Stage.Sharing when stageAge < SharingEnd => "汽水給妳，\n拉環留給我。\n等一下求婚要用。",
            _ => null
        };
        internal float MessageAge => Replying ? replyAge :
            CurrentStage == Stage.Drinking ? (fridgeMessageAge < HintAt ? fridgeMessageAge : fridgeMessageAge - HintAt) :
            CurrentStage == Stage.Sharing && stageAge >= ToastAt ? stageAge - ToastAt :
            CurrentStage == Stage.WalkingToFridge ? stageAge + greetingAge : stageAge;
        internal FireField Floor => field;
        internal FurnitureIgnition Furniture { get; private set; }
        ClassifiedFireView oilFront;
        PlayerCarryInteraction hands;
        CarryItem bottle, book;
        FluidSource powder;
        internal FluidSource Toilet { get; private set; }
        internal FluidSource Powder => powder;
        internal BreakableDoor Entry => entry;
        internal Vector3 Entrance => entryBounds.center;
        internal BreakableDoor StudyDoor => bedroom;
        internal BreakableDoor BathroomDoor { get; private set; }
        internal BreakableDoor KitchenDoor { get; private set; }
        internal CarryItem Book => book;
        BreakableDoor entry, bedroom;
        Bounds entryBounds;
        Vector3 hinge, doorClosed;
        Quaternion closedRotation;
        Camera view;
        Vector3 widePosition, chairOrigin, chairSeated, chairOffset;
        Quaternion wideRotation, chairRest, chairFacing;
        Transform chair;
        float wideSize, greetingAge, sofaStrength;
        bool hasCrossed, sofaCaught, handedOver;
        internal bool BottleGiven => handedOver;
        internal bool BottleHeld => bottle && bottle.IsHeld;
        internal bool StudyClosed => bedroom && !bedroom.IsBroken;
        internal bool AwaitingEntry => CurrentStage == Stage.WaitingAtDesk;
        bool ComputerAreaBurning => computerSpread ? computerSpread.IsBurning : computerFire.IsBurning;
        internal bool StudyFireActive => ComputerAreaBurning || Furniture.HasStudyFire;
        [SerializeField] FireField field;
        [SerializeField] FirstReviewMission mission;
        [SerializeField] HoseConnection hose;
        [SerializeField] BookRescueManPose man;
        [SerializeField] ObjectFire sofaFire, manFire, fridgeFire, computerFire;
        [SerializeField] ComputerFireSpread computerSpread;
        [SerializeField] FluidSource soda;
        [SerializeField] Vector3[] fridgeRoute;
        // Preserve the layout of the team's serialized level and existing Windows player.
        // The new fridge stays cold. This legacy data no longer drives any ignitions.
        [SerializeField, HideInInspector] Vector3[] fridgeHeatOffsets = System.Array.Empty<Vector3>();
        Vector2Int? lastTrailTile;
        float stageAge, oilAge;
        int waypoint;
        float walkSpeed;
        BoxCollider sofaBody;
        ClassifiedFireView cushions;
        float sofaHeat;

        public Stage CurrentStage { get; private set; }
        public bool AutomaticTick { get; set; } = true;
        public ObjectFire SofaFire => sofaFire;
        public ObjectFire ManFire => manFire;
        public ObjectFire FridgeFire => fridgeFire;
        public ObjectFire ComputerFire => computerFire;
        internal ComputerFireSpread ComputerSpread => computerSpread;
        public FluidSource Soda => soda;
        public Transform Man => man.transform;
        bool BookBlocked => Furniture.BookcaseBurning && !book.IsHeld && !book.IsDelivered;
        public bool CanTakeBook => handedOver && !BookBlocked;
        PlayerCarryInteraction[] team;
        PlayerCarryInteraction BookHolder()
        {
            if (team!=null)
                foreach(var actor in team) if(actor && actor.HeldItem==book) return actor;
            return hands && hands.HeldItem==book ? hands : null;
        }
        internal bool HoldingBook => book && BookHolder();
        PlayerCarryInteraction OfferTarget()
        {
            var target=hands;
            float best=float.PositiveInfinity;
            if(team!=null)
                foreach(var actor in team)
                {
                    float distance=(actor.transform.position-Man.position).sqrMagnitude;
                    if(actor.IsCarrying || distance>=best) continue;
                    best=distance;
                    target=actor;
                }
            return target;
        }
        bool Entered()
        {
            bool Inside(Vector3 p) => p.z>=entryBounds.max.z+.1f && p.x>=entryBounds.min.x && p.x<=entryBounds.max.x;
            if(team!=null) foreach(var actor in team) if(Inside(actor.transform.position)) return true;
            return Inside(hose.transform.position);
        }
        SprayEmitter emitter;
        float electricalWarningTime;
        internal bool ShowElectricalWarning => electricalWarningTime > 0;
        internal string ShelfHint
        {
            get
            {
                if (!handedOver || !book || book.IsHeld || book.IsDelivered || hose.transform.position.z < 1.2f ||
                    hose.transform.position.x < 1f) return null;
                if (BookBlocked) return null;
                return hands.NearbyItem == book ? "E　拿書" : "靠近拿書";
            }
        }
        internal Vector3 BookPosition => book.transform.position;
        public int TrailIgnitions { get; private set; }

        // Short interaction labels only. The player chooses the route and the tool.
        internal string ActionPrompt
        {
            get
            {
                var hands = BookHolder() ?? this.hands;
                if (team != null && !HoldingBook)
                    foreach (var member in team)
                        if (member && (member.HeldSupply || member.NearbyItem == book)) { hands = member; break; }
                if (hands.CanDeliver) return "E　交書";
                if (hands.NearbyItem == book && CanTakeBook) return "E　拿書";
                if (hands.HeldSupply)
                {
                    if (BookBlocked && soda.RemainingAmount <= 0) return "汽水用完，暫停後重來";
                    return "Q　放下汽水";
                }
                if (HoldingBook) return hands.NearbyItem && hands.NearbyItem.Supply ? "E　換回汽水" : "Q　放下書";
                if (hands.NearbyItem && hands.NearbyItem.Supply) return "E　拿汽水";
                if (manFire.IsBurning && powder.RemainingAmount <= 0) return "雕像沒粉了，暫停後重來";
                return null;
            }
        }

        public void Initialize(FireField floor, FirstReviewMission state, HoseConnection connection, BookRescueManPose actor,
            ObjectFire sofa, ObjectFire resident, ObjectFire fridge, ObjectFire computer, FluidSource bottle, Vector3[] route)
        {
            field = floor;
            mission = state;
            hose = connection;
            man = actor;
            sofaFire = sofa;
            manFire = resident;
            fridgeFire = fridge;
            computerFire = computer;
            soda = bottle;
            fridgeRoute = route;
        }

        void Awake()
        {
            field.EnableTileFire();
            soda.enabled = false;
            soda.gameObject.SetActive(false);
        }

        void Start()
        {
            manFire.OilContactedByWater += OnOilWater;
            emitter = hose.GetComponent<SprayEmitter>();
            if (emitter) emitter.ParticleImpacted += OnSprayImpact;
            Furniture = new FurnitureIgnition(this);
            SetUpOpening();
            oilFront = manFire.GetComponentInChildren<ClassifiedFireView>();
            if (oilFront) oilFront.AddSurfaceFront(new Vector3[]
            {
                new(.08f, .16f, .18f), new(-.39f, .24f, .16f), new(.43f, .25f, .10f)
            });
            sofaFire.SetCoolingScale(2.8f);
            sofaBody = sofaFire.GetComponent<BoxCollider>();
            cushions = sofaFire.GetComponentInChildren<ClassifiedFireView>();
            // Follow the upholstery towards the centre.
            if (cushions) cushions.AddSurfaceFront(new Vector3[]
            {
                new(.99f, .04f, -.14f), new(-.87f, .02f, -.22f),
                new(.58f, .02f, -.19f), new(-.53f, .03f, .01f),
                new(.36f, .08f, .11f), new(.26f, .01f, -.24f)
            });
        }

        void OnDestroy()
        {
            if (manFire) manFire.OilContactedByWater -= OnOilWater;
            if (emitter) emitter.ParticleImpacted -= OnSprayImpact;
            if (team != null)
                for (int i = 1; i < team.Length; i++)
                    if (team[i] && team[i].TryGetComponent<SprayEmitter>(out var other))
                        other.ParticleImpacted -= OnSprayImpact;
        }

        void OnSprayImpact(SprayEmitter.ParticleImpact impact)
        {
            if (impact.Element != ElementKind.Water || !impact.Collider || !mission.AllowsInput) return;
            var fire = impact.Collider.GetComponentInParent<ElementReceiver>() as ObjectFire;
            if (fire && fire.isActiveAndEnabled && fire.IsBurning && fire.Kind == FireKind.Electrical)
                electricalWarningTime = 3f;
        }

        void OnOilWater(float amount)
        {
            if (!isActiveAndEnabled || !mission.AllowsInput) return;
            bool freshSpray = splashAge > 1f;
            splashAge = 0;
            if (!freshSpray || replyAge < ReplyDuration || waterReplies >= 2) return;
            waterReplies++;
            replyAge = 0;
        }

        void Update()
        {
            if (AutomaticTick) Tick(Time.deltaTime);
        }

        void SetUpOpening()
        {
            hands = hose.GetComponent<PlayerCarryInteraction>();
            hose.Hands = hands;
            bottle = soda.gameObject.AddComponent<CarryItem>();
            bottle.InitializeCola(soda);
            sofaStrength = sofaFire.InitialIntensity;
            sofaFire.StartUnlit();
            var root = transform.root;
            Toilet = root.Find("Toilet Water Source").GetComponent<FluidSource>();
            Toilet.ConfigureCapacity((float)Toilet.Capacity, ToiletRefillRate);
            powder = root.Find("Baking Soda Source").GetComponent<FluidSource>();
            powder.ConfigureCapacity(PowderReserve);
            var house = root.Find("User House 1027");
            impact=computerFire.gameObject.AddComponent<ComputerImpact>();
            impact.Bind(house.Find("Computer placeholder/Computer 1208"));
            book = house.Find("Requested book").GetComponent<CarryItem>();
            entry = house.Find("door.001").GetComponent<BreakableDoor>();
            bedroom = house.Find("door.002").GetComponent<BreakableDoor>();
            BathroomDoor = house.Find("door.003").GetComponent<BreakableDoor>();
            KitchenDoor = house.Find("door.004").GetComponent<BreakableDoor>();
            doorClosed = bedroom.transform.position;
            closedRotation = bedroom.transform.rotation;
            var bounds = bedroom.BlockingCollider.bounds;
            hinge = bounds.center + Vector3.right * bounds.extents.x;

            var controller = hose.GetComponent<CharacterController>();
            bool enabledBefore = controller.enabled;
            controller.enabled = false;
            // Breaking the door disables its collider, so keep the original threshold.
            entryBounds = entry.BlockingCollider.bounds;
            var entrance = entryBounds.center;
            hose.transform.SetPositionAndRotation(new Vector3(entrance.x,.12f,entrance.z - 1.03f), Quaternion.identity);
            controller.enabled = enabledBefore;
            if(LocalCrew.Players.Length>0)
            {
                LocalCrew.Place(hose.transform.position);
                team=new PlayerCarryInteraction[LocalCrew.Players.Length];
                for(int i=0;i<team.Length;i++)
                {
                    team[i]=LocalCrew.Players[i].GetComponent<PlayerCarryInteraction>();
                    if(i!=0) team[i].GetComponent<SprayEmitter>().ParticleImpacted+=OnSprayImpact;
                }
            }
            Man.SetPositionAndRotation(new Vector3(4.71f,.115f,4.33f), Quaternion.identity);
            chair = root.Find("Office");
            if (chair)
            {
                var body = chair.GetComponent<BoxCollider>();
                chairOrigin = body.bounds.center;
                chairRest = chair.rotation;
                // Office has a +X backrest and an off-centre mesh pivot.
                chairOffset = Vector3.Scale(body.center, chair.lossyScale);
                chairFacing = Quaternion.FromToRotation(Vector3.left, Man.forward);
                chairSeated = new Vector3(Man.position.x, chairOrigin.y, Man.position.z) - Man.forward * .11f;
            }
            fridgeRoute = new[]
            {
                new Vector3(4.65f,.115f,3.29f), new Vector3(5.28f,.115f,2.4f),
                new Vector3(5.28f,.115f,-.27f), new Vector3(5.28f,.115f,-1.38f),
                new Vector3(.12f,.115f,-1.38f), new Vector3(.12f,.115f,-3.38f),
                new Vector3(-2.84f,.115f,-3.38f), new Vector3(-2.84f,.115f,-1.55f),
                new Vector3(-4.65f,.115f,-1.55f)
            };
            view = Camera.main;
            if (view)
            {
                widePosition = view.transform.position;
                wideRotation = view.transform.rotation;
                wideSize = view.orthographicSize;
            }
            Physics.SyncTransforms();
            FrameOpening();
        }

        void PositionChair(float roll)
        {
            if (!chair) return;
            var rotation = Quaternion.Slerp(chairFacing, chairRest, roll);
            var center = Vector3.Lerp(chairSeated, chairOrigin, roll);
            chair.SetPositionAndRotation(center - rotation * chairOffset, rotation);
        }

        void FrameOpening()
        {
            PositionChair(0);
            if (!view) return;
            float pullBack = Mathf.SmoothStep(0,1,Mathf.InverseLerp(ImpactAt+1.23f,IntroDuration,stageAge));
            float close = Mathf.SmoothStep(0,1,Mathf.InverseLerp(ImpactAt-.85f,ImpactAt-.18f,stageAge));
            var shot = Quaternion.Euler(49,-58,0);
            float distance = Vector3.Dot(Man.position-widePosition,wideRotation * Vector3.forward);
            var pivot = Man.position + new Vector3(0,1.04f,.44f) - shot * Vector3.right * .99f;
            var rotation = Quaternion.Slerp(shot,wideRotation,pullBack);
            pivot+=shot*Vector3.right*(.88f*close);
            view.orthographicSize = Mathf.Lerp(1.72f-.59f*close,wideSize,pullBack);
            var target = Vector3.Lerp(pivot,widePosition+wideRotation*Vector3.forward*distance,pullBack);
            view.transform.SetPositionAndRotation(target - rotation * Vector3.forward * distance +
                rotation * Vector3.right * (ImpactFlash * .079f * Mathf.Sin(108f*stageAge)), rotation);
            if (pullBack >= 1) view.transform.SetPositionAndRotation(widePosition,wideRotation);
        }

        internal void SkipOpening()
        {
            if (InIntro && !mission.IsPaused) stageAge = IntroDuration;
        }

        void OpenStudy(float angle)
        {
            if (!bedroom || bedroom.IsBroken) return;
            var swing = Quaternion.AngleAxis(angle, Vector3.up);
            bedroom.transform.SetPositionAndRotation(hinge + swing * (doorClosed - hinge), swing * closedRotation);
        }

        internal void Tick(float dt)
        {
            if (!mission || mission.IsPaused || mission.CurrentStatus != FirstReviewMission.Status.Active ||
                !float.IsFinite(dt) || dt <= 0) return;
            stageAge += dt;
            if (electricalWarningTime > 0) electricalWarningTime -= dt;
            splashAge += dt;
            replyAge += dt;
            if (InIntro)
            {
                man.Pose(dt,0,true,false,false,false,false);
                man.SlamDesk(stageAge - ImpactAt,impact.Contact);
                impact.Animate(stageAge - ImpactAt);
                if (!sparked && stageAge>=IgnitionAt)
                {
                    sparked=true;
                    if (computerSpread) computerSpread.Ignite();
                    else computerFire.Ignite(2.4f);
                }
                FrameOpening();
                if (stageAge >= IntroDuration) Enter(Stage.WaitingAtDesk);
                return;
            }

            float travelled = 0f;
            switch (CurrentStage)
            {
                case Stage.WaitingAtDesk:
                    if (!entry.IsBroken || !Entered())
                    {
                        man.Pose(dt,0,true,false,false,false,false);
                        return;
                    }
                    manFire.Ignite(3f);
                    Enter(Stage.StandingUp);
                    return;
                case Stage.StandingUp:
                    PositionChair(Mathf.SmoothStep(0, 1, stageAge / StandDuration));
                    if (stageAge >= StandDuration)
                    {
                        greetingAge = stageAge;
                        Enter(Stage.WalkingToFridge);
                    }
                    break;
                case Stage.WalkingToFridge:
                    if (waypoint == 2) OpenStudy(94f * Mathf.Clamp01((2.4f - Man.position.z) / .73f));
                    if (waypoint >= 3 && !hasCrossed)
                    {
                        OpenStudy(0);
                        hasCrossed = true;
                    }
                    if (WalkTo(fridgeRoute[waypoint], dt, out travelled) && ++waypoint == fridgeRoute.Length)
                        Enter(Stage.TakingSoda);
                    break;
                case Stage.TakingSoda:
                    Man.rotation = Quaternion.RotateTowards(Man.rotation,Quaternion.LookRotation(Vector3.left),dt*420f);
                    if (stageAge > .45f) soda.gameObject.SetActive(true);
                    if (stageAge >= 1.35f) Enter(Stage.Drinking);
                    break;
                case Stage.Drinking:
                    if (!Replying) fridgeMessageAge += dt;
                    Man.rotation = Quaternion.RotateTowards(Man.rotation,Quaternion.LookRotation(new Vector3(.7f,0,-1)),dt*340f);
                    if (!manFire.IsBurning) Enter(Stage.Sharing);
                    break;
                case Stage.Sharing:
                    // Finish the last sip and turn the bottle toward the firefighter before it changes hands.
                    var receiver=OfferTarget();
                    Vector3 toPlayer = Vector3.ProjectOnPlane(receiver.transform.position - Man.position, Vector3.up);
                    if (stageAge < 1f && toPlayer.sqrMagnitude > .01f)
                        Man.rotation = Quaternion.RotateTowards(Man.rotation, Quaternion.LookRotation(toPlayer), dt * 390f);
                    if (!handedOver && stageAge >= OfferDuration)
                    {
                        soda.enabled = true;
                        handedOver = receiver.TakeBottle(bottle);
                        if(handedOver && team!=null) foreach(var actor in team) actor.TrackBottle(bottle);
                        if (!handedOver) soda.enabled = false;
                    }
                    break;
            }

            // Once outside the study, ignite each crossed floor tile once, including both turns.
            if (travelled > 0 && waypoint >= 3 && manFire.IsBurning &&
                field.TryGetCell(Man.position, out var tile) && lastTrailTile != tile)
            {
                lastTrailTile = tile;
                if (!field.GetCell(tile.x,tile.y).IsBurning)
                {
                    field.Ignite(Man.position);
                    if (field.GetCell(tile.x,tile.y).IsBurning) TrailIgnitions++;
                }
            }
            if (!sofaCaught && manFire.IsBurning && sofaBody && sofaBody.bounds.SqrDistance(Man.position) < .68f*.68f)
            {
                sofaCaught = true;
                sofaFire.Ignite(sofaStrength);
            }
            SpreadSofaHeat(dt);
            if (oilFront && manFire.IsBurning)
            {
                oilAge += dt;
                oilFront.SurfaceSpread = Mathf.Clamp01(oilAge / 5f);
            }
            if (computerSpread) computerSpread.Tick(dt);
            Furniture?.Tick(dt);
            if (CurrentStage == Stage.Sharing && handedOver && stageAge >= SharingEnd) Enter(Stage.AwaitingBook);
            bool drinking = CurrentStage == Stage.Drinking && stageAge % 3.4f < 1.3f;
            bool hasBottle = !handedOver && soda.gameObject.activeSelf;
            man.Pose(dt, travelled, AwaitingEntry, hasBottle || CurrentStage == Stage.TakingSoda, drinking,
                CurrentStage == Stage.Sharing && stageAge < OfferDuration + .21f, false);
            if (hasBottle) man.GripBottle(soda.transform);
            if (CanTakeBook && BookHolder() is PlayerCarryInteraction holder)
            {
                Vector3 approach = Vector3.ProjectOnPlane(holder.transform.position - Man.position, Vector3.up);
                if (approach.sqrMagnitude > .01f && approach.sqrMagnitude < 9f)
                {
                    Man.rotation = Quaternion.RotateTowards(Man.rotation, Quaternion.LookRotation(approach), dt * 360f);
                    man.ReachForBook(Mathf.InverseLerp(2.8f, 1.55f, approach.magnitude));
                }
            }
        }
        void SpreadSofaHeat(float dt)
        {
            if (!sofaBody || !sofaFire.IsBurning || sofaHeat >= FireField.TileGrowthSeconds) return;
            sofaHeat += dt * Mathf.Clamp01(sofaFire.Intensity / Mathf.Max(.01f, sofaFire.InitialIntensity));
            if (cushions) cushions.SurfaceSpread = Mathf.Clamp01(sofaHeat / FireField.TileGrowthSeconds);
            if (sofaHeat < FireField.TileGrowthSeconds) return;

            // Heat crosses the exposed faces of the couch, never diagonal corners.
            Bounds bounds = sofaBody.bounds;
            field.TryGetCell(bounds.min, out var min);
            field.TryGetCell(bounds.max, out var max);
            for (int x = min.x; x <= max.x; x++)
            {
                LightEdge(x, min.y - 1);
                LightEdge(x, max.y + 1);
            }
            for (int z = min.y; z <= max.y; z++)
            {
                LightEdge(min.x - 1, z);
                LightEdge(max.x + 1, z);
            }

            void LightEdge(int x, int z)
            {
                Vector3 point = field.CellCenter(x, z);
                if (field.CanTransferHeat(bounds.ClosestPoint(point), point)) field.Ignite(point);
            }
        }

        bool WalkTo(Vector3 target, float dt, out float distance)
        {
            Vector3 previous = Man.position;
            float remaining = Vector3.Distance(previous, target);
            float targetSpeed = Mathf.Min(1.16f, Mathf.Sqrt(2 * 12f * remaining));
            walkSpeed = Mathf.MoveTowards(walkSpeed, targetSpeed, dt * 13f);
            Vector3 step = Vector3.MoveTowards(previous, target, walkSpeed * dt) - previous;
            Man.position = previous + step;
            distance = step.magnitude;
            if (step.sqrMagnitude > .000001f)
                Man.rotation = Quaternion.RotateTowards(Man.rotation, Quaternion.LookRotation(step), dt * 620f);
            return (Man.position - target).sqrMagnitude < .000001f;
        }

        void Enter(Stage next)
        {
            walkSpeed = 0;
            CurrentStage = next;
            stageAge = 0f;
        }
    }
}

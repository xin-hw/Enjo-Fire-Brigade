using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FireRescue
{
    public sealed partial class ReviewWaterSmoke
    {
        bool OnlyComputerBurns() => bookRescue.AwaitingEntry && !bookRescue.ManFire.IsBurning &&
            bookRescue.ComputerFire.IsBurning && !bookRescue.SofaFire.IsBurning &&
            !bookRescue.FridgeFire.IsBurning && bookRescue.ComputerSpread.IgnitedCount == 0 &&
            bookRescue.Furniture.Ignitions == 0 && field.BurningCount == 0 && bookRescue.TrailIgnitions == 0;

        IEnumerator EnterLivingRoom(BreakableDoor frontDoor, bool stopAtThreshold = false)
        {
            var center = frontDoor.BlockingCollider.bounds.center;
            var outside = center - Vector3.forward * .8f;
            var wall = frontDoor.transform.parent.Find("wall").GetComponent<MeshCollider>();
            Need(frontDoor.BlockingCollider.Raycast(new Ray(outside,Vector3.forward),out _,1.6f) &&
                wall.Raycast(new Ray(new Vector3(7.1f,1,-4.99f),Vector3.left),out _,1.6f),
                "South entrance closed and old east entrance sealed");
            var aim = view.WorldToViewportPoint(center);
            var feet = view.WorldToViewportPoint(input.transform.position);
            Need(aim.x > .5f && aim.x < 1 && aim.y > feet.y && feet.y > 0 &&
                Physics.Raycast(view.ViewportPointToRay(aim), out var hit, 100f, ~0, QueryTriggerInteraction.Ignore)
                && hit.collider == frontDoor.BlockingCollider, "Front door visible from the level camera above the starting player");
            yield return Axe(frontDoor);
            Need(OnlyComputerBurns(), "Breaking the entrance from outside keeps fire confined to PC");
            Need(!wall.Raycast(new Ray(outside, Vector3.forward),out _,1.6f) &&
                wall.Raycast(new Ray(outside + Vector3.left * .60f,Vector3.forward),out _,1.6f) &&
                wall.Raycast(new Ray(outside + Vector3.right * .60f,Vector3.forward),out _,1.6f),
                "Only the new doorway is open after breaking the door");
            if (Environment.GetCommandLineArgs().Contains("--verify-bathroom-grace"))
            {
                yield return Walk(new Vector3(center.x,.1f,center.z - .18f),.04f);
                for (int i = 0; i < 1200; i++)
                {
                    Step();
                    if (i % 12 == 11) yield return null;
                }
                Need(OnlyComputerBurns() && bookRescue.Line == null, "Twenty seconds outside the open door without spread");
            }
            for (int i = 0; i < 90 && bookRescue.AwaitingEntry; i++)
            {
                Step(Vector2.up,center + Vector3.forward);
                if (i % 4 == 3) yield return null;
            }
            Need(input.transform.position.z > center.z && bookRescue.CurrentStage == BookRescueSequence.Stage.StandingUp &&
                bookRescue.ComputerFire.IsBurning && bookRescue.ManFire.IsBurning && bookRescue.ComputerSpread.IgnitedCount == 0,
                "Only crossing the open doorway lights the resident");
            if (stopAtThreshold) yield break;
            yield return Walk(new Vector3(center.x,.1f,-3.65f));
            for (int i = 0; i < 40 && bookRescue.CurrentStage == BookRescueSequence.Stage.StandingUp; i++)
            {
                Step();
                if (i % 4 == 3) yield return null;
            }
        }

        IEnumerator VerifyBookRescue(Dictionary<string, BreakableDoor> doors)
        {
            var story = bookRescue;
            var arguments = Environment.GetCommandLineArgs();
            bool verifySofaWater = arguments.Contains("--verify-sofa-water");
            bool verifyOilWater = arguments.Contains("--verify-oil-water");
            bool verifySofaPowder = arguments.Contains("--verify-sofa-powder");
            bool verifyStudyDoor = arguments.Contains("--verify-study-door");
            bool verifyGasFlowView = arguments.Contains("--verify-gas-flow-view");
            bool verifyComputerSpread = arguments.Contains("--verify-computer-spread");
            var study = story.ComputerSpread;
            var guideHud = FindAnyObjectByType<ReviewMissionHud>();
            void CheckGuide(RescueGuide.Target expected)
            {
                var target = guideHud.GuideTarget;
                Need(target == expected, $"Guide points to {expected}, got {target}");
            }
            var gasView = FindAnyObjectByType<CarbonDioxideFlowView>();
            var art = view.GetComponent<FireWaterArtView>();
            var outlines = view.GetComponent<WorldOutlineView>();
            var pose = story.Man.GetComponent<BookRescueManPose>();
            var sofaEffects = story.SofaFire.GetComponentInChildren<ClassifiedFireView>();
            var sofa = story.SofaFire.GetComponent<BoxCollider>().bounds;
            if (arguments.Contains("--record-grid"))
            {
                Time.captureDeltaTime = 1f / 15f;
                StartCoroutine(RecordGrid());
            }
            Need(story.InIntro && !mission.AllowsInput && !story.ManFire.IsBurning &&
                !story.SofaFire.IsBurning && !story.ComputerFire.IsBurning && !story.Soda.gameObject.activeSelf,
                "Cold start at computer, controls locked and soda unavailable");
            var spawn = input.transform.position;
            mission.IsPaused = true;
            Step(Vector2.one, interact:true);
            Need(story.IntroAge == 0 && input.transform.position == spawn && spawn.z < -6 &&
                Mathf.Abs(spawn.x - doors["door.001"].BlockingCollider.bounds.center.x) < .05f,
                "Paused intro holds outside the south entrance");
            mission.IsPaused = false;
            bool filmSlam=arguments.Contains("--verify-slam");
            int firstStrikeFrame = Mathf.RoundToInt((BookRescueSequence.ImpactAt - 2.2f) / Dt) | 1;
            var messages = ReviewMissionHud.MessageTimes;
            for (int i = 1; i < messages.Length; i++)
                Need(messages[i] - messages[i-1] >= 2f, $"Opening message {i} remains readable for at least two seconds");
            Need(ReviewMissionHud.BlockedAt - messages[messages.Length-1] >= 3.5f &&
                BookRescueSequence.ImpactAt - .85f - ReviewMissionHud.BlockedAt >= 1.5f,
                "Time to read the book clue and the block before the slam");
            bool sawContact=false;
            for (int i=0; i<Mathf.CeilToInt(BookRescueSequence.IntroDuration / Dt) + 2 && story.InIntro; i++)
            {
                Step();
                if (story.InIntro && story.IntroAge<BookRescueSequence.IgnitionAt && story.ComputerFire.IsBurning)
                    Need(false,"PC ignited before the strike and sparks");
                if (story.InIntro && !sawContact && story.IntroAge>=BookRescueSequence.ImpactAt)
                {
                    sawContact=true;
                    var impact=story.ComputerFire.GetComponent<ComputerImpact>();
                    Need(!story.ComputerFire.IsBurning && Vector3.Distance(pose.BottleHand.position,impact.Contact)<.15f,
                        $"Strike before fire: wrist={pose.BottleHand.position:F3} monitor={impact.Contact:F3}");
                }
                if (filmSlam && i>=firstStrikeFrame && i%2==1)
                {
                    yield return null;
                    if (Application.isBatchMode) Capture($"slam-{(i-firstStrikeFrame)/2:D3}",jpeg:true);
                    else
                    {
                        yield return new WaitForEndOfFrame();
                        var shot=ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(output,$"slam-{(i-firstStrikeFrame)/2:D3}.jpg"),shot.EncodeToJPG(96));
                        Destroy(shot);
                    }
                }
                else if (i%4==3) yield return null;
            }
            Need(mission.AllowsInput && OnlyComputerBurns() && story.ComputerFire.Kind == FireKind.Electrical,
                "Impact ignites only the PC before entry");
            if(filmSlam) yield break;
            var atDesk = story.Man.position;
            if (arguments.Contains("--verify-hints"))
            {
                var hud=FindAnyObjectByType<ReviewMissionHud>();
                var panel=hud.HintPanel(false);
                Need(panel.xMin>1000 && panel.yMax==692 && panel.height==218,"Six hints at bottom right");
                mission.IsPaused=true;
                hud.AdvanceHints(1,true,true,true,true,true,true);
                mission.IsPaused=false;
                Need(hud.HintPanel(false)==panel,"Pause ignores key presses");
                var end=new WaitForEndOfFrame();
                for(int frame=0;frame<138;frame++)
                {
                    int tick=frame-12;
                    hud.AdvanceHints(1f/30,tick>=0,tick==24,tick==42,tick==60,tick==78,tick==96);
                    if(tick==27) Need(hud.HintPanel(false).height==184,"Held movement retires only its own row");
                    yield return end;
                    if(captureEvidence)
                    {
                        var grab=ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(Path.Combine(output,$"keys-{frame:D3}.png"),grab.EncodeToPNG());
                        Destroy(grab);
                    }
                }
                Need(hud.HintPanel(false)==Rect.zero,"No leftover glass after all keys");
                yield break;
            }
            if (arguments.Contains("--verify-reach-gas"))
            {
                var probe = new GameObject("Gas contact probe");
                var grid = probe.AddComponent<FireField>();
                grid.Simulate=false;
                grid.SetIgnitionSeeds(new[]{new Vector2Int(2,2)});
                grid.Configure(new Vector3(50,0,50),5,5,.5f);
                var point = grid.CellCenter(2,2);
                var reaction = probe.AddComponent<ElementReaction>();
                reaction.Initialize(grid);
                var flame = probe.AddComponent<ObjectFire>();
                var target = probe.AddComponent<BoxCollider>();
                probe.transform.position=point;
                foreach (FireKind kind in Enum.GetValues(typeof(FireKind)))
                {
                    flame.Configure(kind,1);
                    reaction.ApplySpray(ElementKind.CarbonDioxide,point,Vector3.down,2,target,.35f,0);
                    Need(!flame.IsBurning, $"Gas extinguishes {kind}");
                }
                reaction.ApplySpray(ElementKind.CarbonDioxide,point+Vector3.up,Vector3.down,2,null,.35f,0);
                Need(grid.IsBurningAt(point),"Elevated gas cannot reach the tile underneath");
                reaction.ApplySpray(ElementKind.CarbonDioxide,point,Vector3.down,2,null,.35f,0);
                var cell=grid.GetCell(2,2);
                Need(!cell.IsBurning && cell.Powder==0 && cell.Wetness==0,"Gas clears floor without residue");
                Destroy(probe);
                var door=doors["door.001"];
                var bounds=door.BlockingCollider.bounds;
                var body=input.GetComponent<CharacterController>();
                body.enabled=false;
                input.transform.position=new Vector3(bounds.center.x,spawn.y,bounds.min.z-1.68f);
                body.enabled=true;
                Physics.SyncTransforms();
                yield return Axe(door);
                Need(tools.LastHit.distance>1.3f,"Door hit beyond old reach at "+tools.LastHit.distance);
                yield break;
            }
            var chair = story.transform.root.Find("Office");
            var seat = chair.GetComponent<BoxCollider>();
            Need(Vector3.Dot(-chair.right, story.Man.forward) > .999f &&
                Vector3.ProjectOnPlane(seat.bounds.center + story.Man.forward * .11f - atDesk, Vector3.up).magnitude < .025f,
                "Office chair faces keyboard and seat lines up under resident");
            var mower = story.transform.root.Find("Mower");
            Need(mower.up.y < -.99f && Mathf.Abs(mower.GetComponent<Renderer>().bounds.min.y - .1f) < .01f,
                "Inverted mower mesh corrected with wheels on the lawn");
            Need(story.AwaitingEntry && story.Line == null && story.ActionPrompt == null,
                "Controls unlock without a premature interaction or greeting before the door breaks");
            int waveTicks = Mathf.CeilToInt(FireField.TileGrowthSeconds / Dt);
            if (arguments.Contains("--verify-hot-edge"))
            {
                VerifySurfacePhysicsEdges();
                yield break;
            }
            if (verifyComputerSpread || arguments.Contains("--verify-fire-grid") || arguments.Contains("--verify-study-cut"))
                yield return EnterLivingRoom(doors["door.001"], true);
            if (arguments.Contains("--verify-study-cut"))
            {
                for (int tick = 0; tick < 2 * (waveTicks + 1) && study.IgnitedCount < 2; tick++) Step();
                Need(study.IgnitedCount == 2, "An early electrical front exists");
                // Isolate propagation from aiming. The main walkthrough tests actual gas delivery.
                study.Fires[1].Receive(ElementKind.CarbonDioxide, 2f);
                for (int tick = 0; tick < 600; tick++)
                {
                    Step();
                    if (tick % 8 == 7) yield return null;
                }
                Need(story.ComputerFire.IsBurning && study.Fires[0].IsBurning && !study.Fires[1].IsBurning &&
                    study.IgnitedCount == 2 && !story.BottleGiven,
                    "An extinguished front prevents new patches without handing over cola");
                yield break;
            }
            if (verifyComputerSpread || arguments.Contains("--verify-fire-grid"))
            {
                var testFloor = new GameObject("Tile growth check").AddComponent<FireField>();
                testFloor.Simulate = false;
                testFloor.SetIgnitionSeeds(new[] { new Vector2Int(4, 4) });
                testFloor.Configure(Vector3.zero, 10, 10, .25f);
                testFloor.EnableTileFire(.5f);
                float span = FireField.TileGrowthSeconds;
                testFloor.Step(span * .5f);
                float mid = testFloor.GetCell(2, 2).Intensity;
                Need(field.UsesTileFire && testFloor.BurningCount == 1 && mid > FireField.TileIgnition && mid < 1,
                    "One growing flame and no early satellites");
                testFloor.Step(span * .5f + .001f);
                Need(testFloor.BurningCount == 5 && testFloor.GetCell(2,2).Intensity == 1 &&
                    testFloor.GetCell(1,2).IsBurning && testFloor.GetCell(3,2).IsBurning &&
                    testFloor.GetCell(2,1).IsBurning && testFloor.GetCell(2,3).IsBurning,
                    "Only the four edge neighbours catch at full size");
                testFloor.ApplyWater(testFloor.CellCenter(1,2),3f,.1f);
                testFloor.Step(span + .001f);
                Need(!testFloor.GetCell(0,2).IsBurning && testFloor.GetCell(4,2).IsBurning &&
                    testFloor.GetCell(3,3).Intensity == FireField.TileIgnition,
                    "Dousing stops that branch, two neighbours cannot accelerate a new tile");
                Destroy(testFloor.gameObject);
                if (arguments.Contains("--verify-fire-grid"))
                {
                    var flameView = FindAnyObjectByType<FireAirflowFlameView>();
                    var tv = story.transform.root.Find("TV");
                    bool early = arguments.Contains("--cool-tv");
                    ObjectFire screen = null;
                    yield return Walk(spawn);
                    for (int tick = 1; tick <= 2400; tick++)
                    {
                        Step();
                        if (!screen && tv.TryGetComponent(out screen))
                        {
                            Need(screen.IsBurning && screen.Kind == FireKind.Electrical && !story.Furniture.IsStudyFire(screen),
                                "Floor heat ignites a separate electrical fire on the TV");
                            screen.Receive(ElementKind.Water, 2f);
                            Need(screen.IsBurning, "Water cannot extinguish the electrical TV");
                            if (early) screen.Receive(ElementKind.CarbonDioxide, 2f);
                        }
                        if (tick % 4 != 0) continue;
                        yield return null;
                        if (tick % 120 != 0) continue;
                        Need(flameView.ActiveFlameCount == field.BurningCount,
                            $"t={tick/60} visible={flameView.ActiveFlameCount} burning={field.BurningCount} man={story.Man.position:F2}");
                        if (captureEvidence) Capture($"grid-{tick/60:D2}");
                    }
                    Need(field.BurningCount > 54 && !contact.IsDead && story.TrailIgnitions > 15,
                        "Full waves exceed the old flame pool without hitting the player outside");
                    Need(screen && story.Furniture.TvBursts == (early ? 0 : 1),
                        $"TV bursts={story.Furniture.TvBursts}, cooled early={early}, furniture lit={story.Furniture.Ignitions}");
                    if (!early) screen.Receive(ElementKind.CarbonDioxide, 3f);
                    Need(!screen.IsBurning, "CO2 puts out the TV");
                    yield break;
                }
                // The wave starts at the computer. Only full neighbours can ignite the next row.
                int[] expectedCounts = { 0, 1, 2, 4, 7, 8 };
                int wave = 0;
                for (int tick = 1; tick <= expectedCounts.Length * waveTicks; tick++)
                {
                    Step(tick <= 21 ? Vector2.down : Vector2.zero);
                    if (study.IgnitedCount != expectedCounts[wave])
                    {
                        wave++;
                        Need(wave < expectedCounts.Length && study.IgnitedCount == expectedCounts[wave] &&
                            Mathf.Abs(tick * Dt - wave * span) <= (wave + 1) * Dt,
                            $"Wave {wave}: {study.IgnitedCount} blue floor tiles after {tick * Dt:F2}s");
                    }
                    if (tick % 4 != 0) continue;
                    yield return null;
                    if (captureEvidence) Capture($"study-spread-{tick / 4:D3}");
                }
                Need(wave == expectedCounts.Length - 1 &&
                    study.Fires.All(fire => fire.IsBurning && fire.Kind == FireKind.Electrical),
                    "Electrical flames spread through intermediate points without reaching the doorway");
                Need(!story.AwaitingEntry && story.Man.position != atDesk && story.TrailIgnitions > 0 &&
                    input.transform.position.z < -6f, "Stepping back outside does not reset the fire or the trip");
                Need(study.Fires.All(f => f.transform.position.z > 3f) && story.Furniture.Ignitions > 0,
                    $"Desk fire stays away from the entrance, {story.Furniture.Ignitions}/{story.Furniture.Count} furniture pieces caught fire");
                mission.Tick(125f);
                Need(mission.Elapsed > 120f && mission.AllowsInput && mission.CanDeliver &&
                    mission.FailureCause == FirstReviewMission.Failure.None, "No timeout or delivery lock beyond 120s");
                yield return Record("study-aisle-clear");
                yield break;
            }
            if (arguments.Contains("--verify-bathroom-grace"))
            {
                for (int i = 0; i < 180; i++)
                {
                    Step();
                    if (i % 4 == 3) yield return null;
                }
                Need(OnlyComputerBurns() && story.Man.position == atDesk, "Only the PC burns before entry");
            }
            CheckGuide(RescueGuide.Target.Entrance);
            yield return EnterLivingRoom(doors["door.001"]);
            CheckGuide(RescueGuide.Target.Bathroom);
            Need(Mathf.Abs(seat.bounds.center.x - 5.62f) < .01f && Mathf.Abs(seat.bounds.center.z - 4.14f) < .01f &&
                Mathf.Abs(chair.eulerAngles.y - 56f) < .1f, "Chair rolls back to its original collision footprint");
            bool sprayThroughWall = arguments.Contains("--verify-powder-waste");
            if (sprayThroughWall || arguments.Contains("--verify-powder-first"))
            {
                yield return Walk(new Vector3(-2.84f,.1f,-3.65f));
                yield return Walk(new Vector3(-2.84f,.1f,-1.62f));
                yield return Axe(doors["door.004"]);
                yield return Walk(new Vector3(-2.84f,.1f,-.25f));
                yield return Walk(new Vector3(-5.38f,.1f,2.80f));
                yield return Walk(new Vector3(-5.40f,.1f,3.95f));
                Step(interact:true);
                Need(hose.Source && hose.Source.Element == ElementKind.DryPowder,
                    "Storage reached first without any artificial lock");
                yield return Walk(new Vector3(-5.38f,.1f,2.80f));
                yield return Walk(new Vector3(-2.84f,.1f,-.25f));
                yield return Record("rush-return");
                yield return Walk(new Vector3(-2.84f,.1f,-1.62f));
                var rushBag = hose.Source;
                if (!sprayThroughWall)
                {
                    // Stand to the side of his path. Save the short burst until he clears the divider.
                    yield return Walk(new Vector3(-3.50f,.1f,-2.04f));
                    for (int i = 0; i < 600 && !contact.IsDead &&
                        Vector3.Distance(story.Man.position, input.transform.position) > 2.3f; i++)
                    {
                        Step(aim: story.Man.position + Vector3.up);
                        if (i % 4 == 3) yield return null;
                    }
                    Need(story.CurrentStage == BookRescueSequence.Stage.WalkingToFridge && !contact.IsDead &&
                        !Physics.Linecast(input.transform.position + Vector3.up, story.Man.position + Vector3.up,
                            1 << 8, QueryTriggerInteraction.Ignore), "Intercept a moving target with clear line of sight");
                }
                int wastedTicks = Mathf.RoundToInt(((float)rushBag.Capacity/rushBag.FlowRate - 2f) / Dt);
                for (int i = 0; i < 680 && !story.BottleGiven && !contact.IsDead; i++)
                {
                    var target = sprayThroughWall && i < wastedTicks ? new Vector3(.65f,1,-1.62f) :
                        story.Man.position + Vector3.up * 1.06f;
                    Step(aim:target, pressed:i == 0, held:story.ManFire.IsBurning);
                    if (i % 4 == 3) yield return null;
                }
                Step();
                yield return Record("rush-fire");
                if (sprayThroughWall)
                {
                    Need(rushBag.RemainingAmount == 0 && story.ManFire.IsBurning && !story.BottleGiven &&
                        !contact.IsDead && story.ActionPrompt == "雕像沒粉了，暫停後重來",
                        "Spraying early into the divider wastes the finite bag and cannot unlock cola");
                    CheckGuide(RescueGuide.Target.Empty);
                    yield break;
                }
                Need(story.BottleGiven && carry.HeldSupply && !contact.IsDead,
                    $"Powder intercept succeeds but leaves {field.BurningCount} red tiles at t={mission.Elapsed:F1}");
                yield return WalkSafe(new Vector3(5.26f,.1f,-.25f), expectBlocked: true);
                Need(field.IsBurningAt(new Vector3(.45f,.1f,-3.65f)) &&
                    field.IsBurningAt(new Vector3(.45f,.1f,-.25f)), "Skipping water cuts the return route across the living room");
                for (int i = 0; i < 300; i++)
                {
                    Step();
                    if (i%4 == 3) yield return null;
                }
                yield return WalkSafe(new Vector3(5.26f,.1f,-.25f), expectBlocked: true);
                yield break;
            }
            yield return Walk(new Vector3(.45f,.1f,-3.65f));
            yield return Walk(new Vector3(.45f,.1f,.18f));
            yield return Axe(doors["door.003"]);
            CheckGuide(RescueGuide.Target.Toilet);
            yield return Walk(ToiletApproach);
            Step(interact:true);
            Need(hose.Source && hose.Source.Element == ElementKind.Water, "Front door to toilet via the south side of the sofa");
            CheckGuide(RescueGuide.Target.Kitchen);
            if (arguments.Contains("--verify-bathroom-grace"))
            {
                Need(story.Man.position.x > .45f && !contact.IsDead, "Three seconds to orient before moving still allow a bathroom run");
                yield break;
            }
            yield return Walk(new Vector3(.45f,.1f,.18f));
            for (int i=0; i<480 && story.Man.position.z > -3.2f; i++)
            {
                Step();
                if (i%4==3) yield return null;
            }
            Need(story.SofaFire.IsBurning && story.TrailIgnitions >= 4, "Burning sofa and continuous trail while crossing the lounge");
            if (!verifySofaWater) yield return VerifyResourceFocus("resource-locked", false);

            yield return SprayPath(new Vector3(.40f,.1f,-.42f),new Vector3(.26f,.1f,-2.13f),160);
            yield return Record("door-sweep");
            yield return WalkSafe(new Vector3(.45f,.1f,-.92f));
            if(!verifySofaPowder)
            {
                var sofaAim = new Vector3(1.14f,.65f,-2.03f);
                Need(story.SofaFire.IsBurning || sofaEffects.SmokePuffs > 0, $"Opening water sweep: sofa heat {story.SofaFire.Intensity:F2}, steam puffs {sofaEffects.SmokePuffs}");
                if(story.SofaFire.IsBurning)
                    yield return HitFire(story.SofaFire,sofaAim,ElementKind.Water,260,()=>!story.SofaFire.IsBurning,"water-sofa");
                Need(!story.SofaFire.IsBurning && sofaEffects.SmokePuffs>0,"Water cools ordinary sofa and makes steam");
                Need(!story.ShowElectricalWarning,"Ordinary sofa spray does not warn about electrical fires");
                if (verifySofaWater) yield break;
                // The route to the study is not reserved. Cool it before swapping the hose for the bottle.
                yield return SprayPath(new Vector3(.39f,.1f,.58f),new Vector3(.39f,.1f,.12f),88);
                yield return SprayPath(new Vector3(1.05f,.1f,-.64f),new Vector3(5.6f,.1f,-.23f),350);
                yield return WalkSafe(new Vector3(3.52f,.1f,-.62f));
                yield return SprayPath(new Vector3(4.45f,.1f,-.26f),new Vector3(5.40f,.1f,.60f),144);
                yield return WalkSafe(new Vector3(.40f,.1f,-.89f));
                yield return Record("wet-study-route");
            }
            yield return SprayPath(new Vector3(.40f,.1f,-1.77f), new Vector3(.30f,.1f,-3.85f), 206);
            for (int tick=0; tick < 200 && story.CurrentStage != BookRescueSequence.Stage.Drinking; tick++)
            {
                Step();
                if (tick%4 == 3) yield return null;
            }
            Need(story.CurrentStage==BookRescueSequence.Stage.Drinking && story.Man.position.x < -4 &&
                story.ManFire.IsBurning && !story.FridgeFire.IsBurning && !story.Soda.isActiveAndEnabled &&
                story.Soda.transform.parent==pose.BottleHand && story.ActionPrompt == null,
                $"Ordinary trail ({story.TrailIgnitions}), resident drinking by cold fridge, bottle locked");
            Need(verifySofaPowder ? story.Line?.Contains("無糖") == true :
                story.Line == null || story.Line.Contains("汽水就給妳"), "Fridge dialogue follows the drinking sequence");
            if (arguments.Contains("--verify-soda-hint"))
            {
                for (int i=0; i<600 && story.Line?.Contains("無糖")==true; i++) { Step(); if(i%4==3) yield return null; }
                Need(story.Line?.Contains("汽水就給妳")==true && story.ManFire.IsBurning && !story.BottleGiven,
                    "Soda hint appears while the man is burning and the bottle is locked");
                for(int i=0;i<100;i++) { Step(); if(i%4==3) yield return null; }
                yield return Record("soda-hint");
                yield break;
            }
            Vector3 fridgePosition = story.Man.position;
            yield return Record("02-at-fridge");
            yield return WalkSafe(new Vector3(.38f,.1f,-3.42f));
            if (arguments.Contains("--verify-blue-water"))
            {
                var tv = story.transform.root.Find("TV").GetComponent<ObjectFire>();
                Need(tv && tv.IsBurning && tv.Kind == FireKind.Electrical, "Electrical TV burning in reach");
                var before = tv.Intensity;
                yield return HitFire(tv,tv.GetComponent<Collider>().bounds.center,ElementKind.Water,60);
                Need(story.ShowElectricalWarning && tv.Intensity >= before, "Water warns without cooling electrical fire");
                yield return Record("blue-water");
                for (int i=0; i<190; i++) { Step(); if (i%4==3) yield return null; }
                Need(!story.ShowElectricalWarning, "Electrical warning clears after spraying stops");
                yield break;
            }
            yield return SprayPath(new Vector3(-.44f,.1f,-3.42f), new Vector3(-3.18f,.1f,-3.42f), 260);
            yield return Record("water-path-to-storage");
            yield return WalkSafe(new Vector3(-2.78f,.1f,-3.42f));
            yield return SprayPath(new Vector3(-2.84f,.1f,-2.93f), new Vector3(-2.84f,.1f,-1.58f), 152);
            yield return WalkSafe(new Vector3(-2.84f,.1f,-1.96f));
            yield return Axe(doors["door.004"]);
            yield return SprayPath(new Vector3(-2.94f,.1f,-1.75f), new Vector3(-2.91f,.1f,-.14f), 132);
            if (verifyOilWater)
            {
                Need(story.Line == null && story.ManFire.WaterApplied == 0 && Mathf.Approximately(story.ManFire.Intensity, 3f),
                    "Spraying the floor does not trigger the water joke");
                var chest = story.Man.position + Vector3.up * 1.06f;
                yield return HitFire(story.ManFire, chest, ElementKind.Water, 112);
                Need(story.Line?.Contains("越燒越旺") == true && story.MessageAge > 1.46f &&
                    story.ManFire.WaterApplied > 0 && Mathf.Approximately(story.ManFire.Intensity,4.2f),
                    $"One uninterrupted water reply, oil 3 -> {story.ManFire.Intensity:F2}, reply age {story.MessageAge:F2}");
                for (int i = 0; i < 370; i++) { Step(); if (i%4 == 3) yield return null; }
                Need(story.MessageAge > 8 && story.Line?.Contains("越燒越旺") == true, "Water reply remains readable after eight seconds");
                for (int i = 0; i < 105; i++) { Step(); if (i%4 == 3) yield return null; }
                Need(story.Line == null, "Water reply clears after releasing");
                yield return HitFire(story.ManFire, chest, ElementKind.Water, 45);
                Need(story.Line?.Contains("還噴呀") == true && Mathf.Approximately(story.ManFire.Intensity,4.2f),
                    "Second spray gets a different reply and stays at the oil cap");
            }
            Step(interact: true);
            yield return WalkSafe(new Vector3(-2.84f,.1f,-.25f));
            yield return Walk(new Vector3(-5.38f,.1f,2.80f));
            yield return Walk(new Vector3(-5.40f,.1f,3.95f));
            yield return FinishReel();
            CheckGuide(RescueGuide.Target.Powder);
            Step(interact: true);
            Need(hose.Source && hose.Source.Element == ElementKind.DryPowder, "Water clears the original path to the storage baking soda");
            CheckGuide(RescueGuide.Target.Resident);

            yield return Walk(new Vector3(-5.38f,.1f,2.80f));
            yield return Walk(new Vector3(-2.84f,.1f,-.25f));
            yield return WalkSafe(new Vector3(-2.84f,.1f,-1.55f));
            if (verifySofaPowder)
            {
                yield return WalkSafe(new Vector3(-2.83f,.1f,-3.42f));
                yield return WalkSafe(new Vector3(-1.40f,.1f,-3.42f));
                Need(Mathf.Approximately(story.SofaFire.Intensity, story.SofaFire.InitialIntensity),
                    "The sofa is at full intensity before the powder-only test");
                var farArm = new Vector3(sofa.max.x - .20f, sofa.center.y + .16f, sofa.center.z);
                yield return Record("sofa-before-powder");
                yield return HitFire(story.SofaFire, farArm, ElementKind.DryPowder, 360,
                    () => !story.SofaFire.IsBurning, "powder-sofa", captureHud: !verifySofaPowder);
                Need(!story.SofaFire.IsBurning && hose.Source && hose.Source.RemainingAmount > 0d,
                    "A sustained click on the far sofa arm puts out the full-strength sofa with powder and supply to spare");
                yield return Record("sofa-powder-out");
                yield break;
            }
            Vector3 manAim = story.Man.position + Vector3.up * 1.06f;
            var bag = hose.Source;
            Need(!story.FridgeFire.IsBurning && story.Man.position == fridgePosition && story.ManFire.IsBurning,
                "Resident stays at fridge while the player fetches powder");
            yield return HitFire(story.ManFire, manAim, ElementKind.DryPowder, 530, () => !story.ManFire.IsBurning,"powder-man");
            Need(!story.ManFire.IsBurning && bag.RemainingAmount >= bag.FlowRate * (verifyOilWater ? 1f : 2.5f) &&
                bag.Capacity == 32 && !bag.CanRefill && bag.DrawnAmount > 0,
                $"Powder rescue used {bag.DrawnAmount:F2} of {bag.Capacity:F2}, {bag.RemainingAmount:F2} left");
            Need(story.BottleGiven && carry.HeldSupply == story.Soda && !hose.IsConnected &&
                !hose.Physical.HasDeployedMaterial && story.Soda.DrawnAmount==0 && story.Line.Contains("白頭偕老"),
                "Powder releases the hose and hands over a full bottle without spraying it");
            CheckGuide(RescueGuide.Target.Study);
            Step(aim:manAim, held:true,axePressed:true,axeHeld:true);
            Need(tools.SelectedTool == FirefighterTools.Tool.None && !spray.IsSpraying && !hose.CanConnect(story.Soda) &&
                !carry.NearbyItem, "No axe, hose or carry switch from the held bottle, no inherited trigger");
            mission.IsPaused=true;
            Need(!input.TryDropHeld(), "Pause blocks Q");
            Step(aim:manAim, interact:true,pressed:true,held:true);
            Need(!spray.IsSpraying && carry.HeldSupply==story.Soda,"Pause locks drop and spray");
            mission.IsPaused=false;
            yield return Record("05-handoff");
            for (int i = 0; i < 540 && story.MessageAge < 8.5f && story.Line?.Contains("白頭偕老") == true; i++)
            { Step(); if (i%4 == 3) yield return null; }
            Need(story.MessageAge >= 8.5f && story.Line?.Contains("白頭偕老") == true, "Powder reply is still visible after 8.5 seconds");
            for(int i=0;i<110;i++) { Step(); if(i%4==3) yield return null; }
            Need(story.Line?.Contains("等一下求婚要用")==true && story.Man.position==fridgePosition,"Pull-tab proposal follows the powder joke");
            if (verifyGasFlowView) yield return Record("gas-flow-before");
            yield return SprayPath(new Vector3(-1,.1f,-2),new Vector3(-1,.1f,-3),verifyGasFlowView ? 126 : 36,captureLabel:"gas-flow-sweep");
            Need(story.Soda.DrawnAmount>0 && !spray.IsSpraying && gasView.VisibleLines==0,"Real gas leaves bottle and clears on release");
            if (verifyGasFlowView)
            {
                yield return Record("gas-flow-clear");
                yield break;
            }
            yield return WalkSafe(new Vector3(-2.82f,.1f,-3.42f));
            yield return WalkSafe(new Vector3(.38f,.1f,-3.42f));
            yield return WalkSafe(new Vector3(.45f,.1f,-.25f));
            yield return Walk(ToiletApproach);
            var toilet = supplies.First(s => s.Element == ElementKind.Water);
            Need(!input.NearbySource && !hose.TryConnect(toilet) && carry.HeldSupply == story.Soda,
                "Holding cola blocks the toilet even within connection range");
            yield return Walk(new Vector3(.45f,.1f,-.25f));
            yield return WalkSafe(new Vector3(5.26f,.1f,-.25f));
            yield return Walk(new Vector3(5.26f,.1f,.18f));
            double remaining=story.Soda.RemainingAmount;
            Step(aim:doors["door.002"].BlockingCollider.bounds.center,interact:true,pressed:true,held:true);
            Need(carry.HeldSupply == story.Soda && input.TryDropHeld(), "E without a pickup keeps cola, Q drops it");
            Need(!carry.IsCarrying && !hose.IsConnected && !spray.IsSpraying && !hose.TryConnect(story.Soda),
                "Q drops the bottle at the closed door without connecting or spending gas");
            yield return Record("06-dropped");
            yield return Axe(doors["door.002"]);
            CheckGuide(story.Book.IsSafeToTake ? RescueGuide.Target.Book : RescueGuide.Target.Soda);
            Step(interact:true);
            Need(carry.HeldSupply==story.Soda && remaining==story.Soda.RemainingAmount && !hose.IsConnected,
                "E retrieves the same reserve");
            CheckGuide(story.Book.IsSafeToTake ? RescueGuide.Target.Book : RescueGuide.Target.Shelf);
            yield return Walk(new Vector3(5.24f,.1f,1.62f),captureLabel:verifyStudyDoor?"study-case-entry":null);
            Need(study.IsBurning && study.Fires.All(f=>f.transform.position.z>3f) && !contact.IsDead,"Blue fire stays off doorway");
            var book = FindObjectsByType<CarryItem>().Single(item => item.ItemId == "book");
            bool livePC = arguments.Contains("--verify-book-live-pc");
            Need(story.ComputerFire.IsBurning && story.CanTakeBook==!story.Furniture.BookcaseBurning,
                "Shelf safety is independent of the computer");
            int gasHits=0,lines=0;
            float air=0;
            spray.ParticleImpacted+=GasContact;
            for (int index=study.Fires.Count-1;index>=0;index--)
            {
                var patch=study.Fires[index];
                if (!patch.IsBurning) continue;
                yield return HitFire(patch,patch.GetComponent<BoxCollider>().bounds.center,ElementKind.CarbonDioxide,
                    225,()=>!patch.IsBurning,(verifyStudyDoor ? "study-case-patch-" : "study-co2-")+index);
                Need(!patch.IsBurning,"Gas puts out electrical patch "+index);
            }
            var cpuAim = story.ComputerFire.transform.position + Vector3.back*.26f + Vector3.up*.18f;
            for(int tick=0;!livePC && tick<355 && story.ComputerFire.IsBurning;tick++)
            {
                Step(aim:cpuAim,pressed:tick==0,held:true);
                air=Mathf.Max(air,story.ComputerFire.Airflow.magnitude);
                lines=Mathf.Max(lines,gasView.VisibleLines);
                if(tick%4==3)
                {
                    yield return null;
                    if (captureEvidence) Capture(verifyStudyDoor ? $"study-case-computer-{tick / 4:D3}" : $"07-gas-{tick / 4:D3}");
                }
            }
            spray.ParticleImpacted-=GasContact;
            Step();
            if (!livePC) Need(gasHits>0 && lines>0 && air>.02f && !study.IsBurning,
                $"Bottle contacts computer ({gasHits}), wind lines {lines}, flame response {air}, gas left {story.Soda.RemainingAmount:F1}");
            yield return Record(livePC ? "08-computer-burning" : "08-computer-out");
            yield return null;
            Need(Mathf.Approximately(story.Soda.GetComponent<SupplyContents>().DisplayedFraction,story.Soda.RemainingFraction),
                "Bottle fill tracks remaining gas after extinguishing the PC");
            var furniture = FindObjectsByType<ObjectFire>().Where(f => f.IsBurning && story.Furniture.IsStudyFire(f)).ToArray();
            bool shelfOnly = arguments.Contains("--verify-book-shelf");
            if (shelfOnly)
                Need(furniture.Any(f => f.name == "Bedroom bookcase") && furniture.Any(f => f.name != "Bedroom bookcase")
                    && !book.IsSafeToTake && story.ShelfHint == null, "Burning shelf stays unsafe without a label after PC shutdown");
            foreach (var fire in furniture)
            {
                if ((shelfOnly || livePC) && fire.name != "Bedroom bookcase") continue;
                if (!fire.IsBurning) continue;
                Need(mission.AllowsInput && story.StudyFireActive,"No early win while furniture still has blue flames");
                Bounds bounds = fire.GetComponent<Collider>().bounds;
                var aim = fire.transform.parent.name == "ComputerDesk 1208"
                    ? new Vector3(bounds.min.x + .21f,bounds.max.y - .05f,bounds.min.z + .11f) : bounds.center;
                yield return HitFire(fire,aim,ElementKind.CarbonDioxide,180,()=>!fire.IsBurning,"study-prop-"+fire.name);
                Need(!fire.IsBurning,"Cola clears electrical furniture: "+fire.name);
            }
            Step();
            if (livePC) Need(story.ComputerFire.IsBurning && book.IsSafeToTake,"Book available with PC burning");
            else if (shelfOnly)
                Need(furniture.Any(f => f.isActiveAndEnabled && f.IsBurning) && book.IsSafeToTake,
                    "Safe book unlocks with unrelated study furniture still burning");
            else Need(!story.StudyFireActive && story.Soda.RemainingAmount>0,
                $"All study flames out with {story.Soda.RemainingAmount:F1} cola remaining");
            Need(mission.AllowsInput && mission.CompletionCount==0 && book.IsSafeToTake && carry.HeldSupply &&
                story.Soda.RefilledAmount==0 && !hose.IsConnected && !spray.IsSpraying,
                "Clearing blue flames unlocks the book without completing the level");
            Need(Math.Abs(water.BalanceError)<.002d,"Water ledger conserved");
            if (verifyStudyDoor)
            {
                Need(!story.StudyClosed && !story.StudyFireActive && !contact.IsDead,
                    "Entered study with the bottle and cleared all blue flames");
                yield return Record("study-case-entered");
                yield break;
            }
            yield return WalkSafe(new Vector3(3.90f,.1f,3.35f));
            if (arguments.Contains("--verify-book-approach"))
            {
                foreach (var pos in new[] {new Vector3(3.55f,.1f,2.83f),new Vector3(3.05f,.1f,3.25f),
                    new Vector3(3.25f,.1f,4.51f),new Vector3(3.55f,.1f,4.76f),new Vector3(4.12f,.1f,4.43f)})
                {
                    yield return Walk(pos);
                    Step(aim:book.transform.position);
                    Need(carry.NearbyItem == book && story.ShelfHint == "E　拿書", $"Book in reach at {input.transform.position}");
                }
                yield return Walk(new Vector3(3.55f,.1f,2.83f));
            }
            Step();
            Need(story.ActionPrompt == "E　拿書" && carry.HeldSupply, "Book swap prompt at the shelf");
            CheckGuide(RescueGuide.Target.Book);
            Step(aim:book.transform.position,interact:true);
            if (livePC) Need(story.ComputerFire.IsBurning && story.HoldingBook,"E picks up book with PC burning");
            Need(carry.HeldItem == book && story.HoldingBook && story.ShelfHint == null &&
                Vector3.Distance(story.Soda.transform.position,input.transform.position) < .8f,
                "One E swaps cola for book and leaves the bottle nearby");
            Step();
            if (shelfOnly)
            {
                Step(interact:true);
                Need(carry.HeldSupply == story.Soda, "E swaps the book back for cola");
                Need(input.TryDropHeld() && carry.NearbyItem == book, "Q drops cola, book has priority");
                Step(interact:true);
                Need(carry.HeldItem == book && input.TryDropHeld(), "Q can drop a book");
                CheckGuide(RescueGuide.Target.Book);
                Step(interact:true);
            }
            Need(carry.HeldItem == book && !carry.CanDeliver && !mission.Request.IsFulfilled,
                "E takes the book, delivery unavailable from the study");
            CheckGuide(RescueGuide.Target.Delivery);
            yield return Record("09-book");
            if (arguments.Contains("--verify-book-approach"))
            {
                yield return null;
                Capture("book-in-hand");
                yield return Walk(new Vector3(3.90f,.1f,3.35f));
            }
            yield return WalkSafe(new Vector3(5.24f,.1f,1.62f));
            yield return Walk(new Vector3(5.26f,.1f,.18f));
            yield return WalkSafe(new Vector3(.40f,.1f,-.25f));
            yield return WalkSafe(new Vector3(.38f,.1f,-3.42f));
            yield return WalkSafe(new Vector3(-2.82f,.1f,-3.42f));
            yield return WalkSafe(new Vector3(-2.84f,.1f,-1.55f));
            yield return Walk(new Vector3(-3.48f,.1f,-1.55f));
            Need(carry.CanDeliver && mission.CompletionCount == 0 && story.ActionPrompt == "E　交書",
                "Bring book to the man by the fridge");
            Step(aim:story.Man.position,interact:true);
            Step(interact:true);
            Need(mission.CurrentStatus==FirstReviewMission.Status.Won && mission.CompletionCount==1 &&
                mission.Request.IsFulfilled && book.IsDelivered && book.transform.parent == mission.Request.ReceivingHand &&
                !carry.HeldItem, "Giving the book to the man completes the level exactly once");
            yield return Record("10-finished");
            if (arguments.Contains("--record-grid"))
            {
                for (int i = 0; i < 105; i++) yield return null;
                var ending=FindAnyObjectByType<RoseFinale>();
                Need(ending && ending.Finished && !story.Man.gameObject.activeSelf &&
                    mission.CompletionCount == 1 && ending.Landed>0, "Rose petals settle after a single delivery");
            }

            IEnumerator RecordGrid()
            {
                int frame = 0;
                var end = new WaitForEndOfFrame();
                while (!failed)
                {
                    yield return end;
                    Capture($"grid-frame-{frame++:D4}", jpeg:true);
                }
            }

            IEnumerator VerifyResourceFocus(string label, bool captureTransition)
            {
                if (captureEvidence) Capture(label + "-off");
                for (int tick = 0; tick < 25; tick++)
                {
                    art.AdvanceResourceFocus(true, Dt);
                    if (tick == 5)
                        Need(outlines.ResourceFocusAmount > .10f && outlines.ResourceFocusAmount < .30f,
                            "Holding focus eases gradually into the scene");
                    if (captureTransition && captureEvidence && tick % 2 == 1)
                    { yield return null; Capture($"{label}-in-{tick / 2:D3}"); }
                }
                Need(outlines.ResourceFocusAmount > .999f, "Holding focus reaches the full highlight");
                if (captureEvidence) Capture(label + "-held");

                for (int tick = 0; tick < 31; tick++)
                {
                    art.AdvanceResourceFocus(false, Dt);
                    if (tick == 8)
                        Need(outlines.ResourceFocusAmount > .65f && outlines.ResourceFocusAmount < .88f,
                            "Releasing focus fades the highlight out gradually");
                    if (captureTransition && captureEvidence && tick % 2 == 1)
                    { yield return null; Capture($"{label}-out-{tick / 2:D3}"); }
                }
                Need(outlines.ResourceFocusAmount == 0f, "Releasing focus restores the scene");
                if (captureEvidence) Capture(label + "-released");
            }

            void GasContact(SprayEmitter.ParticleImpact contact)
            {
                if (IsHit(contact, story.ComputerFire, ElementKind.CarbonDioxide)) gasHits++;
            }

            IEnumerator HitFire(ObjectFire target, Vector3 aim, ElementKind element, int ticks, Func<bool> until = null,
                string label = null, bool captureHud = false)
            {
                int hits = 0;
                spray.ParticleImpacted += Count;
                yield return SprayPath(aim, aim, ticks, until: until, captureLabel: label, captureHud: captureHud);
                spray.ParticleImpacted -= Count;
                Need(hits > 0, $"{element} has measured contacts on {target.name} at {aim} ({hits})");
                void Count(SprayEmitter.ParticleImpact contact)
                {
                    if (IsHit(contact, target, element)) hits++;
                }
            }

            static bool IsHit(SprayEmitter.ParticleImpact impact, ObjectFire target, ElementKind element) =>
                impact.Element == element && impact.Collider && impact.Collider.GetComponentInParent<ObjectFire>() == target;

            IEnumerator FinishReel()
            {
                for (int i = 0; hose.IsReeling && i < 600; i++) { Step(); if (i % 6 == 5) yield return null; }
                Need(!hose.IsReeling, "The native hose is fully reeled before the next supply");
            }

            IEnumerator Record(string label)
            {
                if (!captureEvidence) yield break;
                water.RefreshView();
                yield return null;
                Capture(label);
                var man = story.Man;
                File.AppendAllText(Path.Combine(output, "man-pose.txt"), label + " " + string.Join(" | ",
                    man.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Hips" || t.name == "Head" ||
                        t.name.EndsWith("Arm", StringComparison.Ordinal) || t.name.EndsWith("arm", StringComparison.Ordinal) ||
                        t.name.EndsWith("Hand", StringComparison.Ordinal)).Select(t => $"{t.name}={man.InverseTransformPoint(t.position):F3}")) + "\n");
                if (!Application.isEditor && !Application.isBatchMode)
                {
                    ScreenCapture.CaptureScreenshot(Path.Combine(output,label + "-hud.png"));
                    yield return null;
                    yield return null;
                }
            }
        }

    }
}

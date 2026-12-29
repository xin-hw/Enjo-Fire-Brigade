using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FireRescue
{
    public sealed partial class ReviewWaterSmoke
    {
        IEnumerator VerifySupply(BreakableDoor bathroom)
        {
            simulateFire = false;
            var toilet = supplies.Single(source => source.Element == ElementKind.Water);
            var powder = supplies.Single(source => source.Element == ElementKind.DryPowder);
            var tank = toilet.GetComponent<SupplyContents>();
            var bag = powder.GetComponent<SupplyContents>();
            var hud = FindAnyObjectByType<ReviewMissionHud>();
            var rose = bookRescue.transform.root.Cast<Transform>().Single(t=>t.name=="Rose");
            var pot = rose.GetComponent<Renderer>().bounds;
            Need(pot.min.x>1 && pot.max.x<2.3f && pot.min.z>2 && pot.max.z<3.3f && pot.size.y>1.7f,
                "One enlarged decorative rose stands in the bedroom");
            Need(toilet.HasCapacity && toilet.CanRefill && toilet.RemainingAmount == toilet.Capacity &&
                powder.HasCapacity && !powder.CanRefill && powder.RemainingAmount == powder.Capacity,
                "The toilet and powder start full with distinct refill rules");
            Need(toilet.Capacity == 120 && Mathf.Approximately(toilet.FlowRate,3f) &&
                powder.Capacity == 32 && Mathf.Approximately(powder.FlowRate,3.2f),
                "Forty seconds of water and ten seconds of powder at the original flow rates");
            Need(tank && bag && bookRescue.Soda.GetComponent<SupplyContents>() && !bookRescue.Soda.gameObject.activeSelf,
                "Each physical source owns a fill model and cola stays hidden until retrieved");
            yield return SaveScreen("reserve-at-spawn");

            yield return WalkFromSpawnToBathroom();
            yield return Axe(bathroom);
            yield return Walk(ToiletApproach);
            Need(input.NearbySource == toilet, "Toilet is reachable before connecting");
            hud.AdvanceHints(1,true,true,true,true,true,true);
            Step(interact: true);
            Need(hose.Source == toilet, "The reserve probe connects the real toilet");
            yield return Walk(new Vector3(.45f,.1f,.18f));
            yield return Walk(new Vector3(.6f,.1f,-1.34f));
            Need(!input.NearbySource && hud.PromptText(bookRescue)=="E　拔管",
                "Disconnect prompt remains in the living room away from the source");
            var ground = new Vector3(1.65f,.1f,-1.45f);
            int halfTank = Mathf.CeilToInt((float)toilet.Capacity / (2f * toilet.FlowRate * Dt));
            yield return Hold(halfTank, ground, true);
            Need(hose.Source == toilet && toilet.RemainingFraction > .48f && toilet.RemainingFraction < .52f,
                "The connected tank is half full");
            yield return SaveScreen("water-held");
            yield return Hold(halfTank + 120, ground, false);
            Need(toilet.RemainingAmount == 0d && Math.Abs(toilet.DrawnAmount - toilet.Capacity) < .001d &&
                toilet.RefilledAmount == 0d && !spray.IsSpraying && water.Airborne < .00001d,
                "Holding spray at empty stops new water and lets existing water settle");
            yield return SaveScreen("water-empty");

            for (int i = 0; i < 180; i++) { Step(aim: ground); if (i % 12 == 11) yield return null; }
            Need(toilet.IsRefilling && Math.Abs(toilet.RemainingAmount - (3 - .45) * 2.4) < .05 &&
                Math.Abs(water.BalanceError) < .002d,
                $"Toilet refill speed: {toilet.RemainingAmount:F2} restored after three seconds without adding water to the field");
            yield return SaveScreen("water-refilling");
            yield return Hold(24, ground, true);
            Need(spray.IsSpraying && toilet.DrawnAmount > toilet.Capacity, "A new press can spray the refilled water");
            Step(interact: true);
            double afterDetach = toilet.RemainingAmount;
            Need(hud.PromptText(bookRescue)!="E　拔管","Detaching clears the disconnect prompt");
            for (int i = 0; i < 300; i++) { Step(); if (i % 12 == 11) yield return null; }
            Need(!hose.IsConnected && !hose.IsReeling &&
                toilet.RemainingAmount > afterDetach &&
                Math.Abs(water.BalanceError) < .002d, "The toilet keeps refilling after the hose detaches");
            yield return SaveScreen("water-refilling-detached");

            // Start the independent powder probe at the same approach as the rescue walkthrough.
            var body = input.GetComponent<CharacterController>();
            body.enabled = false;
            body.transform.position = new Vector3(-5.4f,.125f,3.95f);
            body.enabled = true;
            Physics.SyncTransforms();
            Step();
            Need(input.NearbySource == powder, "Powder is reachable before connecting");
            Step(interact: true);
            Need(hose.Source == powder, "The reserve probe connects the real powder supply");
            Need(hud.PromptText(bookRescue)=="E　拔管","Powder also shows disconnect");
            var storeExit = new Vector3(-5.37f,.12f,2.9f);
            int halfBag = Mathf.CeilToInt((float)powder.Capacity / (2f * powder.FlowRate * Dt));
            yield return Hold(halfBag, storeExit, true);
            yield return SaveScreen("powder-held");
            yield return Hold(halfBag + 120, storeExit, false);
            Need(powder.RemainingAmount == 0d && Math.Abs(powder.DrawnAmount - powder.Capacity) < .001d &&
                !spray.IsSpraying && spray.ActiveParticleCount == 0, "Powder stops at empty after a finite number of packets");
            yield return SaveScreen("powder-empty");
            Step(interact: true);
            for (int i = 0; i < 300; i++) { Step(); if (i % 12 == 11) yield return null; }
            Step(interact: true);
            Need(hose.Source == powder, "The empty powder source can still be reconnected");
            float emitted = spray.TotalEmittedAmount;
            yield return Hold(60, storeExit, true);
            Need(powder.RemainingAmount == 0d && powder.RefilledAmount == 0d && spray.TotalEmittedAmount == emitted,
                "Waiting, reconnecting, and pressing again do not restore powder");

            IEnumerator Hold(int ticks, Vector3 aim, bool press)
            {
                for (int i = 0; i < ticks; i++)
                {
                    Step(aim: aim, pressed: press && i == 0, held: true);
                    if (i % 12 == 11) { water.RefreshView(); yield return null; }
                }
            }

            IEnumerator SaveScreen(string name)
            {
                yield return null;
                Need(Mathf.Approximately(tank.DisplayedFraction,toilet.RemainingFraction) &&
                    Mathf.Approximately(bag.DisplayedFraction,powder.RemainingFraction),
                    $"Model fill {name}: tank={tank.DisplayedFraction:F2}, bag={bag.DisplayedFraction:F2}");
                if (!captureEvidence) yield break;
                water.RefreshView();
                yield return null;
                Capture(name + "-world");
                if (!Application.isEditor && !Application.isBatchMode)
                {
                    ScreenCapture.CaptureScreenshot(Path.Combine(output, name + ".png"));
                    yield return null;
                    yield return null;
                }
            }
        }
    }
}

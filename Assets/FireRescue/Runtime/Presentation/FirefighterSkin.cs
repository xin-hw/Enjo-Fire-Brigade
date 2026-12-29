using System;
using UnityEngine;

namespace FireRescue
{
    [DefaultExecutionOrder(250)]
    public sealed class FirefighterSkin : MonoBehaviour
    {
        const string Preference = "FireRescue.FirefighterSkin";
        internal static readonly string[] Names = { "消防員", "消防貓女", "機器人", "凸鼻子" };

        static readonly (string source, string target)[] BodyJoints =
        {
            ("Hips", "PelvisPivot"), ("Chest", "Spine"), ("Head", "FacePivot")
        };

        [SerializeField] GameObject[] models;
        Transform actor;
        FirefighterCartoonMotion motion;
        Joint[] joints;
        Limb leftArm, rightArm, leftLeg, rightLeg;

        struct Joint
        {
            internal Transform Source;
            internal Transform Target;
            internal Quaternion RotationOffset;
            internal Vector3 SourceRest;
            internal Vector3 TargetRest;
            internal Vector3 TargetLocalRest;
        }

        struct Limb
        {
            internal Transform Upper, Lower, Foot;
            internal Transform SourceEnd;
            internal Vector3 EndOffset, SourceRest, EndRest, RestPole;
            internal Quaternion UpperRest, LowerRest, FootRotationOffset;
        }

        internal static int SavedIndex => Mathf.Clamp(PlayerPrefs.GetInt(Preference), 0, Names.Length - 1);

        internal static void Save(int index)
        {
            PlayerPrefs.SetInt(Preference, Mathf.Clamp(index, 0, Names.Length - 1));
            PlayerPrefs.Save();
        }

        void Awake()
        {
            var owner = GetComponentInParent<LocalPlayerInput>();
            int index = owner && owner.Slot >= 0 ? FireRescueMainMenu.SkinOrder[LocalPads.Card(owner.Slot)] : SavedIndex;
            if (models == null || index >= models.Length || !models[index])
                return;
            var input = GetComponentInParent<LocalPlayerInput>();
            if (!input)
                return;
            actor = input.transform;
            var driver = actor.Find("Visual/Swap Player Role2");
            if (!driver)
                return;
            motion = actor.GetComponent<FirefighterCartoonMotion>();
            var sourceBones = driver.GetComponentsInChildren<Transform>(true);
            var model = Instantiate(models[index], actor, false);
            var targetBones = model.GetComponentsInChildren<Transform>(true);
            Transform Source(string name) => Array.Find(sourceBones, bone => bone.name == name);
            Transform Target(string name) => Array.Find(targetBones, bone => bone.name == name);
            joints = new Joint[BodyJoints.Length];
            for (int i = 0; i < joints.Length; i++)
            {
                var (sourceName, targetName) = BodyJoints[i];
                var source = Source(sourceName);
                var target = Target(targetName);
                if (!source || !target)
                {
                    RejectModel();
                    return;
                }
                joints[i] = new Joint
                {
                    Source = source,
                    Target = target,
                    RotationOffset = Quaternion.Inverse(source.rotation) * target.rotation,
                    SourceRest = actor.InverseTransformPoint(source.position),
                    TargetRest = actor.InverseTransformPoint(target.position),
                    TargetLocalRest = target.localPosition
                };
            }

            // The imported driver uses opposite L/R labels after its playable-facing correction.
            // Compare actual actor space rather than assuming convention across differently authored rigs.
            var sourceLeftHand = Source("L_Hand");
            var sourceRightHand = Source("R_Hand");
            var sourceLeftFoot = Source("L_Foot");
            var sourceRightFoot = Source("R_Foot");
            var modelLeftForearm = Target("Forearm.L");
            var modelRightForearm = Target("Forearm.R");
            var modelLeftFoot = Target("Foot.L");
            var modelRightFoot = Target("Foot.R");
            if (!sourceLeftHand || !sourceRightHand || !sourceLeftFoot || !sourceRightFoot ||
                !modelLeftForearm || !modelRightForearm || !modelLeftFoot || !modelRightFoot)
            {
                RejectModel();
                return;
            }
            OrderSides(ref sourceLeftHand, ref sourceRightHand);
            OrderSides(ref sourceLeftFoot, ref sourceRightFoot);
            OrderSides(ref modelLeftForearm, ref modelRightForearm);
            OrderSides(ref modelLeftFoot, ref modelRightFoot);
            leftArm = BindArm(modelLeftForearm, sourceLeftHand, -1);
            rightArm = BindArm(modelRightForearm, sourceRightHand, 1);
            leftLeg = BindLimb(modelLeftFoot.parent.parent, modelLeftFoot.parent, modelLeftFoot, sourceLeftFoot, modelLeftFoot.localPosition);
            rightLeg = BindLimb(modelRightFoot.parent.parent, modelRightFoot.parent, modelRightFoot, sourceRightFoot, modelRightFoot.localPosition);

            foreach (var renderer in transform.parent.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = false;

            void RejectModel()
            {
                Debug.LogError($"Incomplete pose rig for {model.name}", this);
                joints = null;
                model.SetActive(false);
                Destroy(model);
            }
        }

        void OrderSides(ref Transform left, ref Transform right)
        {
            if (actor.InverseTransformPoint(left.position).x > actor.InverseTransformPoint(right.position).x)
                (left, right) = (right, left);
        }

        Limb BindArm(Transform forearm, Transform hand, float side)
        {
            // The authored forearm ends at the mitten. Its last segment is about 87% of the upper arm.
            float length = Vector3.Distance(forearm.parent.position, forearm.position) * .87f;
            Vector3 wrist = actor.TransformDirection(new Vector3(side, -.40f, 0).normalized) * length;
            return BindLimb(forearm.parent, forearm, null, hand, forearm.InverseTransformVector(wrist));
        }

        Limb BindLimb(Transform upper, Transform lower, Transform foot, Transform source, Vector3 endOffset)
        {
            Vector3 tip = lower.TransformPoint(endOffset);
            return new Limb
            {
                Upper = upper, Lower = lower, Foot = foot, SourceEnd = source, EndOffset = endOffset,
                SourceRest = actor.InverseTransformPoint(source.position),
                EndRest = actor.InverseTransformPoint(tip),
                UpperRest = upper.localRotation, LowerRest = lower.localRotation,
                RestPole = actor.InverseTransformDirection(lower.position - upper.position).normalized,
                FootRotationOffset = foot ? Quaternion.Inverse(source.rotation) * foot.rotation : Quaternion.identity
            };
        }

        void LateUpdate() => ApplyPose();

        internal void ApplyPose()
        {
            if (joints == null)
                return;

            float hose = motion ? motion.HosePoseBlend : 0f;
            float brace = motion ? motion.SprayBraceBlend : 0f;
            for (int i = 0; i < joints.Length; i++)
            {
                var joint = joints[i];
                if (i < 2)
                {
                    Vector3 offset = actor.InverseTransformPoint(joint.Source.position) - joint.SourceRest;
                    joint.Target.position = actor.TransformPoint(joint.TargetRest + offset);
                }
                joint.Target.rotation = joint.Source.rotation * joint.RotationOffset;
                if (i == 2)
                {
                    // Clear the oversized helmet from the barrel while facing along the stream.
                    joint.Target.localPosition = joint.TargetLocalRest;
                    joint.Target.position += actor.TransformDirection(new Vector3(-.025f, .025f, -.095f)) * hose;
                    joint.Target.rotation = Quaternion.AngleAxis(-5f * hose + 2f * brace, actor.right) * joint.Target.rotation;
                }
            }
            PoseArm(leftArm, -1, hose);
            PoseArm(rightArm, 1, hose);
            float stance = brace * (1 - (motion ? motion.MovementBlend : 0f));
            PoseFoot(leftLeg, stance * .055f);
            PoseFoot(rightLeg, -stance * .06f);
        }

        void PoseArm(Limb limb, float side, float hose)
        {
            Vector3 wrist = limb.SourceEnd.position;
            Vector3 pole = actor.TransformDirection(new Vector3(side * (1 - .30f * hose), -.36f - .67f * hose, -.30f));
            Solve(limb, wrist, pole);
        }

        void PoseFoot(Limb limb, float stance)
        {
            Vector3 stride = actor.InverseTransformPoint(limb.SourceEnd.position) - limb.SourceRest;
            Vector3 goal = limb.EndRest + new Vector3(stride.x * .8f, Mathf.Max(0, stride.y), stride.z * .8f + stance);
            Vector3 pole = Vector3.Lerp(limb.RestPole, Vector3.forward, motion ? motion.MovementBlend * .5f : 0f);
            Solve(limb, actor.TransformPoint(goal), actor.TransformDirection(pole));
            limb.Foot.rotation = limb.SourceEnd.rotation * limb.FootRotationOffset;
        }

        static void Solve(Limb limb, Vector3 target, Vector3 pole)
        {
            limb.Upper.localRotation = limb.UpperRest;
            limb.Lower.localRotation = limb.LowerRest;
            Vector3 upper = limb.Upper.position;
            Vector3 lower = limb.Lower.position;
            float first = Vector3.Distance(upper, lower);
            float second = Vector3.Distance(lower, limb.Lower.TransformPoint(limb.EndOffset));
            Vector3 delta = target - upper;
            if (delta.sqrMagnitude < 1e-6f || first < .001f || second < .001f)
                return;
            Vector3 axis = delta.normalized;
            Vector3 bend = Vector3.ProjectOnPlane(pole, axis).normalized;
            if (bend.sqrMagnitude < .01f)
                bend = Vector3.ProjectOnPlane(limb.Upper.up, axis).normalized;
            float distance = Mathf.Clamp(delta.magnitude, Mathf.Abs(first - second) + .001f, first + second - .001f);
            float along = (first * first - second * second + distance * distance) / (2 * distance);
            Vector3 joint = axis * along + bend * Mathf.Sqrt(Mathf.Max(0, first * first - along * along));
            limb.Upper.rotation = Quaternion.FromToRotation(lower - upper, joint) * limb.Upper.rotation;
            limb.Lower.rotation = Quaternion.FromToRotation(limb.Lower.TransformVector(limb.EndOffset),
                upper + axis * distance - limb.Lower.position) * limb.Lower.rotation;
        }
    }
}

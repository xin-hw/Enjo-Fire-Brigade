using System;
using System.Linq;
using UnityEngine;

namespace FireRescue
{
    // Procedural poses for the artist's low-poly mesh and the derived generic skeleton.
    public sealed class BookRescueManPose : MonoBehaviour
    {
        [Serializable]
        struct Limb
        {
            public Transform Upper, Lower, End;
        }

        [SerializeField] Transform hips;
        [SerializeField] Limb leftArm, rightArm, leftLeg, rightLeg;
        [SerializeField] CapsuleCollider hitBody;
        Quaternion[] restRotations;
        Transform[] posedBones;
        Transform head;
        Vector3 hipOrigin;
        Quaternion hipsRest, headRest;
        float seated = 1f, stride, sip, offer;
        float alarm, alarmTime, reliefAge = 1f, panicAge, gait;
        bool wasOnFire;

        public Transform BottleHand => rightArm.End;
        public Transform BookHand => leftArm.End;
        public bool BottleOffered => offer >= .99f;
        internal Vector3 HeadPosition => head ? head.position : transform.TransformPoint(Vector3.up);

        public void Initialize(Transform model, CapsuleCollider body)
        {
            var bones = model.GetComponentsInChildren<Transform>(true);
            hips = Bone("Hips");
            leftArm = Chain("L_UpperArm", "L_Forearm", "L_Hand");
            rightArm = Chain("R_UpperArm", "R_Forearm", "R_Hand");
            leftLeg = Chain("L_Thigh", "L_Shin", "L_Foot");
            rightLeg = Chain("R_Thigh", "R_Shin", "R_Foot");
            hitBody = body;

            Transform Bone(string name) => bones.Single(bone => bone.name == name);
            Limb Chain(string upper, string lower, string end) =>
                new() { Upper = Bone(upper), Lower = Bone(lower), End = Bone(end) };
        }

        void Awake()
        {
            head = hips.GetComponentsInChildren<Transform>(true).FirstOrDefault(bone => bone.name == "Head");
            posedBones = new[] { leftArm.Upper, leftArm.Lower, rightArm.Upper, rightArm.Lower,
                leftLeg.Upper, leftLeg.Lower, rightLeg.Upper, rightLeg.Lower };
            restRotations = posedBones.Select(bone => bone.localRotation).ToArray();
            hipOrigin = hips.localPosition;
            hipsRest = hips.localRotation;
            if (head) headRest = head.localRotation;
            Pose(0f, 0f, true, false, false, false, false);
        }

        internal void Pose(float dt, float distance, bool sitting, bool holdingBottle, bool drinking, bool offeringBottle, bool onFire)
        {
            if (wasOnFire && !onFire) reliefAge = 0f;
            if (!wasOnFire && onFire) panicAge = 0;
            if (onFire) panicAge += dt;
            wasOnFire = onFire;
            reliefAge = Mathf.Min(1f, reliefAge + dt);
            alarm = Mathf.MoveTowards(alarm, onFire ? 1f : 0f, (onFire ? 6f : 4.8f) * dt);
            alarmTime += dt;
            seated = Mathf.MoveTowards(seated, sitting ? 1f : 0f, 2.8f * dt);
            sip = Mathf.MoveTowards(sip, drinking ? 1f : 0f, 2.9f * dt);
            offer = Mathf.MoveTowards(offer, offeringBottle && reliefAge >= .38f ? 1f : 0f, 3.6f * dt);
            // Distance drives the feet. A brief flinch leads into uneven, alternating calls for help.
            stride += distance * (Mathf.PI * 2f / Mathf.Lerp(1.18f, .98f, alarm));
            gait = Mathf.MoveTowards(gait, dt > 0 ? Mathf.Clamp01(distance / (1.5f * dt)) : 0f, dt * 10f);
            float walking = gait * (1f - seated);
            float swing = Mathf.Sin(stride) * walking;
            float plant = Mathf.Cos(stride) * walking;
            float flinch = alarm * Mathf.Sin(Mathf.PI * Mathf.Clamp01(panicAge / .55f));
            float breath = Mathf.Sin(alarmTime * 3.7f);
            float call = Mathf.Sin(panicAge * 7.7f + .8f * Mathf.Sin(3.4f * panicAge));
            float kick = Mathf.Sin(panicAge * 9.5f) * (.55f + .45f * call);
            float exhale = Mathf.Sin(Mathf.PI * Mathf.Clamp01(reliefAge / .96f));
            float lean = Mathf.Sin(panicAge * 4.3f) * alarm * (1f - sip);
            float reach = Mathf.SmoothStep(0f, 1f, offer);
            for (int i = 0; i < posedBones.Length; i++) posedBones[i].localRotation = restRotations[i];
            hips.localRotation = hipsRest;
            float rise = -.235f * seated + .045f * Mathf.Abs(plant) + .068f * flinch +
                .011f * breath + seated * (.028f * alarm * call - .10f * exhale);
            hips.localPosition = hipOrigin + hips.parent.InverseTransformVector(Vector3.up * rise +
                transform.right * (.038f * plant + .04f * lean));
            float pitch = 14f * walking - 19f * flinch + 21f * exhale + 9f * reach - 9f * sip;
            hips.rotation = Quaternion.AngleAxis(pitch, transform.right) *
                Quaternion.AngleAxis(7f * lean - 4f * plant, transform.forward) *
                Quaternion.AngleAxis(9f * swing + 8f * reach, transform.up) * hips.rotation;
            if (head)
            {
                head.localRotation = headRest;
                float glance = 19f * Mathf.Sin(panicAge * 3.1f) * alarm * (1f - sip) + reach * 6f;
                head.rotation = Quaternion.AngleAxis(glance, transform.up) *
                    Quaternion.AngleAxis(19f * exhale - 13f * sip - 8f * flinch + 3f * breath, transform.right) * head.rotation;
            }
            PlaceLeg(leftLeg, -.07f, swing, kick, Mathf.Max(0, plant));
            PlaceLeg(rightLeg, .07f, -swing, -kick, Mathf.Max(0, -plant));
            PlaceArm(leftArm, -.25f, -swing, false, call);
            PlaceArm(rightArm, .25f, swing, holdingBottle, Mathf.Sin(panicAge * 8.1f + 2.1f));
            hitBody.center = new Vector3(0, Mathf.Lerp(.89f, .70f, seated), .22f * seated);
            hitBody.height = Mathf.Lerp(1.48f, 1.1f, seated);
        }

        internal void SlamDesk(float time,Vector3 screen)
        {
            if (time < -1.05f || time > .65f) return;
            float lift = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.98f,-.32f,time));
            float hit = Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.19f,0,time));
            float weight = lift * (1f - Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.45f,time)));
            float recoil=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.1f,.65f,time));
            hips.rotation = Quaternion.AngleAxis(Mathf.Lerp(-24,34,hit)*weight-14*recoil, transform.right) * hips.rotation;
            hips.position+=transform.forward*(.119f*hit*weight);
            Vector3 reach = Vector3.Lerp(new Vector3(.66f,1,-.38f),new Vector3(.32f,-.34f,1f),hit);
            Aim(rightArm.Upper,rightArm.Lower,Vector3.Lerp(new Vector3(.25f,-1,.48f),reach,weight));
            Aim(rightArm.Lower,rightArm.End,Vector3.Lerp(new Vector3(0,-1,.75f),new Vector3(-.4f,1-hit*1.3f,.8f),weight));
            if (hit<=0 || weight<=0) return;
            float strike=hit*weight;
            void Point(Transform joint,Transform tip)
            {
                var rotation=Quaternion.FromToRotation(tip.position-joint.position,screen-joint.position);
                joint.rotation=Quaternion.Slerp(Quaternion.identity,rotation,strike)*joint.rotation;
            }
            Point(rightArm.Upper,rightArm.Lower);
            Point(rightArm.Lower,rightArm.End);
        }

        internal void ReachForBook(float amount)
        {
            // Bring the palm in front of the coat, clear of the rose in the fixed camera.
            Aim(leftArm.Upper, leftArm.Lower, Vector3.Lerp(new Vector3(-.25f,-1,.13f),
                new Vector3(.12f,-.64f,.88f), amount));
            Aim(leftArm.Lower, leftArm.End, Vector3.Lerp(new Vector3(-.09f,-1,.25f),
                new Vector3(.36f,.26f,1), amount));
        }

        internal void GripBottle(Transform bottle)
        {
            float scale = transform.lossyScale.y;
            Vector3 forearm = (rightArm.End.position - rightArm.Lower.position).normalized;
            Vector3 grip = rightArm.End.position + (forearm * .046f - transform.right * .043f) * scale;
            Vector3 mouth = HeadPosition + (transform.forward * .13f + Vector3.up * .09f) * scale;
            Vector3 axis = Vector3.Slerp(Vector3.up, (mouth - grip).normalized, sip);
            bottle.SetPositionAndRotation(grip - axis * (.074f * scale),
                Quaternion.FromToRotation(Vector3.up, axis) * transform.rotation);
        }

        void PlaceLeg(Limb leg, float outward, float swing, float shake, float lift)
        {
            Aim(leg.Upper, leg.Lower, Vector3.Lerp(new Vector3(outward,-1f,swing*.57f + .28f * lift), new Vector3(outward,-.23f,1f), seated));
            Aim(leg.Lower, leg.End, Vector3.Lerp(new Vector3(outward,-1f,swing*.25f-.12f-.60f * lift),
                new Vector3(outward,-1f,.055f + .35f * alarm * shake), seated));
        }

        void PlaceArm(Limb arm, float outward, float swing, bool bottle, float wave)
        {
            var shoulder = new Vector3(outward, -1f, .13f + swing * .41f + seated * .35f);
            var forearm = new Vector3(outward * .35f, -1f, .25f + swing * .29f + seated * .50f);
            if (bottle)
            {
                shoulder = Vector3.Lerp(new Vector3(outward,-.82f,.52f), new Vector3(outward,-.38f,.75f), sip);
                forearm = Vector3.Lerp(new Vector3(-outward*.5f,.69f,.63f), new Vector3(-.46f,.83f,.32f), sip);
                shoulder = Vector3.Lerp(shoulder, new Vector3(outward * .70f,-.48f,.89f), offer);
                forearm = Vector3.Lerp(forearm, new Vector3(-outward * .70f,.20f,.96f), offer);
            }
            else
            {
                float side = Mathf.Sign(outward);
                shoulder = Vector3.Lerp(shoulder, new Vector3(side * (.78f - .27f * wave), .32f + .67f * wave, .46f - .09f * wave), alarm);
                forearm = Vector3.Lerp(forearm, new Vector3(side * (.20f - .64f * wave), .87f, .54f), alarm);
            }
            Aim(arm.Upper, arm.Lower, shoulder);
            Aim(arm.Lower, arm.End, forearm);
        }

        void Aim(Transform bone, Transform next, Vector3 actorDirection)
        {
            Vector3 current = next.position - bone.position;
            bone.rotation = Quaternion.FromToRotation(current, transform.TransformDirection(actorDirection)) * bone.rotation;
        }
    }
}

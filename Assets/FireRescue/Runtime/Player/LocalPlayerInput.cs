using UnityEngine;

namespace FireRescue
{
    // This is the only runtime component reading devices. Additional players supply the same motor/hose commands.
    public sealed class LocalPlayerInput : MonoBehaviour
    {
        [SerializeField] FirefighterMotor motor;
        [SerializeField] HoseConnection hose;
        [SerializeField] SprayEmitter emitter;
        // Optional: the tutorial equips tools, while the original residential scene keeps legacy left-click spray.
        [SerializeField] FirefighterTools tools;
        [SerializeField] Camera view;
        [SerializeField] FluidSource[] sources;
        [SerializeField] HoseWindow[] hoseWindows;
        // Opt-in for the tutorial: locomotion owns facing except while an actual tool action is active.
        // False preserves existing point-aim scenes and scripted command callers.
        [SerializeField] bool faceMovementWhenIdle;
        [SerializeField] bool faceCursorWhenStationary;
        [SerializeField] PlayerCarryInteraction carry;
        [SerializeField] FirstReviewMission mission;
        public void SetMissionInteraction(PlayerCarryInteraction interaction, FirstReviewMission state)
        {carry=interaction;mission=state;}
        const float MinimumAimDistance = .75f;
        const float CursorFacingDeadZone = .55f;
        const float IdleFacingDeadAngle = 2f;
        const float CoastSpeed = .2f;
        const int AimMask = Physics.DefaultRaycastLayers & ~((1 << 9) | (1 << 11));
        bool inputFocused = true;
        bool applicationPaused;
        bool colaSpraying;

        // Tests can submit commands directly without having Update read a physical keyboard or mouse.
        public bool ReadDevices { get; set; } = true;
        internal int Slot { get; set; } = -1;
        Vector3 padAim = Vector3.forward * 3f;
        internal static Vector2 KeyboardMove => new Vector2(
            (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
            (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
        internal static bool KeyboardScan => Input.GetKey(KeyCode.R);

        static bool ScanHeld()
        {
            if ((LocalPads.Count == 0 || LocalPads.HasKeyboard) && KeyboardScan) return true;
            for (int i = 0; i < LocalPads.Count; i++)
                if (LocalPads.Player(i).Hold(LocalPads.Focus)) return true;
            return false;
        }
        void ReadPad()
        {
            var pad = LocalPads.Player(Slot);
            if (mission && !mission.IsPaused && mission.BookRescue && mission.BookRescue.InIntro && pad.Press(LocalPads.A))
                mission.BookRescue.SkipOpening();
            if (!pad.connected || applicationPaused || !Application.isFocused || !mission || !mission.AllowsInput)
            {
                StopActions();
                return;
            }
            inputFocused=true;
            if (pad.Press(LocalPads.B) && TryDropHeld()) return;
            if (pad.aim.sqrMagnitude > .005f)
                padAim=ViewRelativeDirection(pad.aim,view.transform).normalized*Mathf.Lerp(.78f,5.6f,pad.aim.magnitude);
            var screen=view.WorldToScreenPoint(transform.position+padAim);
            TickScreenPointerCommand(pad.move,screen,pad.Press(LocalPads.A),
                pad.Press(LocalPads.Axe),pad.Hold(LocalPads.Axe),pad.Press(LocalPads.Spray),pad.Hold(LocalPads.Spray),Time.deltaTime);
        }

        internal Vector3 PadAimPoint => transform.position + padAim;
        internal bool ResourceFocusHeld => isActiveAndEnabled && inputFocused && !applicationPaused &&
            (!mission || mission.AllowsInput) && ScanHeld();
        public FluidSource NearbySource { get; private set; }
        public void SetFluidSources(FluidSource[] outlets) => sources = outlets;

        public void SetLocomotionFacingDuringPointerInput(bool enabled, bool cursorWhenStationary = false)
        {
            faceMovementWhenIdle = enabled;
            faceCursorWhenStationary = cursorWhenStationary;
        }

        // The survivors argument is retained for existing scene builders; NPCs now own their escape without input.
        public void Initialize(FirefighterMotor movement, HoseConnection connection, SprayEmitter spray,
            Camera camera, FluidSource[] outlets, RescueNpc[] survivors)
        { motor = movement; hose = connection; emitter = spray; view = camera; sources = outlets; }

        public void SetTools(FirefighterTools value)
        {
            if (tools && tools != value) tools.Stop();
            tools = value;
        }

        // Restart from the result screen. R during a live mission only highlights supplies.
        public bool TryRestartRound()
        {
            if (!isActiveAndEnabled || !mission || mission.IsPaused) return false;
            StopActions();mission.RestartRound();return true;
        }

        void Update()
        {
            if (!ReadDevices) return;
            if (Slot >= 0 && !LocalPads.IsKeyboard(Slot)) { ReadPad(); return; }
            if (applicationPaused || (mission && mission.IsPaused)) { StopActions(); return; }
            if (mission && mission.BookRescue && mission.BookRescue.InIntro && Input.GetKeyDown(KeyCode.Space))
                mission.BookRescue.SkipOpening();
            if (Slot < 0 && mission && (mission.CurrentStatus == FirstReviewMission.Status.Failed ||
                mission.CurrentStatus == FirstReviewMission.Status.Won) &&
                Input.GetKeyDown(KeyCode.R) && TryRestartRound()) return;
            if (mission && !mission.AllowsInput) { StopActions(); return; }
            if (!Application.isFocused)
            {
                SetInputFocus(false);
                if (motor && motor.isActiveAndEnabled) motor.Move(Vector3.zero, Time.deltaTime);
                return;
            }
            inputFocused = true;
            if (Input.GetKeyDown(KeyCode.Q) && TryDropHeld()) return;
            if(carry)carry.RefreshNearby();
            Vector2 input = KeyboardMove;
            if (tools)
                TickScreenPointerCommand(input,Input.mousePosition,Input.GetKeyDown(KeyCode.E),
                    Input.GetMouseButtonDown(0),Input.GetMouseButton(0),
                    Input.GetMouseButtonDown(1),Input.GetMouseButton(1),Time.deltaTime);
            else
                TickCommand(input,ResolveAimPoint(Input.mousePosition),Input.GetKeyDown(KeyCode.E),false,
                    Input.GetMouseButton(0),Time.deltaTime);
        }

        // The visible surface is a sighting reference for ballistic water. Only a later
        // flight collision can apply an element or create a contact effect.
        public void TickScreenPointerCommand(Vector2 movement, Vector2 screenPoint, bool interact,
            bool axePressed, bool axeHeld, bool hosePressed, bool hoseHeld, float dt)
        {
            // Keep the same cursor reference before and during spray so pressing the
            // button does not switch the resting hose from plane aim to surface aim.
            bool hoseAim = hoseHeld || (faceCursorWhenStationary && tools && tools.SelectedTool == FirefighterTools.Tool.Hose);
            Vector3? surfaceAim = hoseAim && view && emitter && emitter.UsesSurfaceAim &&
                Physics.Raycast(view.ScreenPointToRay(screenPoint), out var hit, 100f, AimMask, QueryTriggerInteraction.Ignore)
                ? hit.point : null;
            TickPointerCommand(movement, surfaceAim ?? ResolveAimPoint(screenPoint), interact, false,
                axePressed, axeHeld, hosePressed, hoseHeld, dt, surfaceAim.HasValue);
        }

        // Fallback directional heading and historical point aim.
        public Vector3 ResolveAimPoint(Vector2 screenPoint)
        {
            Vector3 target = transform.position + transform.forward * 4;
            if (!view) return target;
            Ray ray = view.ScreenPointToRay(screenPoint);
            if ((!emitter || !emitter.UsesDirectionalSpray) &&
                Physics.Raycast(ray, out RaycastHit hit, 100f, AimMask, QueryTriggerInteraction.Ignore))
            {
                var receiver = hit.collider.GetComponentInParent<ElementReceiver>();
                if (receiver && receiver.isActiveAndEnabled) return hit.point;
            }
            float aimHeight = emitter && emitter.UsesDirectionalSpray ? emitter.NozzlePosition.y : .04f;
            if (new Plane(Vector3.up, Vector3.up * aimHeight).Raycast(ray, out float distance)) target = ray.GetPoint(distance);
            return target;
        }

        public static Vector3 ViewRelativeDirection(Vector2 input, Transform cameraTransform)
        {
            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward,Vector3.up).normalized;
            return Vector3.ClampMagnitude(forward * input.y + Vector3.Cross(Vector3.up,forward) * input.x,1);
        }

        // The device reader and automated checks use the same command path; gameplay modules stay device-independent.
        // The legacy calm argument in command overloads is ignored; no interaction is required for NPC evacuation.
        public void TickCommand(Vector2 movement,Vector3 aimPoint,bool interact,bool calm,bool sprayHeld,float dt)
        {
            if (carry && carry.HeldSupply)
            {
                TickPointerCommand(movement,aimPoint,interact,calm,false,false,sprayHeld,sprayHeld,dt);
                return;
            }
            // Preserve the established ResidentialFire test contract: legacy commands remain callable while this
            // adapter is disabled and do not require an application-focus callback.
            if (dt <= 0)
            {
                if (emitter) emitter.Stop();
                return;
            }
            RunCommand(movement,ref aimPoint,interact,sprayHeld,dt);
            if (emitter && emitter.isActiveAndEnabled) emitter.Tick(aimPoint,sprayHeld,dt);
        }

        // Legacy low-level action command, retained for existing scripted callers and historical tests.
        public void TickCommand(Vector2 movement,Vector3 aimPoint,bool interact,bool calm,bool axeHeld,bool sprayHeld,float dt)
        {
            if (carry && carry.HeldSupply)
            {
                TickPointerCommand(movement,aimPoint,interact,calm,false,false,sprayHeld,sprayHeld,dt);
                return;
            }
            if (!isActiveAndEnabled || !inputFocused || applicationPaused || dt <= 0)
            {
                StopActions();
                return;
            }

            RunCommand(movement,ref aimPoint,interact,sprayHeld,dt);
            if (tools)
                tools.Tick(aimPoint,axeHeld,sprayHeld,dt);
            else if (emitter && emitter.isActiveAndEnabled)
                emitter.Tick(aimPoint,sprayHeld,dt);
        }

        public void SetInputFocus(bool focused)
        {
            inputFocused = focused;
            if (!focused) StopActions();
        }

        // Current tutorial pointer contract: equip, then connect/act on separate presses.
        public void TickPointerCommand(Vector2 movement, Vector3 aimPoint, bool interact, bool calm,
            bool axePressed, bool axeHeld, bool hosePressed, bool hoseHeld, float dt, bool aimAtSurface = false)
        {
            if (!isActiveAndEnabled || !inputFocused || applicationPaused || dt <= 0 || (mission && !mission.AllowsInput))
            {
                StopActions();
                return;
            }
            if (carry) carry.RefreshNearby();
            // E is one contextual action, never both a swap and a hose toggle.
            if (interact && InteractContext())
            {
                colaSpraying=false;
                axePressed=axeHeld=hosePressed=hoseHeld=false;
            }
            if (carry && carry.HeldSupply)
            {
                colaSpraying = hoseHeld && (hosePressed || colaSpraying);
                RunCommand(movement, ref aimPoint, false, colaSpraying, dt, true, colaSpraying);
                carry.HeldItem.PoseBottle(colaSpraying);
                if (emitter) emitter.Tick(aimPoint, colaSpraying, dt, aimAtSurface);
                return;
            }
            colaSpraying = false;
            if(carry && carry.IsCarrying)
            {
                if(tools)tools.Stow();
                RunCommand(movement,ref aimPoint,false,false,dt,true,false);
                return;
            }
            // Establish action heading before the first axe trace or spray packet is produced.
            bool actionAiming = tools && tools.WillPointerAimAtCursor(axePressed, axeHeld, hosePressed, hoseHeld);
            RunCommand(movement, ref aimPoint, false, hoseHeld, dt, true, actionAiming);
            if (tools) tools.TickPointer(aimPoint, axePressed, axeHeld, hosePressed, hoseHeld, NearbySource, dt, aimAtSurface);
            else if (emitter && emitter.isActiveAndEnabled) emitter.Tick(aimPoint, hoseHeld, dt, aimAtSurface);
        }

        internal bool TryDropHeld()
        {
            if (!isActiveAndEnabled || !inputFocused || applicationPaused || !carry || !carry.DropHeld()) return false;
            colaSpraying = false;
            if (emitter) emitter.Stop();
            carry.RefreshNearby();
            return true;
        }

        bool InteractContext()
        {
            // Holding, delivery and an actually safe pickup have priority. A blocked drop
            // must not fall through and accidentally disconnect a different interaction.
            if(carry && (carry.IsCarrying || carry.NearbyItem))
            {
                bool held=carry.IsCarrying;
                if(carry.Interact() && !held && carry.IsCarrying && hose && hose.IsConnected)hose.Disconnect();
                // Picking up stows the hose, so the player is not tethered with both hands full.
                return true;
            }
            if(!hose || !hose.isActiveAndEnabled)return false;
            if(hose.IsConnected)
            { if(tools)tools.Stop();hose.Disconnect();return true; }
            var source=hose.FindNearestSource(sources);
            if(!source || !hose.TryConnect(source))return false;
            if(tools)tools.EquipHose();
            return true;
        }

        void RunCommand(Vector2 movement, ref Vector3 aimPoint, bool interact, bool sprayHeld, float dt,
            bool isPointerCommand = false, bool pointerActionAiming = false)
        {
            if (hose && hose.Physical) hose.Physical.SetInputAvailable(true);
            Vector3 planarAim = aimPoint - transform.position;
            planarAim.y = 0;
            bool cursorInDeadZone = isPointerCommand && faceMovementWhenIdle && faceCursorWhenStationary &&
                planarAim.sqrMagnitude < CursorFacingDeadZone * CursorFacingDeadZone;
            if (planarAim.sqrMagnitude < MinimumAimDistance * MinimumAimDistance)
            {
                float aimHeight = aimPoint.y;
                Vector3 heading = emitter && emitter.UsesDirectionalSpray && planarAim.sqrMagnitude > .000001f
                    ? planarAim.normalized : transform.forward;
                aimPoint = transform.position + heading * MinimumAimDistance;
                aimPoint.y = aimHeight;
            }

            if (motor && motor.isActiveAndEnabled)
            {
                Vector3 direction = view ? ViewRelativeDirection(movement,view.transform) : Vector3.zero;
                motor.Move(direction,dt);
                if (!isPointerCommand || !faceMovementWhenIdle)
                {
                    // Historical command paths retain point aim, including their immediate hose turn.
                    motor.Face(aimPoint,dt,sprayHeld);
                }
                else if (pointerActionAiming)
                {
                    // Tool gameplay traces transform.forward, so action aim settles before TickPointer.
                    if (cursorInDeadZone)
                    {
                        float aimHeight = aimPoint.y;
                        aimPoint = transform.position + transform.forward * MinimumAimDistance;
                        aimPoint.y = aimHeight;
                    }
                    else motor.Face(aimPoint,dt,true);
                }
                else if (direction.sqrMagnitude > .0001f)
                {
                    motor.Face(transform.position + direction,dt,false);
                }
                else if (faceCursorWhenStationary && !cursorInDeadZone && motor.Velocity.sqrMagnitude <= CoastSpeed * CoastSpeed)
                {
                    Vector3 idleAim = aimPoint - transform.position;
                    idleAim.y = 0;
                    if (Vector3.Angle(transform.forward, idleAim) > IdleFacingDeadAngle)
                        motor.Face(aimPoint,dt);
                }
            }
            if (interact && hose && hose.isActiveAndEnabled)
            {
                if(isPointerCommand)hose.Disconnect();
                else hose.Interact(sources,hoseWindows); // Historical low-level window/interaction commands.
            }
            NearbySource = hose && hose.isActiveAndEnabled ? hose.FindNearestSource(sources) : null;
        }

        void StopActions()
        {
            colaSpraying = false;
            NearbySource = null;
            if (hose && hose.Physical) hose.Physical.SetInputAvailable(false);
            if (tools) tools.Stop();
            if (emitter) emitter.Stop();
        }

        void OnDisable() => StopActions();
        void OnApplicationFocus(bool focused) => SetInputFocus(focused);
        void OnApplicationPause(bool paused)
        {
            applicationPaused = paused;
            if (paused) StopActions();
        }
    }
}
